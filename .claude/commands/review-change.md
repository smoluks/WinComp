---
name: review-change
description: Review current WinComp changes for correctness and missing tests
argument-hint: [optional files or concerns]
allowed-tools: Read, Grep, Glob
---

Review the current WinComp changes. Focus: $ARGUMENTS

Check:
- correctness and regressions,
- cancellation and parallelism,
- destructive file operations,
- Windows Forms threading,
- test coverage and temporary-file isolation.

Return findings first, ordered by severity, then missing tests and a ready/needs changes verdict.
