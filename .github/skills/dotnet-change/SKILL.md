---
name: dotnet-change
description: 'Implement and validate focused WinComp .NET 10 changes. Use for C#, Windows Forms, file scanning, hashing, deletion safety, or xUnit test work.'
argument-hint: 'Describe the .NET change to implement'
---

# WinComp .NET Change Workflow

## Procedure

1. Identify the affected project and existing code paths.
2. Trace the behavior from UI through `Logic`, helpers, and DTOs when relevant.
3. Check existing tests and add coverage before or alongside the implementation.
4. Make small edits without changing unrelated behavior.
5. Build and test with:
   - `dotnet build WinComp.slnx`
   - `dotnet test WinComp.slnx`
6. For file deletion changes, inspect verification logic and add mutation/missing-original cases.
7. Report changed files and validation evidence.

## Safety Checks

- Never assume a file belongs to the deleting folder; verify full paths and originals.
- Preserve cancellation token propagation.
- Keep UI callbacks batch-oriented and off the blocking I/O path.
- Use temporary directories for test data and clean them in `Dispose` or fixtures.
