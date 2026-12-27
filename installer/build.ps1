param([switch]$TestInstall)
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$out = (New-Item -ItemType Directory -Path out -Force).FullName
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /optimize+ /target:winexe /win32icon:assets\Snibble.ico /out:out\Snibble.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/lib:$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\WPF" /reference:UIAutomationClient.dll /reference:UIAutomationTypes.dll /reference:WindowsBase.dll /reference:System.Core.dll Snibble.cs
if ($LASTEXITCODE) { throw 'Desktop compilation failed' }
$iscc = Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Inno Setup 6\ISCC.exe'
if (!(Test-Path $iscc)) { $iscc = (Get-Command ISCC.exe).Source }
& $iscc installer\Snibble.iss
if ($LASTEXITCODE) { throw 'Installer compilation failed' }
$setup = "$out\Snibble-Setup.exe"
$hash = (Get-FileHash $setup -Algorithm SHA256).Hash.ToLowerInvariant()
"$hash  Snibble-Setup.exe" | Set-Content "$setup.sha256" -Encoding ascii
Write-Output "SHA256 $hash"
if (!$TestInstall) { return }
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:ImageOS -notlike 'win*') { throw 'Installation tests require a disposable GitHub runner' }
function Run-Checked($exe,$options) {
  Write-Output "Testing $exe $options"
  $p = Start-Process -FilePath $exe -ArgumentList $options -PassThru
  if (!$p.WaitForExit(45000)) { throw "Timeout running $exe" }
  if ($p.ExitCode -ne 0) { throw "$exe exited with $($p.ExitCode)" }
}
$dir = "$env:LOCALAPPDATA\Programs\Snibble"
$startup = Join-Path ([Environment]::GetFolderPath('Startup')) 'Snibble.lnk'
$desktop = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'Snibble.lnk'
$menu = Join-Path ([Environment]::GetFolderPath('Programs')) 'Snibble.lnk'
$flags = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART'
function Uninstall-TestApp {
  $uninstaller = Get-ChildItem -LiteralPath $dir -Filter 'unins*.exe' | Sort-Object LastWriteTime -Descending | Select-Object -First 1
  if (!$uninstaller) { throw 'Uninstaller missing' }
  Run-Checked $uninstaller.FullName $flags
  for ($i=0; $i -lt 40 -and (Test-Path "$dir\Snibble.exe"); $i++) { Start-Sleep -Milliseconds 250 }
  if (Test-Path "$dir\Snibble.exe") { throw 'Removal incomplete' }
  Start-Sleep -Seconds 2
}
Run-Checked $setup $flags
if ((Test-Path $startup) -or !(Test-Path $desktop) -or !(Test-Path $menu)) { throw 'Unexpected default shortcuts' }
Run-Checked "$dir\Snibble.exe" '--self-test'
Uninstall-TestApp
Run-Checked $setup "$flags /TASKS=autostart"
if (!(Test-Path $startup)) { throw 'Startup link missing' }
$link = (New-Object -ComObject WScript.Shell).CreateShortcut($startup)
if ($link.Arguments -ne '--tray' -or $link.TargetPath -ne "$dir\Snibble.exe") { throw 'Incorrect startup target' }
Uninstall-TestApp
foreach ($file in @($desktop,$menu,$startup,"$dir\Snibble.exe")) {
 if (Test-Path $file) { throw "Uninstall left $file" }
}
Write-Output 'Installation, tray initialization, PDF export, shortcuts and uninstall passed.'

& $compiler /nologo /optimize+ /target:exe /main:ScrollTest /win32icon:assets\Snibble.ico /out:out\ScrollTest.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/lib:$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\WPF" /reference:UIAutomationClient.dll /reference:UIAutomationTypes.dll /reference:WindowsBase.dll /reference:System.Core.dll Snibble.cs tests\Scroll.cs
if ($LASTEXITCODE) {throw 'Regression compilation failed'}
Copy-Item assets out -Recurse -Force
& .\out\ScrollTest.exe
if ($LASTEXITCODE) {throw 'Scroll regression failed'}
