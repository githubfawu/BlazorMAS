---
name: resume-workflow
Reads docs/_work/plan.md to identify completed slices (marked [x]), then continues from the next pending slice using the Blazor agents."
argument-hint: "Optional: specify a slice_id to jump to. E.g.: slice-3-cancelorder. Leave empty for auto-detect from [x] marks in the plan file."
---

Resume the development workflow from where it was interrupted.

**Steps:**

1. Read `docs/_work/requirements.md` and `docs/_work/plan.md`.

2. Parse the slice list from `docs/_work/plan.md`:
   - `[x] slice-N-name` = completed ✅
   - `[ ] slice-N-name` = pending ⬜

3. Subagents: `implementer-blazor`, `build-fixer`, `unit-tester-blazor`, `security-reviewer`, `reviewer-blazor`, `documenter-blazor`, `validator-blazor`

4. Show a resume summary and **wait for human confirmation** before proceeding:

   ```
   📋 WORKFLOW RESUME
   Plan:   {plan_id}

   ✅ Completed:
      [x] slice-1-xxx
      [x] slice-2-xxx

   ⏳ Continuing from:
      [ ] slice-3-xxx   ← next

   ⬜ Remaining:
      [ ] slice-4-xxx
      [ ] slice-5-xxx

   → Type "ok" to continue from slice-3, or "start: slice-N-xxx" to jump to a specific slice.
   ```

5. On confirmation, continue from the identified slice exactly as defined in [orchestrator-blazor.agent.md](../agents/orchestrator-blazor.agent.md) — Phase 3 per slice, Phase 4 code review per review batch (gate only on 🔴/🟠 issues), then Phase 5 with the security review over all slices. Do not repeat the steps here.

6. After all slices are `[x]`:
   ```
   🎉 ALL SLICES COMPLETE
   → Use /generate-docs to generate the feature documentation.
   → Then run the final step: `validator-blazor` (Phase 6) writes docs/validations/Validation{NNN}.md.
   ```

**Note:** If no `[x]` marks exist in plan.md, all slices will be listed as pending and the workflow resumes from slice 1. This is safe — the implementer will overwrite any existing code.

Starting slice override: ${input:startSlice:Leave empty for auto-detect, or enter a specific slice_id (e.g. slice-3-cancelorder)}
