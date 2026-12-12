param(
    [ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version = '1.0.0',
    [string]$MSBuildPath = 'msbuild'
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$artifactRoot = Join-Path $projectRoot 'artifacts'
$packageName = "Translator-v$Version-Windows-x64"
$packagePath = Join-Path $artifactRoot $packageName
$zipPath = Join-Path $artifactRoot "$packageName.zip"
if ((Test-Path -LiteralPath $packagePath) -or (Test-Path -LiteralPath $zipPath)) {
    throw 'Bu sürümün paketi zaten var. Mevcut paketi korumak için yeni sürüm veya temiz bir klon kullanın.'
}
& $MSBuildPath (Join-Path $projectRoot 'Translator.csproj') /restore /p:Configuration=Release /p:RestoreLockedMode=true /verbosity:minimal
if ($LASTEXITCODE -ne 0) { throw 'Release derlemesi başarısız.' }
New-Item -ItemType Directory -Path $packagePath -Force | Out-Null
Get-ChildItem -LiteralPath (Join-Path $projectRoot 'bin/Release') -File |
    Where-Object { $_.Extension -in @('.exe', '.dll', '.config') } |
    ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination $packagePath }
Copy-Item -LiteralPath (Join-Path $projectRoot 'ThirdParty') -Destination $packagePath -Recurse
$instructions = @"
MTK Translator v$Version
Mehmet Talha Kaya - 250542009
https://github.com/mehmettalhakaya/YMH219-Translator
https://mtkaya.me

Gereksinim: 64 bit Windows ve .NET Framework 4.7.2 veya ustu.
ZIP'in tamamini bir klasore cikarin. Translator.exe dosyasini calistirin.
DLL dosyalarini uygulamanin yaninda tutun. Visual Studio gerekmez.

Kaynak ve hedef dili secin. Metni yazip Cevir / Ctrl+Enter kullanin.
Iptal / Esc, bekleyen istegi iptal eder. Degistir, dilleri ters cevirir.
Sonucu Kopyala, ceviriyi panoya alir. Gecmisi Kaydet, oturumun son 50
basarili cevirisini UTF-8 TXT olarak kaydeder. Gecmis oturum kapatildiginda silinir.

Ceviri icin internet gerekir. Metin MyMemory'ye HTTPS ile gonderilir.
API anahtari veya e-posta gerekmez. Tek istekte 500 UTF-8 bayt siniri vardir.
MyMemory anonim kotasi servis politikasina tabidir. Ceviri kalitesi degisebilir.

Ayrintilar, kaynak kod ve kontroller icin GitHub README dosyasina bakin.
Ucuncu taraf lisanslari bu paketin ThirdParty klasorundedir.
"@
[IO.File]::WriteAllText((Join-Path $packagePath 'NASIL-KULLANILIR.txt'), $instructions, [Text.UTF8Encoding]::new($false))
Compress-Archive -LiteralPath $packagePath -DestinationPath $zipPath -CompressionLevel Optimal
$hash = (Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText((Join-Path $artifactRoot 'SHA256SUMS.txt'), "$hash  $packageName.zip`n", [Text.Encoding]::ASCII)
Write-Output "Paket: $zipPath"
Write-Output "SHA256: $hash"
