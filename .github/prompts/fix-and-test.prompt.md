---
description: "Diagnose a focused defect, implement the smallest fix, and validate it with targeted tests"
agent: "agent"
argument-hint: "Describe the defect or provide the failing test"
---

Fix the described WinComp defect.

1. Locate the relevant implementation and existing tests.
2. Diagnose the root cause rather than only masking symptoms.
3. Make the smallest coherent code and test changes.
4. Preserve cancellation, UI responsiveness, and file-safety guarantees.
5. Run `dotnet test WinComp.slnx` and summarize the result.

Do not change unrelated files or weaken existing deletion verification.
