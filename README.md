# SleeyWorkers

This repository now contains a Unity 6 package scaffold for **Sleey AI Assistant**.

## Included deliverable

- `Packages/com.sleey.ai-assistant/` - a UPM-style package with:
  - a polished Unity editor window,
  - provider abstraction for AI backends,
  - user API-key storage via editor preferences,
  - mock and OpenAI-compatible scaffold providers,
  - documentation explaining safe auth boundaries and `.unitypackage` export.

## Notes

- Direct login via Google / ChatGPT / Codex is **not** implemented in this scaffold, because production-ready OAuth requires official provider support plus a secure backend.
- To distribute as `.unitypackage`, open the package in Unity and export it from the Editor.
