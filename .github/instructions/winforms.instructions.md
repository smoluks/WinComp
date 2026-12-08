---
description: "Use when modifying Windows Forms controls, MainFrm UI, designer files, status updates, dialogs, or UI threading."
applyTo: "WinComp/**/*.{cs,resx,Designer.cs}"
---

# Windows Forms Guidelines

- Keep controls and event handlers in `MainFrm.cs`; keep designer-generated changes in the corresponding `.Designer.cs` file.
- Do not perform recursive or blocking file I/O directly on the UI thread.
- Marshal scan callbacks safely. Existing code uses `ConcurrentQueue` plus timer batching; preserve this pattern unless there is a strong reason to replace it.
- Disable conflicting actions during a scan and support cancellation cleanly.
- Preserve status labels, progress reporting, and batch flushing behavior.
- Use clear, user-facing error messages and include only a bounded number of skipped paths.
- Do not change control names or designer wiring without updating all event handlers and references.
- Use `Application.StartupPath` or path APIs as appropriate; do not hardcode machine-specific paths.
