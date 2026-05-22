$packageCache = Join-Path $env:USERPROFILE ".nuget\packages"

if (-not (Test-Path $packageCache) -and (Test-Path "C:\Users\Admin\.nuget\packages")) {
    $packageCache = "C:\Users\Admin\.nuget\packages"
}

$env:NUGET_PACKAGES = $packageCache
Write-Host "Using NUGET_PACKAGES=$env:NUGET_PACKAGES"

dotnet run -p:RestoreIgnoreFailedSources=true -p:NuGetAudit=false
