$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$results = Join-Path $PSScriptRoot 'TestResults'
$report  = Join-Path $results 'CoverageReport'

if (Test-Path $results) { Remove-Item -Recurse -Force $results }

dotnet tool restore
dotnet test --results-directory $results
if ($LASTEXITCODE -ne 0) { throw "Tests failed." }

dotnet reportgenerator `
    -reports:"$results/**/coverage.cobertura.xml" `
    -targetdir:"$report" `
    -reporttypes:"Html;TextSummary"

Get-Content (Join-Path $report 'Summary.txt') | Select-Object -First 20

Start-Process (Join-Path $report 'index.html')