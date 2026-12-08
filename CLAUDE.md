# WinComp — Claude Code Project Instructions

## Project

- C# and .NET 10 Windows Forms application.
- Production project: `WinComp/`, targeting `net10.0-windows`.
- Tests: `TestProject/` with xUnit, targeting `net10.0-windows`.
- The application finds duplicate and empty files and safely deletes only confirmed targets.

## Working Rules

- Preserve existing public behavior unless explicitly requested otherwise.
- Prefer small, focused changes matching surrounding style.
- Never delete, move, or overwrite user data without an explicit and verifiable guard.
- Keep scans cancellable and thread-safe.
- Do not perform blocking file or hashing work on the Windows Forms UI thread.
- Add or update xUnit tests for behavior changes and bug fixes.
- Do not commit `bin/`, `obj/`, `.vs/`, or test result folders.

## File-Safety Rules

- Verify the clearing-folder path and reference folders do not overlap.
- Re-check candidate content and original availability before deletion.
- Preserve handling for changed files, missing originals, read-only files, empty files, repeated calls, and cancellation.

## Commands

- Build: `dotnet build WinComp.slnx`
- Test: `dotnet test WinComp.slnx`
- Run: `dotnet run --project WinComp/WinComp.csproj`

## Validation

- Build and run relevant tests before finishing.
- For UI changes, keep the designer and code-behind synchronized.
- For deletion changes, test cancellation, changed files, missing originals, read-only files, and repeated calls.
