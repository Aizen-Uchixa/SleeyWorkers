using System.Collections.Generic;
using System.Linq;
using Sleey.AI;

namespace Sleey.AI.Editor
{
    internal static class SleeyAIProviderRegistry
    {
        private static readonly List<ISleeyAIProvider> Providers = new()
        {
            new MockSleeyAIProvider(),
            new OpenAICompatibleProvider()
        };

        public static IReadOnlyList<ISleeyAIProvider> All => Providers;

        public static ISleeyAIProvider Get(string displayName)
        {
            return Providers.FirstOrDefault(provider => provider.DisplayName == displayName) ?? Providers[0];
        }
    }
}
