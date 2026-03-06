# Usage

## Runtime Protocol

Codex Unity Bridge uses a file-based protocol rooted at `.codex-unity-bridge/` in the Unity project.

Files:

- command file: `.codex-unity-bridge/command.json`
- response files: `.codex-unity-bridge/response-{id}.json`

The Python CLI writes commands, the Unity package polls for them, and Unity writes structured JSON responses back.

## CLI Examples

```bash
codex-unity-bridge run-tests --mode EditMode
codex-unity-bridge run-tests --mode PlayMode --filter "Gameplay"
codex-unity-bridge compile
codex-unity-bridge refresh
codex-unity-bridge get-status
codex-unity-bridge get-console-logs --limit 20 --filter Error
codex-unity-bridge play
codex-unity-bridge pause
codex-unity-bridge step
codex-unity-bridge health-check
```

## Command Shape

Example command file:

```json
{
  "id": "test-001",
  "action": "run-tests",
  "params": {
    "testMode": "EditMode",
    "filter": "Gameplay"
  }
}
```

Example response:

```json
{
  "id": "test-001",
  "action": "run-tests",
  "status": "success",
  "duration_ms": 1250,
  "result": {
    "passed": 10,
    "failed": 0,
    "skipped": 0
  }
}
```

Status values:

- `running`
- `success`
- `failure`
- `error`

## Unity Menu

The package adds these items under `Tools > Codex Bridge`:

- `Show Status`
- `Cleanup Old Responses`
- `Reset Processing State`

## Using Through Codex

Once the skill is installed, Codex can invoke the bridge from natural prompts such as:

- `Run the Unity tests in EditMode`
- `Check whether Unity is compiling`
- `Show the last 10 error logs from Unity`
- `Refresh the asset database`

## Notes on Coexistence

This fork intentionally does not reuse the original Claude bridge runtime directory. If both packages are installed in one Unity project:

- Claude bridge uses `.unity-bridge/`
- Codex Unity Bridge uses `.codex-unity-bridge/`

That separation prevents both bridges from reading or deleting each other's command files.

## More Detail

- [Skill Reference](../skill/SKILL.md)
- [Command Reference](../skill/references/COMMANDS.md)
- [Architecture](ARCHITECTURE.md)
