# BranchGuard

**Clean your branches. Protect your work.**

BranchGuard is a cross-platform desktop application that intelligently analyzes your local Git branches against remote repository state — identifying which branches are safe to delete, which need a second look, and which to leave alone, with a clear explanation for every recommendation.

It's not a Git client. It's a focused tool that answers one question well:

> **Which of my local branches can I safely delete?**

---

## Screenshots

<!--
  Add your screenshots to docs/screenshots/ using these filenames,
  or update the paths below to match whatever you name them.
-->

### Main window — branch scan results
<img width="616" height="401" alt="image" src="https://github.com/user-attachments/assets/184d3def-2f74-4326-baf3-889a5e9e0268" />


### Settings — protected branch patterns
<img width="607" height="671" alt="image" src="https://github.com/user-attachments/assets/516e0401-12a6-41d2-91c8-70d38f21577f" />


---

## Features

- **Local branch analysis** — scans every local branch in a repository
- **Remote sync** — compares against GitHub to detect deleted remote branches and merged pull requests
- **Safety scoring** — a transparent 0–100 score per branch, built from multiple signals (never a single condition)
- **Explainable recommendations** — every `Safe to Delete` / `Needs Review` / `Keep` / `Protected` verdict comes with the reasons behind it
- **Protected branch patterns** — configure exact names or wildcard patterns (`release/*`, `hotfix/*`) that are never offered for deletion
- **Safe deletion by default** — uses `git branch -d` semantics; force-delete is never the default
- **Dry-run preview** — see exactly what would be deleted before anything happens
- **Deletion history** — records the last commit SHA of every deleted branch for recovery
- **Local persistence** — repositories, scan history, and deleted-branch records are stored in a local SQLite database; nothing leaves your machine except the GitHub API calls you configure

---

## Tech Stack

| Layer | Technology |
|---|---|
| UI | Avalonia UI (MVVM) |
| Language / Runtime | C# / .NET 8 |
| Git integration | LibGit2Sharp |
| Remote provider | GitHub REST API (via Octokit) |
| Persistence | SQLite (EF Core) |
| Credential storage | OS-native secure credential store |

---

## Architecture

```
BranchGuard
├── BranchGuard.Domain          # Entities, enums — no dependencies
├── BranchGuard.Application     # Interfaces, use cases, safety engine
├── BranchGuard.Infrastructure  # Git, GitHub, SQLite, secure storage implementations
├── BranchGuard.Desktop         # Avalonia UI (Views, ViewModels)
└── BranchGuard.Tests           # Unit tests
```

Domain and Application layers have no dependency on Avalonia — the safety-scoring logic can be tested, reused, or ported to another UI without touching the core.

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Git installed and available on your `PATH`
- (Optional) A GitHub personal access token, if you want pull-request/remote-branch sync

### Build

```bash
git clone https://github.com/<your-username>/BranchGuard.git
cd BranchGuard
dotnet restore
dotnet build
```

### Set up the local database

```bash
cd BranchGuard.Infrastructure
dotnet ef database update --startup-project ../BranchGuard.Desktop
cd ..
```

### Run

```bash
dotnet run --project BranchGuard.Desktop
```

### Run tests

```bash
dotnet test
```

---

## Usage

1. Launch BranchGuard and paste the path to a local Git repository.
2. Click **Scan Repository** — BranchGuard analyzes every local branch and, where a GitHub remote and token are configured, cross-references pull request state.
3. Review the recommendations — each branch shows a safety score and status.
4. Select the branches you want to remove and preview the cleanup.
5. Confirm — only then are branches actually deleted, using safe (non-force) Git operations.

---

## Safety Principles

- **Never a single signal.** A deleted remote branch alone does not mean "safe to delete" — BranchGuard weighs merge status, pull request state, unique commits, and branch age together.
- **Explain everything.** No recommendation is shown without the reasons behind it.
- **Nothing destructive without confirmation.** Dry-run preview is available before every cleanup.
- **Force delete is opt-in only**, with an explicit warning — never the default.

---

## Roadmap

- [x] Local Git analysis + safety engine
- [x] GitHub integration
- [x] Protected branch configuration
- [x] Dry-run cleanup workflow
- [ ] GitLab integration
- [ ] Branch recovery UI
- [ ] Scan history dashboard
- [ ] CLI companion

---

## License

Coming Soon
