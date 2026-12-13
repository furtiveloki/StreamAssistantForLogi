# Claude Subagents

Five Claude Code subagents work on this repo. Each one knows a narrow job, so it doesn't start from scratch the way a generic agent does. Claude Code picks one when a request matches its description. You can also name it directly, for example "use docs-sync on this branch".

- Two are specific to this project and live in `.claude/agents/`.
- Three come from the plugins listed in `.claude/settings.json`, which Claude Code offers to install when you trust the folder. They read this repo's rules from `AGENTS.md` (its "Docs that must change with the code" table and "CI" section), so keep those sections current.

Other AI tools don't load these files, but they are plain Markdown instructions. Read the agent's file and follow it by hand if your tool has no subagents.

## The Agents

| Agent | From | Edits files | Use it to |
|-------|------|-------------|-----------|
| `pr-checker` | `engineering-standards` plugin | No | Triage open GitHub PRs: CI, mergeability, Dependabot bump risk (patch bumps auto-merge, minor and major don't), and the repo's rules in `AGENTS.md`. Never merges, approves, comments or closes. |
| `docs-sync` | `engineering-standards` plugin | No | Before committing, check a diff for the docs that should change with it, using the table in `AGENTS.md`. Reports paste-ready fixes. |
| `sdk-researcher` | `logi-actions-sdk` plugin | No | Answer Logi Actions SDK questions from the SDK docs and verified notes, with a source and a confidence label for each answer. |
| `obs-protocol` | `.claude/agents/` | No | Answer OBS WebSocket and obs-websocket-dotnet questions against the library version the plugin uses, from the library source at that version and the protocol spec. |
| `icon-designer` | `.claude/agents/` | Yes | Add or change button icons and action symbols through `tools/icons/`, following `icon-style.md`. Doesn't commit. |

## Suggested Workflow

1. Plan the change in the main session, and name the files it will touch.
2. Implement it, test first. In a session the maintainer is watching, work on `main`. A subagent that edits code without that step-by-step review works on its own `agent/<topic>` branch in a separate git worktree, opens a PR and stops; it never merges its own PR.
3. Review the diff with `/code-review` and `docs-sync`. Use a different agent from the one that wrote the code.
4. Build with the plugin link on, check on a device, and commit.

Steps 2 and 3 can run for several backlog items at once if their files don't overlap. Device checks stay with a person, one item at a time.

## Building From an Agent

Every build of `src/OBSStudioForLogiPlugin.csproj` writes the Logi Plugin Service's `.link` file to point at that build's `bin/` and reloads the plugin. A build in another worktree therefore takes over the device. Agents that build or test pass a scratch folder instead:

```bash
dotnet test tests/OBSStudioForLogiPlugin.Tests/OBSStudioForLogiPlugin.Tests.csproj -p:PluginDir=<scratch-dir>/pluginlink/
```

The build still asks the service to reload the plugin, which is harmless. Prefer running tests in one worktree at a time: a few tests (`DoubleTapHelperTests`, `ConnectionManagerTests`) wait on real timers and are the first to fail under heavy CPU load.

## Changing an Agent

Agent files use Claude Code's subagent format: YAML frontmatter (`name`, `description`, `tools`) and a Markdown body. The `description` decides when Claude Code picks the agent, so keep it specific. Keep read-only agents read-only by leaving `Edit` and `Write` out of `tools`. Agents point at the `docs/ai/` files rather than copying their rules, so a rule only has to change in one place. When a doc an agent relies on is renamed or restructured, update the agent in the same commit.

The plugin agents are maintained in their own repositories (`furtiveloki/engineering-standards` and `furtiveloki/claude-plugins`). To change what they check here, change `AGENTS.md`; to change how they work, open an issue or PR there.
