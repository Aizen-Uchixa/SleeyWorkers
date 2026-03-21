using System;

namespace Sleey.AI
{
    [Serializable]
    public class SleeyAIResponse
    {
        public bool Success;
        public string Content;
        public string ErrorMessage;
        public string ProviderName;
    }
}
