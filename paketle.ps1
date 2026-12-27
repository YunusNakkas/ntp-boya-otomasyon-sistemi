# Uygulamayi tek dosyalik .exe olarak paketler ve masaustune kisayol koyar.
# Not: Windows PowerShell 5.1 ile sorunsuz okunmasi icin bu dosya ASCII tutulur.
$ErrorActionPreference = 'Stop'

$proje = Join-Path $PSScriptRoot 'src\BoyaOtomasyon.UI\BoyaOtomasyon.UI.csproj'
$cikti = Join-Path $PSScriptRoot 'publish'
$exe = Join-Path $cikti 'BoyaOtomasyon.UI.exe'

dotnet publish $proje -c Release -r win-x64 --self-contained true -o $cikti --nologo `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:DebugType=none
if ($LASTEXITCODE -ne 0) {
    throw 'Paketleme basarisiz oldu.'
}

$masaustu = [Environment]::GetFolderPath('Desktop')
$kabuk = New-Object -ComObject WScript.Shell
$kisayol = $kabuk.CreateShortcut((Join-Path $masaustu 'Boya Otomasyon.lnk'))
$kisayol.TargetPath = $exe
$kisayol.WorkingDirectory = $cikti
$kisayol.Save()

Write-Host "Hazir: $exe"
