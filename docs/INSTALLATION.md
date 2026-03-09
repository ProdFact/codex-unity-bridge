# Installation

## Requirements

- Unity 2021.3 or later
- Python 3.8 or later
- Codex available on the machine where you want the skill installed

## Quick Install

macOS / Linux / Git Bash:

```bash
curl -sSL https://raw.githubusercontent.com/ProdFact/codex-unity-bridge/main/install.sh | bash
```

Windows PowerShell:

```powershell
irm https://raw.githubusercontent.com/ProdFact/codex-unity-bridge/main/install.ps1 | iex
```

The installer:

- installs the `codex-unity-bridge` Python package
- adds the user scripts directory to `PATH` if needed
- installs the Codex skill into `~/.codex/skills/unity-bridge/`

## Manual Install

```bash
pip install codex-unity-bridge
codex-unity-bridge install-skill
```

Verify:

```bash
codex-unity-bridge --help
codex-unity-bridge health-check
```

## Unity Package

### Git URL

In Unity, open `Window > Package Manager > + > Add package from git URL...`.

Recommended stable release:

```text
https://github.com/ProdFact/codex-unity-bridge.git?path=/package#v0.3.0
```

Latest `main`:

```text
https://github.com/ProdFact/codex-unity-bridge.git?path=/package
```

### `manifest.json`

```json
{
  "dependencies": {
    "com.prodfact.codex-bridge": "https://github.com/ProdFact/codex-unity-bridge.git?path=/package#v0.3.0"
  }
}
```

### Local Development

```bash
git clone https://github.com/ProdFact/codex-unity-bridge.git
cd codex-unity-bridge
```

Then add the local `package/package.json` from Unity Package Manager.

## Coexistence with the Original Claude Bridge

This fork is designed to coexist with the original [ManageXR/claude-unity-bridge](https://github.com/ManageXR/claude-unity-bridge):

- The CLI executable is `codex-unity-bridge`, not `unity-bridge`
- The Codex skill installs under `~/.codex/skills/`
- The Unity package watches `.codex-unity-bridge/`, not `.unity-bridge/`

That means both bridges can be installed on the same machine and in the same Unity project without sharing the same command channel.

## Common Commands

```bash
codex-unity-bridge install-skill
codex-unity-bridge uninstall-skill
codex-unity-bridge update
codex-unity-bridge run-tests --mode EditMode
codex-unity-bridge compile
codex-unity-bridge get-console-logs --limit 10 --filter Error
codex-unity-bridge get-status
```

## Troubleshooting

### CLI not found

Your Python user scripts directory may not be on `PATH`. Run the module directly if needed:

```bash
python -m codex_unity_bridge.cli install-skill
```

### Windows symlink fallback

If Windows blocks symlink creation, the installer falls back to copying the skill directory. Re-run `codex-unity-bridge install-skill` after upgrades.

### Health check fails

Make sure:

- the Unity project has `com.prodfact.codex-bridge` installed
- the Unity Editor is open with that project loaded
- the project root contains `.codex-unity-bridge/` after the package initializes
