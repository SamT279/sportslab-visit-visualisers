$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$parent = Split-Path -Parent $root
$bioHtmlPath = Join-Path $parent 'biomechanics-lab-companion.html'
$dashTemplatePath = Join-Path $root 'dashboard.html'
$builtDashPath = Join-Path $root 'dashboard.embedded.html'
$csPath = Join-Path $root 'SportsLabKistlerCMJ.cs'
$outExe = Join-Path $root 'SportsLab_Kistler_Live_CMJ.exe'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'

if (-not (Test-Path $csc)) { throw "64-bit .NET Framework csc.exe not found at $csc" }

Write-Host '1. Extracting permanent CCCU & SportsLab @ CCCU base64 logos...'
$bioText = Get-Content -Path $bioHtmlPath -Raw -Encoding UTF8
$mCccu = [regex]::Match($bioText, '/\*__CCCU_LOGO_START__\*/"([^"]+)"/\*__CCCU_LOGO_END__\*/')
$mSl   = [regex]::Match($bioText, '/\*__SPORTSLAB_LOGO_START__\*/"([^"]+)"/\*__SPORTSLAB_LOGO_END__\*/')
if (-not $mCccu.Success -or -not $mSl.Success) { throw 'Could not locate embedded logos in biomechanics-lab-companion.html' }

$dashText = Get-Content -Path $dashTemplatePath -Raw -Encoding UTF8
$dashBuilt = $dashText.Replace('{{CCCU_LOGO}}', $mCccu.Groups[1].Value).Replace('{{SPORTSLAB_LOGO}}', $mSl.Groups[1].Value)
[System.IO.File]::WriteAllText($builtDashPath, $dashBuilt, [System.Text.UTF8Encoding]::new($false))

Write-Host '2. Compiling standalone 64-bit SportsLab_Kistler_Live_CMJ.exe...'
& $csc /nologo /target:exe /platform:x64 /optimize+ `
  /r:System.dll /r:System.Core.dll /r:System.Xml.dll /r:Microsoft.CSharp.dll /r:System.Web.Extensions.dll `
  "/resource:$builtDashPath,dashboard.html" `
  "/out:$outExe" `
  $csPath

if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
Remove-Item -Path $builtDashPath -ErrorAction SilentlyContinue

$info = Get-Item $outExe
Write-Host ("SUCCESS! Built portable 64-bit executable: $($info.FullName) ($([math]::Round($info.Length / 1024, 1)) KB)") -ForegroundColor Green
