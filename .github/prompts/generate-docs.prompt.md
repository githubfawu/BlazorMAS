---
name: generate-docs
description: "Generate feature documentation after all slices are implemented and reviewed. Invokes documenter-blazor in finalize mode."
---

Generate the feature documentation for this project.

**Steps:**

1. Read `docs/_work/plan.md` and resolve the `plan_id`.

2. Read `docs/_work/requirements.md` for the DDD/domain glossary and use case IDs.

3. Verify all slices are marked `[x]` in `docs/_work/plan.md`. If any `[ ]` slices remain, warn the user:
   ```
   ⚠️  WARNING: The following slices are not yet marked complete in docs/_work/plan.md:
   - [ ] slice-N-name

   Documentation may be incomplete. Continue anyway? (yes / no)
   ```

4. Invoke `documenter-blazor` with
   [feature-documentation](../skills/feature-documentation/SKILL.md) skill, this writes/refreshes
   `docs/features/{PBI-or-plan_id}-{feature-slug}/README.md` + `architecture.md`, and archives
   `docs/_work/requirements.md`/`plan.md` into that folder.
