# Pokrenuti na Windowsu iz raspakovanog projekta. Ne koristi Git.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Invoke-DotNet([string[]]$Arguments) {
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Neuspesna dotnet komanda: $($Arguments -join ' ')" }
}
Invoke-DotNet @('--version')
Invoke-DotNet @('build', 'SajamKnjigaBeta.slnx', '-c', 'Debug')
Invoke-DotNet @('run', '--project', 'SajamKnjiga.SmokeTests', '--no-build')
Invoke-DotNet @('run', '--project', 'SajamKnjiga.SpecTests', '--no-build')
Write-Host 'Build i oba testna programa su prosli. Sledi rucna WPF provera.' -ForegroundColor Green
# Za pokretanje WPF-a: dotnet run --project SajamKnjiga.Wpf --no-build
