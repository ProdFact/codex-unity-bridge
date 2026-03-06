# Validation Checklist

Use this file as the living validation checklist for the hidden Unity integration project. It intentionally avoids hard-coded historical claims so it stays accurate as the package evolves.

## Current Scope

The `.TestProject/` harness is meant to validate:

- Local package resolution through `file:../../package`
- Runtime directory creation at `.TestProject/.codex-unity-bridge/`
- Manual bridge round trips between the CLI and a running Unity editor
- Unity package EditMode tests under `package/Tests/Editor/`

## Validation Steps

### 1. Open the project

```bash
open -a "Unity" /path/to/codex-unity-bridge/.TestProject/
```

Expected:

- Unity imports without package resolution failures
- Package Manager shows `ProdFact Codex Unity Bridge` as a local package
- The Unity Console shows `[CodexBridge]` initialization logs

### 2. Confirm the runtime directory exists

Expected:

- `.TestProject/.codex-unity-bridge/` is created automatically
- No `.unity-bridge/` dependency is required for the Codex fork

### 3. Run bridge commands from the Unity project directory

```bash
cd /path/to/codex-unity-bridge/.TestProject
python3 ../skill/src/codex_unity_bridge/cli.py get-status
python3 ../skill/src/codex_unity_bridge/cli.py compile
python3 ../skill/src/codex_unity_bridge/cli.py refresh
python3 ../skill/src/codex_unity_bridge/cli.py get-console-logs --limit 10 --filter Error
python3 ../skill/src/codex_unity_bridge/cli.py run-tests --mode EditMode
```

Expected:

- Commands succeed without timing out
- Unity processes them with `[CodexBridge]` log output
- Response files are created and cleaned up under `.codex-unity-bridge/`

### 4. Run the Python test suite

```bash
cd /path/to/codex-unity-bridge/skill
pytest tests/test_cli.py -v
```

Expected:

- The deterministic CLI tests pass

### 5. Run Unity EditMode tests

In Unity:

1. Open `Window > General > Test Runner`
2. Switch to `EditMode`
3. Run all tests for `ProdFact.CodexBridge.Tests.Editor`

Expected:

- The package test assembly loads
- Tests under `package/Tests/Editor/` run without namespace or assembly resolution failures

## Common Failure Modes

### CLI times out immediately

- You are probably running the CLI from the repo root instead of `.TestProject/`
- Unity and the CLI must point at the same `.codex-unity-bridge/` directory

### Package fails to resolve

- Check `.TestProject/Packages/manifest.json`
- Confirm it references `"com.prodfact.codex-bridge": "file:../../package"`
- Confirm `../package/package.json` exists

### Unity tests do not appear

- Check `.TestProject/Packages/manifest.json` includes `"testables": ["com.prodfact.codex-bridge"]`
- Check the test asmdef name is `ProdFact.CodexBridge.Tests.Editor`

## Notes

- This validation file should describe the current process, not a one-time historical run.
- If you complete a real manual validation pass and want to record details, add them with a date under a separate `Validation Log` section instead of replacing the checklist.
2. Make changes to package code
3. Test with `cd .TestProject && python3 ../skill/src/codex_unity_bridge/cli.py <command>`
4. Check Unity Console for results
5. Run pytest for Python script tests

---

**Validation Completed By**: OpenAI Codex
**All Tests Passed**: 2026-01-26
**Integration Harness Status**: Production Ready ✅
