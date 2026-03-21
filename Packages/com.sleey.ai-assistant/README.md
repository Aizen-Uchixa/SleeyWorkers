# Sleey AI Assistant

Sleey AI Assistant is a Unity 6 package scaffold for building an in-editor AI copilot with a clean UI, provider abstraction, and user-managed credentials.

## What this scaffold includes

- A polished `EditorWindow` entry point for chat-style prompts.
- A provider abstraction for OpenAI-style APIs or your own backend.
- API-key based configuration stored in Unity editor preferences.
- A mock provider so the package can be explored without network calls.
- Clear extension points for adding secure OAuth or hosted auth later.

## Important limitations

This repository **does not** implement direct Google login, ChatGPT account login, or Codex account login. Those flows require official SDKs, OAuth registration, backend token exchange, and provider terms review.

For production, prefer one of these models:

1. **User API key**: the user pastes their own key for an approved provider.
2. **Your backend**: Unity talks to your service, and your service handles provider auth securely.
3. **Enterprise OAuth**: you add a proper backend-assisted OAuth flow for allowed providers.

## Package structure

- `Runtime/` contains provider contracts and data models.
- `Editor/` contains the user interface and editor-only settings.
- `Samples~/QuickStart/` contains a small sample asset.

## Exporting to `.unitypackage`

Unity creates `.unitypackage` exports from the Editor. Open a Unity 6 project, add this package, then use **Assets > Export Package** if you need a `.unitypackage` distribution in addition to the UPM layout.
