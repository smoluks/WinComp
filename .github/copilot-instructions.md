# WinComp Project Guidelines

## Stack

- C# and .NET 10 Windows Forms application.
- Solution targets `net10.0-windows` for both production and test projects.
- The application scans folders, compares file content, and safely deletes confirmed duplicates or empty files.
- Main projects: `WinComp/` for the application and `TestProject/` for xUnit tests.

## Working Rules

- Preserve existing public behavior unless the task explicitly requests a change.
- Prefer small, focused changes and follow surrounding code style.
- Never delete, move, or overwrite user data in implementation or tests without an explicit, verifiable guard.
- Keep file operations cancellable and thread-safe.
- Preserve Windows Forms UI responsiveness: offload I/O and CPU work from the UI thread.
- Add or update xUnit tests for behavior changes and bug fixes.
- Do not commit build products from `bin/`, `obj/`, `.vs/`, or test result folders.

## Build and Test

- Build the solution: `dotnet build WinComp.slnx`
- Run tests: `dotnet test WinComp.slnx`
- Run the application in Visual Studio or with: `dotnet run --project WinComp/WinComp.csproj`

## Validation

- Before reporting completion, build and run relevant tests.
- For UI-only changes, verify the designer and code-behind remain synchronized.
- For deletion logic, test canceled operations, changed files, missing originals, read-only files, and repeated calls.
