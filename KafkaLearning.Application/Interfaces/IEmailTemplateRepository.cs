using KafkaLearning.Application.Models;


namespace KafkaLearning.Application.Interfaces;

public interface IEmailTemplateRepository
{
    Task<EmailTemplate?> GetActiveTemplateAsync(int eventTypeId);
}