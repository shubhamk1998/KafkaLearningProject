using KafkaLearning.Application.Interfaces;

namespace KafkaLearning.Application.Services;

public class EmailTemplateRenderer : IEmailTemplateRenderer
{
    public string Render(string template, Dictionary<string, string> values)
    {
        foreach (var value in values)
        {
            template = template.Replace(
                "{{" + value.Key + "}}",
                value.Value,
                StringComparison.OrdinalIgnoreCase);
        }

        return template;
    }
}