using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Sleey.AI.Editor
{
    public class SleeyAIAssistantWindow : EditorWindow
    {
        private Vector2 _scroll;
        private string _prompt = "Create a polished inventory system UI concept for a sci-fi action RPG.";
        private string _context = "Project: Unity 6. Goal: help with gameplay systems, tools, content planning, and art pipeline ideas.";
        private string _response = "Welcome to Sleey AI Assistant. Choose a provider, enter a prompt, and generate a response.";
        private bool _isBusy;
        private GUIStyle _titleStyle;
        private GUIStyle _cardStyle;
        private CancellationTokenSource _cancellationTokenSource;

        [MenuItem("Window/Sleey/AI Assistant")]
        public static void Open()
        {
            var window = GetWindow<SleeyAIAssistantWindow>("Sleey AI");
            window.minSize = new Vector2(520f, 620f);
        }

        private void OnDisable()
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
        }

        private void OnGUI()
        {
            EnsureStyles();

            EditorGUILayout.Space(12);
            EditorGUILayout.LabelField("Sleey AI Assistant", _titleStyle);
            EditorGUILayout.LabelField("An in-editor AI copilot scaffold for Unity 6 with user-managed credentials and extensible providers.");
            EditorGUILayout.Space(8);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            DrawProviderCard();
            EditorGUILayout.Space(8);
            DrawPromptCard();
            EditorGUILayout.Space(8);
            DrawResponseCard();
            EditorGUILayout.EndScrollView();
        }

        private void DrawProviderCard()
        {
            EditorGUILayout.BeginVertical(_cardStyle);
            EditorGUILayout.LabelField("Provider & Access", EditorStyles.boldLabel);

            var providers = SleeyAIProviderRegistry.All;
            var providerNames = new string[providers.Count];
            var selectedIndex = 0;

            for (var i = 0; i < providers.Count; i++)
            {
                providerNames[i] = providers[i].DisplayName;
                if (providerNames[i] == SleeyAISettings.SelectedProvider)
                {
                    selectedIndex = i;
                }
            }

            var newIndex = EditorGUILayout.Popup("Provider", selectedIndex, providerNames);
            SleeyAISettings.SelectedProvider = providerNames[newIndex];

            var provider = SleeyAIProviderRegistry.Get(SleeyAISettings.SelectedProvider);
            SleeyAISettings.Model = EditorGUILayout.TextField("Model", SleeyAISettings.Model);

            if (provider.RequiresApiKey)
            {
                SleeyAISettings.ApiKey = EditorGUILayout.PasswordField("API Key", SleeyAISettings.ApiKey);
                EditorGUILayout.HelpBox("Use a user-supplied API key or route requests through your own backend. Avoid embedding shared secret keys in client builds.", MessageType.Warning);
            }
            else
            {
                EditorGUILayout.HelpBox("The mock provider runs locally and is useful for UI and workflow prototyping.", MessageType.Info);
            }

            EditorGUILayout.HelpBox("Direct Google, ChatGPT, or Codex account sign-in is not included in this scaffold. Add compliant OAuth only if the provider officially allows it and you have a backend to exchange tokens securely.", MessageType.None);
            EditorGUILayout.EndVertical();
        }

        private void DrawPromptCard()
        {
            EditorGUILayout.BeginVertical(_cardStyle);
            EditorGUILayout.LabelField("Prompt Composer", EditorStyles.boldLabel);
            _prompt = EditorGUILayout.TextArea(_prompt, GUILayout.MinHeight(120f));
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Context", EditorStyles.miniBoldLabel);
            _context = EditorGUILayout.TextArea(_context, GUILayout.MinHeight(80f));
            EditorGUILayout.Space(8);

            using (new EditorGUI.DisabledScope(_isBusy || string.IsNullOrWhiteSpace(_prompt)))
            {
                if (GUILayout.Button(_isBusy ? "Generating..." : "Generate Response", GUILayout.Height(34f)))
                {
                    _ = GenerateAsync();
                }
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawResponseCard()
        {
            EditorGUILayout.BeginVertical(_cardStyle);
            EditorGUILayout.LabelField("Assistant Output", EditorStyles.boldLabel);
            EditorGUILayout.TextArea(_response, GUILayout.MinHeight(220f));
            EditorGUILayout.EndVertical();
        }

        private async Task GenerateAsync()
        {
            _isBusy = true;
            _response = "Generating response...";
            Repaint();

            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();

            var provider = SleeyAIProviderRegistry.Get(SleeyAISettings.SelectedProvider);
            var response = await provider.GenerateAsync(new SleeyAIRequest
            {
                Prompt = _prompt,
                Context = _context,
                Model = SleeyAISettings.Model
            }, SleeyAISettings.ApiKey, _cancellationTokenSource.Token);

            _response = response.Success
                ? $"[{response.ProviderName}]\n\n{response.Content}"
                : $"[{response.ProviderName}]\n\nError: {response.ErrorMessage}";

            _isBusy = false;
            Repaint();
        }

        private void EnsureStyles()
        {
            _titleStyle ??= new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 20,
                richText = true
            };

            _cardStyle ??= new GUIStyle("HelpBox")
            {
                padding = new RectOffset(12, 12, 12, 12),
                margin = new RectOffset(0, 0, 0, 0)
            };
        }
    }
}
