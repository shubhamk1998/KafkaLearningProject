using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;
using KafkaLearning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KafkaLearning.Infrastructure.Repositories
{
    public class OutboxRepository : IOutboxRepository
    {
        private readonly OrderDbContext _dbContext;

        public OutboxRepository(OrderDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<OutboxMessage>> GetPendingMessagesAsync(int batchSize)
        {
            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync();

            var now = DateTimeOffset.UtcNow;

            var messages = await _dbContext.OutboxMessages
                .FromSqlInterpolated($@"
            SELECT TOP ({batchSize}) *
            FROM dbo.OutboxMessages WITH (UPDLOCK, READPAST, ROWLOCK)
            WHERE ProcessedAt IS NULL
              AND RetryCount < 5
              AND (NextAttemptAt IS NULL OR NextAttemptAt <= {now})
              AND (LockedUntil IS NULL OR LockedUntil <= {now})
            ORDER BY CreatedAt")
                .ToListAsync();

            foreach (var message in messages)
            {
                message.LockedUntil = now.AddMinutes(2);
            }

            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return messages;
        }

        public async Task MarkAsProcessedAsync(Guid messageId)
        {
            var message = await _dbContext.OutboxMessages
                .FirstOrDefaultAsync(x => x.Id == messageId);

            if (message == null) return;

            message.ProcessedAt = DateTimeOffset.UtcNow;
            message.ErrorMessage = null;
            message.LockedUntil = null;
            message.NextAttemptAt = null;

            await _dbContext.SaveChangesAsync();
        }

        public async Task MarkAsFailedAsync(Guid messageId, string errorMessage)
        {
            var message = await _dbContext.OutboxMessages
                .FirstOrDefaultAsync(x => x.Id == messageId);

            if (message == null) return;

            message.RetryCount++;
            message.LockedUntil = null;

            message.ErrorMessage = errorMessage.Length > 4000
                ? errorMessage[..4000]
                : errorMessage;

            if (message.RetryCount < 5)
            {
                var delaySeconds = Math.Min(
                    5 * Math.Pow(2, message.RetryCount - 1),
                    300);

                message.NextAttemptAt =
                    DateTimeOffset.UtcNow.AddSeconds(delaySeconds);
            }
            else
            {
                message.NextAttemptAt = null;
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}