# ProdFact Codex Unity Bridge

ProdFact Codex Unity Bridge is a Unity Editor package that lets Codex trigger editor operations through a file-based bridge.

## Requirements

- Unity 2021.3 or later
- The `codex-unity-bridge` CLI installed on the same machine
- A running Unity Editor session with this package installed

## Install

In Unity, open `Window > Package Manager > + > Add package from git URL...` and use the current stable release:

```text
https://github.com/ProdFact/codex-unity-bridge.git?path=/package#v0.3.0
```

To track the latest repository state instead, use:

```text
https://github.com/ProdFact/codex-unity-bridge.git?path=/package
```

## What It Enables

- Run EditMode and PlayMode tests
- Trigger compilation and asset refresh
- Read Unity console logs
- Inspect editor state
- Toggle play, pause, and step

## Runtime Directory

This package communicates through `.codex-unity-bridge/` at the Unity project root. That keeps it isolated from the original Claude bridge, which uses `.unity-bridge/`.

## CLI and Skill Setup

Install the CLI and Codex skill with the project installer:

macOS / Linux / Git Bash:

```bash
curl -sSL https://raw.githubusercontent.com/ProdFact/codex-unity-bridge/main/install.sh | bash
```

Windows PowerShell:

```powershell
irm https://raw.githubusercontent.com/ProdFact/codex-unity-bridge/main/install.ps1 | iex
```

## Documentation

- Installation: https://github.com/ProdFact/codex-unity-bridge/blob/main/docs/INSTALLATION.md
- Usage: https://github.com/ProdFact/codex-unity-bridge/blob/main/docs/USAGE.md
- Architecture: https://github.com/ProdFact/codex-unity-bridge/blob/main/docs/ARCHITECTURE.md
- Command reference: https://github.com/ProdFact/codex-unity-bridge/blob/main/skill/references/COMMANDS.md
