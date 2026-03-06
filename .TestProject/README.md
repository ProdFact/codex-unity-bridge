# Unity Bridge Integration Project

`.TestProject/` is the local Unity project used to validate the package in a real editor session. It stays hidden so it does not show up in normal package browsing and is excluded from the published package.

## Purpose

- Validate the Unity package against a real project, not only isolated tests
- Exercise the file-based bridge end to end
- Give contributors a repeatable place to run manual Unity checks
- Provide a local target for the package test assembly

## Structure

```text
.TestProject/
├── Assets/                  # Unity assets (mostly gitignored)
├── Packages/
│   └── manifest.json        # Local package reference + testables
├── ProjectSettings/         # Committed Unity project settings
├── .codex-unity-bridge/     # Runtime bridge directory (gitignored)
├── .gitignore
├── README.md
└── VALIDATION.md
```

## Local Package Reference

The project loads the package from this repository through a local file reference:

```json
{
  "dependencies": {
    "com.prodfact.codex-bridge": "file:../../package"
  }
}
```

That means changes under `../package/` are picked up by this Unity project without republishing anything.

## Basic Workflow

1. Open `.TestProject/` in Unity 2021.3 or later.
2. Wait for Unity to finish importing and for the package to initialize.
3. Run bridge commands from the Unity project directory, not the repo root.
4. Check the Unity Console for `[CodexBridge]` logs.

Example:

```bash
open -a "Unity" .TestProject/
cd .TestProject
python3 ../skill/src/codex_unity_bridge/cli.py get-status
python3 ../skill/src/codex_unity_bridge/cli.py compile
python3 ../skill/src/codex_unity_bridge/cli.py get-console-logs --limit 10 --filter Error
```

## Important Working Directory Rule

The CLI writes into the current Unity project's `.codex-unity-bridge/` directory. If you run the command from the wrong directory, the CLI and Unity will look at different runtime folders and the command will time out.

Correct:

```bash
cd /path/to/codex-unity-bridge/.TestProject
python3 ../skill/src/codex_unity_bridge/cli.py get-status
```

Incorrect:

```bash
cd /path/to/codex-unity-bridge
python3 skill/src/codex_unity_bridge/cli.py get-status
```

## Verifying the Package Loaded

Once Unity opens:

1. Open `Window > Package Manager`
2. Confirm `ProdFact Codex Unity Bridge` appears as a local package
3. Confirm `.TestProject/.codex-unity-bridge/` is created
4. Confirm the Unity Console shows `[CodexBridge]` initialization logs

## Troubleshooting

### Unity Editor not detected

- Ensure `.TestProject` is the project currently open in Unity
- Confirm `.TestProject/.codex-unity-bridge/` exists
- Check the Unity Console for package initialization errors

### Package does not resolve

- Confirm `Packages/manifest.json` contains `"com.prodfact.codex-bridge": "file:../../package"`
- Confirm `../package/package.json` exists
- Refresh the Package Manager window

### Command timed out

- Run the CLI from `.TestProject/`
- Confirm Unity is not blocked by compile/import errors
- Check for `[CodexBridge]` errors in the Unity Console

## What Is Tracked

The test project commits only the minimum useful files:

- `ProjectSettings/`
- `Packages/manifest.json`
- `.gitignore`
- `README.md`
- `VALIDATION.md`

Unity-generated folders such as `Library/`, `Temp/`, `Logs/`, and `.codex-unity-bridge/` remain ignored.

## Related Docs

- [AGENTS.md](../AGENTS.md)
- [README.md](../README.md)
- [skill/SKILL.md](../skill/SKILL.md)
- [skill/references/COMMANDS.md](../skill/references/COMMANDS.md)

# Run all commands
python3 src/codex_unity_bridge/cli.py --help

# Close Unity
# Use Cmd+Q or Unity > Quit
```
