# TagVersion.ps1

$versionLine = Get-Content "VersionInfo.cs" | Where-Object { $_ -match "AssemblyInformationalVersion" }

if ($versionLine -match '"([\d\.]+)"') {
    $version = $matches[1]
    $tag = "v$version"

    Write-Host "Tagging repository with $tag..."

    git tag $tag
    git push origin $tag

    Write-Host "✔️ Successfully tagged and pushed $tag to GitHub."
} else {
    Write-Host "❌ Could not extract version from VersionInfo.cs"
    exit 1
}
