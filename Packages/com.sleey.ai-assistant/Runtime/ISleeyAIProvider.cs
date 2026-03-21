using System.Threading;
using System.Threading.Tasks;

namespace Sleey.AI
{
    public interface ISleeyAIProvider
    {
        string DisplayName { get; }
        bool RequiresApiKey { get; }
        Task<SleeyAIResponse> GenerateAsync(SleeyAIRequest request, string apiKey, CancellationToken cancellationToken);
    }
}
