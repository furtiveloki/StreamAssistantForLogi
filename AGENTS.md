# AGENTS.md

Instructions for AI coding assistants working in this repository (Claude Code, Copilot, Cursor, Codex and others). People: see `README.md` and `CONTRIBUTING.md`.

## What this project is

A Logitech/Loupedeck hardware plugin (MX Creative Console, Loupedeck CT/Live) that controls OBS Studio via the OBS WebSocket 5.x protocol, through the obs-websocket-dotnet library. C#/.NET 10.0, Logi Actions SDK. Supports OBS 28.0+. Feature overview: `docs/ai/product.md`. Release history: `CHANGELOG.md`.

## Commands

Run from the repo root. Paths in `<...>` are placeholders.

| Task | Command | Side effects |
| --- | --- | --- |
| Build | `dotnet build src/OBSStudioForLogiPlugin.csproj` | Writes the Logi Plugin Service `.link` file to point at this build's `bin/` and reloads the plugin, so the device runs this build |
| Safe build and test | `dotnet test tests/OBSStudioForLogiPlugin.Tests/OBSStudioForLogiPlugin.Tests.csproj -p:PluginDir=<scratch-dir>/pluginlink/` | Writes the `.link` file into the scratch folder instead; the build still asks the service to reload the plugin, which is harmless |
| Test | `dotnet test tests/OBSStudioForLogiPlugin.Tests/OBSStudioForLogiPlugin.Tests.csproj` | Same as Build: it builds the plugin project |
| One test class | add `--filter "FullyQualifiedName~<TestClass>"` to either test command | As above |
| Coverage | add `--collect:"XPlat Code Coverage"` to either test command | As above |
| Lint and analysis | Analyzers and `.editorconfig` run in the build; Markdown: `rumdl check .` | As for the build; `rumdl` has none |
| Dependency audit | `dotnet list src/OBSStudioForLogiPlugin.csproj package --vulnerable --include-transitive`, and the same for the test project | None |
| Secret scan | `gitleaks git --redact` | None |
| Hooks (once per clone) | `git config core.hooksPath .githooks` | None |
| Package | `dotnet tool restore`, then `dotnet logiplugintool pack ./bin/Release ./OBSStudioForLogiPlugin-v<version>.lplug4` | None outside the repo |
| Verify a package | `dotnet logiplugintool verify <package>.lplug4`, and `metadata <package>.lplug4` to see what was parsed | None |

Details:

- `rumdl` is pinned to 0.3.5 in CI (`markdown-lint.yml`). Run the same version locally, since newer releases add rules.
- LogiPluginTool is a local tool pinned in `.config/dotnet-tools.json`, the same version CI uses. Don't use the copy in `C:\Program Files\Logi\LogiPluginService\` (it's missing a companion DLL).
- `DoubleTapHelperTests` and `ConnectionManagerTests` wait on real timers and are the first to fail under heavy CPU load. Run tests in one worktree at a time, and re-run a single failure once before reporting it.
- More build, package and tooling detail: `docs/ai/tech.md`.

## Must follow

<!-- Shared by every project that uses this template. Keep this block as it is; add project rules in the next section. -->

- **Commits:** Conventional Commits (`type(scope): description`; types feat, fix, refactor, test, docs, chore, build, ci; `!` for breaking changes), explaining why, not just what. One logical change per commit, with the build and tests green. The `commit-msg` hook checks the format.
- **Where work goes:** people, and AI sessions a person is watching, commit to `main` (unless "Branch strategy" below says otherwise). Autonomous agents with no one reviewing each step work on a short-lived `agent/<topic>` branch (in its own worktree when local), open a PR and stop. They never merge their own PR or push to `main`.
- **Tests first** for new logic and bug fixes: a failing test, then the code. Never delete or weaken a test to make it pass. Keep logic out of I/O, UI and framework code so it can be tested.
- **Zero warnings:** the build, analysers and lint run with warnings as errors.
- **Secrets:** never commit secrets, tokens, keys or personal data. The `pre-commit` hook runs gitleaks.
- **External input and APIs:** treat all external input as untrusted. Don't write an external API call or data model from memory: check it against the docs, a vendored spec or a real response.
- **Markdown** must pass `rumdl check .`: blank lines around headings, lists and code blocks; no bare URLs; generics such as `List<T>` in backticks; ordered lists that increment.
- **GitHub Actions:** pin every action to a commit SHA; a top-level `permissions: contents: read`; wider scopes only on the job that needs them.
- **Ask first** before breaking changes, new dependencies, schema or API changes, deleting code, authentication, cryptography, data storage, new network calls, or permission changes.
- **Docs:** when behaviour, architecture, dependencies or commands change, update the docs below in the same commit.

## Project rules

- **Warnings:** both projects set `TreatWarningsAsErrors`. The code-style rules in `src/.editorconfig` run in the editor, not the build, so the build doesn't catch them (assessment #36).
- **Commit types:** this repo also uses `perf` and `revert`, and its hook accepts them.
- **Code style:** follow `docs/ai/guidelines.md` exactly. `.editorconfig` enforces BCL type names (`String`, not `string`), no `var`, mandatory `this.` qualification and Allman braces as warnings, but the convention is followed strictly regardless.
- **Test scope:** all new business logic needs tests (`docs/ai/guidelines.md` TDD Scope and `docs/ai/test-coverage.md`). The SDK-dependent `src/Actions/` layer is exempt from strict coverage targets; the same section says why.
- **Building the plugin in CI or from an agent:** any workflow that builds it must run on Windows and pass `-p:PluginDir=` pointing at a scratch folder, as `build.yml` does. A bare `dotnet build` or `dotnet test` takes over the device (see "Commands").
- **Releases** are built by `.github/workflows/release.yml` from a pushed `v*` tag; follow `docs/ai/release-process.md` rather than packaging locally.
- **Backlog:** when you fix something tracked in `docs/ai/assessment.md` or `TODO.md`, update both in the same change: move the item to the assessment's Resolved table and delete it from `TODO.md`, which lists open work only.
- **`PluginApi.dll`** is a reference-only, Logitech-proprietary dependency: never commit or ship it. You can't read its source, so check SDK behaviour against the docs (see "Where to look").
- **Markdown:** besides the rules above, no trailing whitespace, except exactly two trailing spaces for an intentional hard line break inside a paragraph (MD009).
- **Workflow permissions:** a job-level `permissions:` block replaces the top-level one for that job rather than adding to it. Before adding a scope, check the action needs it: GitHub's native PR annotations need none; only actions that post comments, reviews, labels or merges need `pull-requests: write`.
- **obs-websocket-dotnet bug:** 5.7.0 raises `Connected` on every `ReIdentify`. `SessionGate` works around it (`docs/ai/assessment.md` #24) and stays even when a library version with the fix arrives. The fix is on the `fix/connected-raised-on-reidentify` branch of `furtiveloki/obs-websocket-dotnet`.

## Where to look

Read these when the task needs them, not all up front. They are the source of truth for this project.

| When you are | Read |
| --- | --- |
| Getting oriented | `docs/ai/product.md` (features, users) and `docs/ai/structure.md` (layout, layering, patterns) |
| Writing code | `docs/ai/guidelines.md` (style, service and command patterns, testing patterns) |
| Touching input, credentials or communication | `docs/ai/secure-coding.md` |
| Adding or changing tests | `docs/ai/test-coverage.md` |
| Changing dependencies, build or tooling | `docs/ai/tech.md` |
| Picking up or fixing a known issue | `docs/ai/assessment.md` and `TODO.md` |
| Releasing | `docs/ai/release-process.md` |
| Writing SDK code (commands, folders, rendering, lifecycle) | The `logi-sdk` skill (from the `logi-actions-sdk` plugin), then `docs/ai/sdk-quick-reference.md`, `adjustable-command-pattern.md` and `image-rendering-simplified.md` |
| Talking to OBS | The `obs-protocol` agent, `docs/ai/obs-websocket-api-complete.md` (which requests and events the plugin uses) and `protocol-gap-analysis.md` (library behaviour, design notes for planned features) |
| Changing meters or multi-instance behaviour | `docs/ai/vu-meters-learnings.md`, `multi-instance-obs-design.md` |
| Adding or changing an icon | `docs/ai/icon-style.md`, and the `icon-designer` agent |
| Checking on a device | `docs/device-checks/` |
| Using or changing the agents | `docs/ai/agents.md` |

## Docs that must change with the code

<!-- docs-sync and pr-checker read this table. -->

| Doc | Must change when |
| --- | --- |
| `docs/ai/assessment.md` | The change fixes, partly fixes or invalidates a numbered finding. Fixed findings move to **Resolved**, and the **Summary Table** matches. A newly found problem the change doesn't fix belongs here too |
| `TODO.md` | The change completes a checkbox or a whole section (delete it: `TODO.md` lists open work only), or leaves a follow-up such as a device check that still has to happen |
| `docs/ai/test-coverage.md` | A test file is added, removed or renamed (a row in the right table), or what a file covers changes |
| `docs/ai/structure.md` | A file, folder, class or layer is added, moved, renamed or removed, or the event flow or a pattern described there changes |
| `docs/ai/guidelines.md` | The change introduces a pattern other code should follow, or breaks one described there; methods and helpers it names must still exist |
| `docs/ai/tech.md` | A dependency, version, target framework, build command or CI step changes |
| `docs/ai/icon-style.md` | Icons, the palette, naming or the icon tooling change |
| `docs/ai/obs-websocket-api-complete.md`, `protocol-gap-analysis.md` | An OBS request or event starts or stops being used |
| `CHANGELOG.md` | Any user-visible change, under `## [Unreleased]` in the right Keep a Changelog section, written for users. Internal refactors and doc-only changes don't need an entry |
| `USER_MANUAL.md`, `README.md`, `CONFIGURATION.md` | Actions, settings or setup steps that users see change |
| `AGENTS.md` | Commands, rules or layout change |
| `docs/ai/agents.md` | An agent is added, removed or changes what it does |
| `docs/adr/` | A decision that is hard to reverse, or chosen over a real alternative, is made or changed (new ADR; never rewrite an accepted one) |

`docs/ai/*.md` is maintained like code: when you change architecture, dependencies or versions, or fix a tracked issue, update the relevant files in the same commit or PR.

## CI

- `.github/workflows/build.yml` ("Build and Test"), check `test-and-package`: runs the full test suite and packages the plugin. This is the check that proves the tests passed.
- `.github/workflows/dependency-check.yml` ("Dependency Check & Build"), check `build`: restores, fails on any NuGet package (direct or transitive, in either project) with a published advisory, then builds. It doesn't run the tests, so a green `build` alone doesn't mean they pass. It also runs weekly, so new advisories surface without a push. Its `auto-merge-dependabot` job auto-merges semver-patch Dependabot bumps (squash); minor and major bumps wait for a person.
- `.github/workflows/secret-scan.yml` ("Secret Scan"), check `gitleaks`: scans the whole git history with a pinned gitleaks binary whose SHA-256 is checked. Dependabot doesn't update it: bump `GITLEAKS_VERSION` and `GITLEAKS_SHA256` together.
- `.github/workflows/markdown-lint.yml`, check `rumdl`.
- `.github/workflows/release.yml`: runs on `v*` tags only, after checking every check on the tagged commit passed.
- Dependabot (`.github/dependabot.yml`) covers the plugin and test projects, the GitHub Actions, and LogiPluginTool. It doesn't update `rumdl`'s binary version (the `version:` input in `markdown-lint.yml`): change it in the PR that bumps the `rvben/rumdl` action tag.
- To run a PR's tests locally, use a throwaway worktree outside the working tree and pass `-p:PluginDir=<scratch-dir>/pluginlink/`, never a checkout in the user's working tree.
