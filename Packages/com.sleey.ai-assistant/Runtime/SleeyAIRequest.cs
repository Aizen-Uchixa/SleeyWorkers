using System;

namespace Sleey.AI
{
    [Serializable]
    public class SleeyAIRequest
    {
        public string Prompt;
        public string Context;
        public string Model;
    }
}
