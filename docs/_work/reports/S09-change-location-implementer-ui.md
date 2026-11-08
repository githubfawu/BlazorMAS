✅ LAYER COMPLETE — S09-change-location / ui
Files created: none
Files changed: BlazorMAS/Components/Pages/Weather.razor
Migration needed: no
Build check: ✅ 0 errors after 1 builds
Assumptions:
- Loading indicator: the `else if` was replaced by an independent `@if`, so previous cards stay visible while loading and after an error (EC-03b).
- `_loading` is reset only by the latest load (stale loads leave it untouched).
Issues: n/a
Blockers: none
Next: build-fixer
