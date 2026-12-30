# Scene cleanup benchmark

Run from the repository root in PowerShell with the .NET 10 SDK. The project
compiles the production patch directly. It does not launch Unity or deploy files.

```powershell
$env:DOTNET_TieredCompilation = '0'
$baseline = Join-Path ([IO.Path]::GetTempPath()) "LoadScenePatch-$([guid]::NewGuid()).cs"
git show f1248054d3efa18fce64846a4df0497dc4db349d:Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs | Set-Content -Encoding utf8 $baseline
foreach ($source in $baseline, (Resolve-Path Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs).Path) {
    dotnet build benchmarks/SceneCleanup -c Release -t:Rebuild "-p:PatchSource=$source" -p:NuGetAudit=false
    if ($LASTEXITCODE) { throw "Build failed" }
    foreach ($passes in 100,100,100,1000) {
        dotnet benchmarks/SceneCleanup/bin/Release/net10.0/SceneCleanup.dll $passes
        if ($LASTEXITCODE) { throw "Benchmark failed" }
    }
}
Remove-Item -LiteralPath $baseline
```

Each process checks five names against all nine protected component types and
the no-component case. It then warms up for ten passes over 10,000 renderers
with one material each. The fixture has 85% ordinary objects and 5% each
door, glass and component-protected objects. It reuses objects and arrays.
Destruction sets a flag. Unity native calls, deferred destruction, hierarchy
traversal costs and game loading are outside the measurement.

Compare medians of the three 100-pass runs and the separate 1,000-pass stress
run. CPU and elapsed time cover the measured loop, allocations count managed
bytes on the calling thread, and peak working set covers the entire process.
