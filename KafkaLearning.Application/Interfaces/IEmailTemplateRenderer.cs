namespace KafkaLearning.Application.Interfaces;

public interface IEmailTemplateRenderer
{
    string Render(string template, Dictionary<string, string> values);
}