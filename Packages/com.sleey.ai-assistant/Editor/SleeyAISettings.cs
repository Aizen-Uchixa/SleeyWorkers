using UnityEditor;

namespace Sleey.AI.Editor
{
    internal static class SleeyAISettings
    {
        private const string ProviderKey = "SleeyAI.Provider";
        private const string ApiKeyKey = "SleeyAI.ApiKey";
        private const string ModelKey = "SleeyAI.Model";

        public static string SelectedProvider
        {
            get => EditorPrefs.GetString(ProviderKey, "Mock Provider");
            set => EditorPrefs.SetString(ProviderKey, value);
        }

        public static string ApiKey
        {
            get => EditorPrefs.GetString(ApiKeyKey, string.Empty);
            set => EditorPrefs.SetString(ApiKeyKey, value ?? string.Empty);
        }

        public static string Model
        {
            get => EditorPrefs.GetString(ModelKey, "gpt-4.1-mini");
            set => EditorPrefs.SetString(ModelKey, value ?? "gpt-4.1-mini");
        }
    }
}
