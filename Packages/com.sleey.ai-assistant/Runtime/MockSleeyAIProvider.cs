using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Sleey.AI
{
    public class MockSleeyAIProvider : ISleeyAIProvider
    {
        public string DisplayName => "Mock Provider";
        public bool RequiresApiKey => false;

        public Task<SleeyAIResponse> GenerateAsync(SleeyAIRequest request, string apiKey, CancellationToken cancellationToken)
        {
            var builder = new StringBuilder();
            builder.AppendLine("This is a mock AI response from Sleey AI Assistant.");
            builder.AppendLine();
            builder.AppendLine("Requested model: " + (string.IsNullOrWhiteSpace(request.Model) ? "default" : request.Model));
            builder.AppendLine("Prompt summary: " + request.Prompt);

            if (!string.IsNullOrWhiteSpace(request.Context))
            {
                builder.AppendLine();
                builder.AppendLine("Context:");
                builder.AppendLine(request.Context);
            }

            return Task.FromResult(new SleeyAIResponse
            {
                Success = true,
                Content = builder.ToString(),
                ProviderName = DisplayName
            });
        }
    }
}
