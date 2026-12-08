---
description: "Review the current changes for correctness, regressions, and missing tests"
agent: "dotnet-reviewer"
argument-hint: "Optional: specific files or concerns to review"
---

Review the current uncommitted changes in the WinComp workspace.

Focus on:
- correctness and regressions,
- cancellation and parallelism,
- destructive file operations,
- Windows Forms threading,
- test coverage and test isolation.

Return findings first, ordered by severity, then missing tests and a final ready/needs changes verdict.
