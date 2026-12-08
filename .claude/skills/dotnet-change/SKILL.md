---
name: dotnet-change
description: Implement and validate focused WinComp C#, Windows Forms, file scanning, hashing, deletion, or xUnit test changes.
argument-hint: Describe the .NET change to implement
---

# WinComp .NET Change Workflow

## Procedure

1. Identify the affected project and existing code paths.
2. Trace behavior from `MainFrm` through `Logic`, helpers, and DTOs when relevant.
3. Check existing tests and add coverage for the behavior change.
4. Make small edits without changing unrelated behavior.
5. Build and test:
   - `dotnet build WinComp.slnx`
   - `dotnet test WinComp.slnx`
6. For deletion changes, inspect verification and add mutation, missing-original, read-only, cancellation, and repeated-call cases.
7. Report changed files and validation evidence.

## Safety Checks

- Never assume a file belongs to the deleting folder; verify full paths and originals.
- Preserve `CancellationToken` propagation.
- Keep UI callbacks batch-oriented and off blocking I/O paths.
- Use unique temporary directories for tests and clean them safely.
