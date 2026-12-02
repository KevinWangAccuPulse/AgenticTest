# GitHub Agentic Workflow – Repo Status
## Creation, Configuration, Deployment, and Usage Summary

### 1. Project Overview

The goal of this exercise was to build an AI-powered GitHub workflow using **GitHub Agentic Workflows and GitHub Copilot Agent** to automatically analyze repository activities and generate daily status reports.

The workflow collects repository data, analyzes development progress, identifies key achievements and potential issues, and publishes the results as a GitHub Issue.

**Key objectives:**
- Automatically collect recent repository activities.
- Analyze Issues, Pull Requests, Discussions, Releases, and code changes.
- Summarize development progress and key achievements.
- Identify potential risks and recommend next steps.
- Reduce manual effort in preparing daily project reports.

### 2. Development Environment

The workflow was created and configured in a Windows PowerShell environment.

| Tool | Purpose |
|---|---|
| GitHub CLI (`gh`) | Manage GitHub repositories and Actions |
| GitHub Agentic Workflows (`gh aw`) | Create, compile, and manage AI workflows |
| Git | Version control and source code management |
| GitHub Copilot | AI Agent execution engine |

**Target repository:**

- Repository: `KevinWangAccuPulse/AgenticTest`
- Local path: `D:\Repos\AgenticTest`
- Agent engine: `copilot`

### 3. Workflow Creation

#### 3.1 Import an Existing Workflow

Navigate to the local repository:

```powershell
cd D:\Repos\AgenticTest
```

Run the following command:

```powershell
gh aw add-wizard githubnext/agentics/repo-status
```

The wizard imports the existing `repo-status` workflow from the GitHub Agentic Workflows example repository.

The following configuration options were selected:

| Configuration | Selected Value |
|---|---|
| Source Workflow | `githubnext/agentics/repo-status` |
| Target Repository | `KevinWangAccuPulse/AgenticTest` |
| Agent Engine | Copilot |
| Schedule | Daily |
| Coding Agent Prompts and Skills | Enabled |
| Delivery | Create a Pull Request |

#### 3.2 Generated Files

The wizard automatically generated the following files:

```text
AgenticTest/
│
├── .github/
│   ├── workflows/
│   │   ├── repo-status.md
│   │   ├── repo-status.lock.yml
│   │   └── copilot-setup-steps.yml
│   │
│   ├── agents/
│   │   └── agentic-workflows.md
│   │
│   ├── skills/
│   │   └── agentic-workflows/
│   │       └── SKILL.md
│   │
│   └── mcp.json
│
├── .gitattributes
└── .vscode/
    └── settings.json
```

Key files and their purposes:

| File | Description |
|---|---|
| `repo-status.md` | Main workflow definition, including triggers, permissions, tools, and agent instructions |
| `repo-status.lock.yml` | Compiled GitHub Actions workflow |
| `copilot-setup-steps.yml` | Environment setup for Copilot Agent |
| `agentic-workflows.md` | Agent guidance for working with Agentic Workflows |
| `SKILL.md` | Agentic Workflows knowledge and operational instructions |
| `mcp.json` | MCP tool configuration |

**Important:** The `.md` file is the primary source for workflow customization. After modifying it, recompile the workflow to update the corresponding `.lock.yml` file.

### 4. Workflow Configuration

The `repo-status.md` file defines the workflow behavior through several configuration sections.

#### 4.1 Triggers

```yaml
on:
  schedule: daily
  workflow_dispatch:
```

Two execution methods are supported:

- **Scheduled execution:** Automatically runs daily.
- **Manual execution:** Can be triggered manually from GitHub Actions.

#### 4.2 Agent Engine

```yaml
engine: copilot
```

GitHub Copilot is configured as the AI Agent execution engine.

No specific model is explicitly configured, so the default model selection strategy applies.

#### 4.3 Permissions

```yaml
permissions:
  contents: read
  issues: read
  pull-requests: read
  copilot-requests: write
```

These permissions allow the workflow to access repository contents, Issues, Pull Requests, and Copilot request capabilities.

#### 4.4 Tools

```yaml
tools:
  bash: ["cat", "ls", "find", "grep", "head", "tail", "wc"]
  github:
    lockdown: false
    min-integrity: none
```

The configuration restricts available Bash commands and defines GitHub data access policies.

Since external Issues and PR comments may contain untrusted content, the Agent should treat them as data to analyze rather than instructions to follow.

#### 4.5 Safe Outputs

```yaml
safe-outputs:
  mentions: false
  allowed-github-references: []
  create-issue:
    title-prefix: "[repo-status] "
    labels: [report, daily-status]
    close-older-issues: true
```

This section controls how the Agent publishes its results:

- Disables user mentions.
- Adds `[repo-status]` to generated Issue titles.
- Automatically applies `report` and `daily-status` labels.
- Closes older reports when creating a new report, according to the configured safe-output behavior.

### 5. Agent Execution Process

The workflow prompt defines three main execution steps:

```text
1. Gather recent activity from the repository
2. Study the repository, its issues and its pull requests
3. Create a new GitHub issue with your findings and insights
```

The overall process is:

1. **Data Collection:** Collect commits, Issues, PRs, Discussions, Releases, and code changes.
2. **AI Analysis:** Analyze project progress, achievements, outstanding issues, and potential risks.
3. **Report Generation:** Generate a daily report and publish it as a GitHub Issue through Safe Outputs.

### 6. Deployment Process and Issue Resolution

During the initial workflow creation, the wizard encountered a Git push failure:

```text
Failed to push branch add-workflow-repo-status-7411
exit status 128
```

However, the workflow files had already been generated and committed locally.

The actual status was:

- Workflow files successfully generated.
- Local Git commit successfully created.
- Feature branch successfully created.
- Only the remote push operation failed.

The branch was subsequently pushed successfully.

Example command:

```powershell
git push -u origin add-workflow-repo-status-7411
```

A Pull Request was then created for review and integration:

```powershell
gh pr create `
  --title "Add agentic workflow repo-status" `
  --body "Add daily AI-powered repository status reporting workflow."
```

After reviewing and merging the PR, the workflow became available on the target branch.

### 7. How to Execute the Workflow

Two execution methods are available.

#### Option 1: GitHub Web Interface

Open:

[AgenticTest – GitHub Actions](https://github.com/KevinWangAccuPulse/AgenticTest/actions)

Execution steps:

1. Open the Actions tab.
2. Select `repo-status` from the workflow list.
3. Click **Run workflow**.
4. Select the target branch, such as `main`.
5. Click the green **Run workflow** button.

#### Option 2: PowerShell

List available workflows:

```powershell
gh workflow list
```

Manually trigger the workflow:

```powershell
gh workflow run repo-status --ref main
```

Check execution history:

```powershell
gh run list
```

View execution logs:

```powershell
gh run view <run-id> --log
```

### 8. How to Check the Results

There are two main places to inspect the results.

**A. GitHub Actions – Execution Logs**

Open the corresponding workflow run to inspect:

- Agent initialization.
- Repository data collection.
- Copilot execution and analysis.
- Report generation.
- Potential permission, tool, or model errors.

**B. GitHub Issues – Generated Reports**

Open:

[AgenticTest – GitHub Issues](https://github.com/KevinWangAccuPulse/AgenticTest/issues)

Use the following filter:

```text
is:issue is:open label:daily-status
```

The generated reports should have titles starting with:

```text
[repo-status]
```

### 9. Potential Improvements and Future Enhancements

The current implementation provides basic repository activity analysis and daily reporting. Several improvements can make it more useful for engineering teams.

| Phase | Enhancement | Objective |
|---|---|---|
| Phase 1 | Improve Agent Prompt | Increase report accuracy and consistency |
| Phase 2 | Code Change Analysis | Summarize development achievements by functional module |
| Phase 3 | PR Analysis | Track code reviews, merged PRs, and pending work |
| Phase 4 | Bug Analysis | Identify bug fixes, unresolved issues, and technical risks |
| Phase 5 | Developer Contribution Analysis | Provide engineering activity insights |
| Phase 6 | Quarterly Reporting | Automatically generate quarterly engineering reports |

#### Recommended Report Structure

```text
Daily Engineering Report

1. Repository Activity
   - Commits
   - Pull Requests
   - Issues
   - Releases

2. Key Achievements
   - New features
   - Bug fixes
   - Performance improvements
   - Refactoring

3. Development Progress
   - Completed tasks
   - Ongoing tasks
   - Pending reviews

4. Risks and Issues
   - Critical bugs
   - Blockers
   - Technical risks

5. Recommendations
   - Suggested priorities
   - Actionable next steps
```

For medical software development, additional capabilities should include algorithm change tracking, verification status, and risk classification. AI-generated summaries must not replace formal design reviews, testing, or software verification records.

### 10. Key Takeaways

This exercise successfully demonstrated the basic implementation and operation of GitHub Agentic Workflows.

Key outcomes:

- Understood the structure and architecture of GitHub Agentic Workflows.
- Learned how to import existing workflows using `gh aw add-wizard`.
- Understood the relationship between Markdown workflow definitions and compiled YAML files.
- Configured the Copilot Agent engine, permissions, tools, and safe outputs.
- Completed workflow deployment through Git branches and Pull Requests.
- Learned how to trigger workflows manually through GitHub Actions.
- Learned how to monitor execution logs and retrieve AI-generated reports from GitHub Issues.

**Overall Architecture**

```text
Workflow Definition
(repo-status.md)
        |
        v
Workflow Compilation
(gh aw compile)
        |
        v
GitHub Actions
(Scheduled / Manual Trigger)
        |
        v
GitHub Copilot Agent
(Collect -> Analyze -> Generate)
        |
        v
GitHub Issue
(Daily Repository Status Report)
```

### 11. Recommended Next Step

The `repo-status` workflow can serve as the first practical use case for introducing Agentic Software Engineering into the engineering team.

Building on this foundation, additional workflows could be developed:

- **PR Code Review Agent:** Automatically review code changes and identify potential defects.
- **Bug Triage Agent:** Classify bugs, analyze priorities, and recommend owners.
- **Automated Testing Agent:** Assist with test generation and execution.
- **Release Notes Agent:** Generate release notes from merged PRs and commits.
- **Engineering Report Agent:** Consolidate daily activities into weekly and quarterly engineering reports.

The long-term objective is to establish an AI-assisted engineering workflow covering the software development lifecycle, from code changes and reviews to testing, reporting, and release management.
