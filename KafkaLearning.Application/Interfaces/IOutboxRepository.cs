using KafkaLearning.Application.Models;

namespace KafkaLearning.Application.Interfaces
{
    public interface IOutboxRepository
    {
        Task<List<OutboxMessage>> GetPendingMessagesAsync(int batchSize);
        Task MarkAsProcessedAsync(Guid messageId);
        Task MarkAsFailedAsync(Guid messageId, string errorMessage);
    }
}