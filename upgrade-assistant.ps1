param(
    [string]$RootPath = "."
)

# Ensure we are in the root path
Set-Location $RootPath

# Find all .csproj files recursively
$projects = Get-ChildItem -Path . -Recurse -Filter *.csproj

if (-not $projects) {
    Write-Host "No .csproj files found under $RootPath"
    exit 1
}

foreach ($proj in $projects) {
    Write-Host ""
    Write-Host "==============================="
    Write-Host "Upgrading project: $($proj.FullName)"
    Write-Host "Directory:        $($proj.DirectoryName)"
    Write-Host "==============================="

    # Option 1: run in the project directory (safer if tool expects local context)
    Push-Location $proj.DirectoryName

    # Run the upgrade assistant for this project
    # Add flags like --non-interactive if you want to skip prompts.
    upgrade-assistant upgrade $proj.Name

    Pop-Location
}
