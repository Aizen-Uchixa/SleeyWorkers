using System;
using System.Threading;
using System.Threading.Tasks;

namespace Sleey.AI
{
    public class OpenAICompatibleProvider : ISleeyAIProvider
    {
        public string DisplayName => "OpenAI-Compatible (Scaffold)";
        public bool RequiresApiKey => true;

        public Task<SleeyAIResponse> GenerateAsync(SleeyAIRequest request, string apiKey, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return Task.FromResult(new SleeyAIResponse
                {
                    Success = false,
                    ErrorMessage = "Missing API key. Add a user-managed key in the Sleey AI Assistant settings.",
                    ProviderName = DisplayName
                });
            }

            return Task.FromResult(new SleeyAIResponse
            {
                Success = false,
                ErrorMessage = "Network integration is intentionally left as a scaffold. Connect this provider to your approved API endpoint or backend.",
                ProviderName = DisplayName
            });
        }
    }
}
