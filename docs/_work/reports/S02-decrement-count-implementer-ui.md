✅ LAYER COMPLETE — S02-decrement-count / ui
Files: BlazorMAS/Components/Pages/Counter.razor (change: "Decrement" button `btn btn-secondary` directly after "Click me" per decision 2, `disabled="@(currentCount == 0)"` per EC-02a/EC-02b, `DecrementCount()` with code guard at 0 per decision 3 — same pattern as `IncrementCount`)
Build: ✅ 0 errors after 1 build (`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q`)
Blockers: none
Next: build-fixer
