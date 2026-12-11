# Створює архів вихідного коду й README за явним списком файлів.
# Бази даних, bin/obj, SDK, кеші та локальні додаткові документи не пакуються.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$packageRoot = $PSScriptRoot
$packageFiles = [System.Collections.Generic.List[string]]::new()
foreach ($name in @('README.md', 'CourseDemo.slnx', 'Directory.Build.props', '.gitignore', 'run.ps1', 'demo.ps1', 'check.ps1', 'build-student-package.ps1')) {
    $packageFiles.Add((Join-Path $packageRoot $name))
}
foreach ($folder in @('src', 'tests')) {
    Get-ChildItem -LiteralPath (Join-Path $packageRoot $folder) -Recurse -File |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' -and $_.Extension -in @('.cs', '.csproj', '.json') } |
        ForEach-Object { $packageFiles.Add($_.FullName) }
}
$archivePath = Join-Path $packageRoot 'CourseDemo-students.zip'
$archiveStream = [System.IO.File]::Open($archivePath, [System.IO.FileMode]::Create)
$archive = [System.IO.Compression.ZipArchive]::new($archiveStream, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in $packageFiles) {
        $relative = [System.IO.Path]::GetRelativePath($packageRoot, $file).Replace('\', '/')
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $file, $relative) | Out-Null
    }
}
finally { $archive.Dispose(); $archiveStream.Dispose() }
Write-Host "Created: $archivePath ($($packageFiles.Count) files)"
