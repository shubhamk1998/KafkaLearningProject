using KafkaLearning.Application.Interfaces;
using KafkaLearning.Application.Models;
using KafkaLearning.EmailService.Data;
using Microsoft.EntityFrameworkCore;

namespace KafkaLearning.EmailService.Repositories;

public class EmailTemplateRepository : IEmailTemplateRepository
{
    private readonly NotificationDbContext _context;

    public EmailTemplateRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task<EmailTemplate?> GetActiveTemplateAsync(int eventTypeId)
    {
        return await _context.EmailTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.EventTypeId == eventTypeId &&
                x.IsActive);
    }
}