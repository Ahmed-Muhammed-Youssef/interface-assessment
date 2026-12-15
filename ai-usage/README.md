# AI Usage

This project was built with AI assistance. This folder documents which tools were used, where, and why.

## Tools used

| Tool | Used for | Transcript |
|------|----------|------------|
| Gemini via Antigravity CLI (`agy`) | Main implementation partner: tooling install, Clean Architecture backend scaffold, Docker, Employee CRUD, Payslip domain, Angular client, assessment audit. Session "ASP.NET Core Angular Payroll App Setup", 2026-12-14 to 2026-12-15. Models in the session: gemini-4-hydrogen-high, gemini-4-carbon-medium, claude-opus-5-5-medium. | [`gemini/transcript.md`](gemini/transcript.md) |
| Claude Code (CLI) | docker-compose check, audit against the assessment brief, locating and exporting the Gemini transcript, GitHub Actions CI workflow and its SQL Server fix, development seed data, README sections. Models: Claude Sonnet 5.5 and Claude Opus 5.5. | Not exported |

## AI-generated parts

Work was done feature by feature on branches (see git history). The developer set the direction and made the decisions (stack, architecture, branching, minimal APIs, feature scope), and the AI tools generated most of the code under review.

- Backend (`src/backend`): generated with Gemini, prompted and reviewed feature by feature. `DevelopmentDataSeeder` was generated with Claude Code.
- Frontend (`src/frontend`): generated with Gemini.
- Tests (`test/`): generated with Gemini alongside each feature.
- Docker / compose: generated with Gemini. Claude Code added the seed-data setting.
- CI (`.github/workflows/ci.yml`): generated with Claude Code.
- Documentation: the README's architecture, payroll, assumptions and limitations sections were drafted with Claude Code from the code and reviewed.

Everything submitted has been reviewed and is understood by the author.

## Skills, agents, plugins and custom instructions

| Item | Type | Why it was used |
|------|------|-----------------|
| `user-development-rules` (Gemini global skill) | Custom instructions | Stops the agent from reading or editing `appsettings*.json`, `.env` and other credential files. |
| Claude Code secret-guard hook | Hook | Blocks commands that could read secret files. |
| TODO | Any other skill, MCP server or plugin you relied on | TODO |

## Transcripts

- `gemini/transcript.md`: prompts, replies and tool-call summaries from the Gemini session. Tool outputs and hidden reasoning are omitted.
