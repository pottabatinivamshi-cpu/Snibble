[CmdletBinding()]
param(
 [string]$IdentityName, [string]$Publisher, [string]$PublisherDisplayName,
 [string]$DisplayName='Snibble',
 [ValidatePattern('^[1-9]\d*\.\d+\.\d+\.0$')][string]$Version='1.2.0.0',
 [switch]$Test, [switch]$Screenshots
)
$ErrorActionPreference='Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$fields=@(@($IdentityName,$Publisher,$PublisherDisplayName) | Where-Object { $_.Trim() })
$release=$fields.Count -eq 3
if ($fields.Count -and !$release) { throw 'Provide all three Partner Center fields together.' }
if ($release -and ($IdentityName -eq 'Snibble.LocalPreview' -or $Publisher -eq 'CN=Snibble Preview')) { throw 'Preview identities cannot be used for submission.' }
$kind=if($release){'Store'}else{'Preview'}
$root=(New-Item -Type Directory -Force "out\MSIX-$kind").FullName
$work=Join-Path $root ([guid]::NewGuid().ToString('N'))
$stage=(New-Item -Type Directory "$work\stage" -Force).FullName
$kit=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Windows Kits\10\bin'
$packer=(Get-ChildItem "$kit\10.*\x64\makeappx.exe" | Sort-Object { [version]$_.Directory.Parent.Name } -Descending | Select-Object -First 1).FullName
if (!$packer) { throw 'Install the Windows 10 or 11 SDK with MakeAppx.' }
$compiler="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /optimize+ /platform:x64 /target:winexe /win32icon:assets\Snibble.ico "/out:$stage\Snibble.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/lib:$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\WPF" /reference:UIAutomationClient.dll /reference:UIAutomationTypes.dll /reference:WindowsBase.dll /reference:System.Core.dll Snibble.cs
if ($LASTEXITCODE){throw 'Build failed'}
Copy-Item assets $stage -Recurse
New-Item -Type Directory "$stage\Brand","$stage\Notices" | Out-Null
Copy-Item Preview\Gobble-LICENSE.txt "$stage\Notices"
[xml]$manifest=Get-Content -Raw store\AppxManifest.xml
$pkg=$manifest.Package
$pkg.Identity.SetAttribute('Version',$Version)
if ($release) {
 $pkg.Identity.SetAttribute('Name',$IdentityName)
 $pkg.Identity.SetAttribute('Publisher',$Publisher)
 $pkg.Properties.PublisherDisplayName=$PublisherDisplayName
 $pkg.Properties.DisplayName=$DisplayName
 $pkg.Applications.Application.VisualElements.SetAttribute('DisplayName',$DisplayName)
}
$manifest.Save("$stage\AppxManifest.xml")
Add-Type -AssemblyName System.Drawing
$source=[Drawing.Image]::FromFile((Resolve-Path 'assets\mascot.png').Path)
try {
 foreach ($name in @("Square44","StoreLogo","Square71","Square150","Square310","Wide310")) {
  $w=if($name -eq "StoreLogo"){50}else{[int]($name -replace "[^0-9]","")}
  $h=$w
  if($name -eq "Wide310"){$h=150}
  $bmp=[Drawing.Bitmap]::new($w,$h)
  $g=[Drawing.Graphics]::FromImage($bmp)
  try {
   $g.InterpolationMode='HighQualityBicubic'
   $g.DrawImage($source,[Drawing.Rectangle]::new([int](($w-$h)/2),0,$h,$h))
   $bmp.Save("$stage\Brand\$name.png",[Drawing.Imaging.ImageFormat]::Png)
  }finally{$g.Dispose();$bmp.Dispose()}
 }
}finally{$source.Dispose()}
$file="$root\Snibble-$kind-$Version-x64.msix"
& $packer pack /o /d $stage /p $file
if($LASTEXITCODE){throw 'MakeAppx pack failed'}
& $packer unpack /o /p $file /d "$work\unpacked"
if($LASTEXITCODE){throw 'MakeAppx unpack failed'}
Get-ChildItem $stage -File -Recurse | ForEach-Object {
 $other=Join-Path "$work\unpacked" $_.FullName.Substring($stage.Length+1)
 if ((Get-FileHash $_.FullName).Hash -ne (Get-FileHash $other).Hash){throw "Package mismatch $other"}
}
$hash=(Get-FileHash $file).Hash.ToLowerInvariant()
"$hash  $(Split-Path $file -Leaf)" | Set-Content "$file.sha256" -Encoding ascii
Write-Output "MSIX verified $file SHA256 $hash"
if ($Test) {
 $proc=Start-Process "$work\unpacked\Snibble.exe" -ArgumentList '--self-test' -PassThru
 if (!$proc.WaitForExit(45000) -or $proc.ExitCode -ne 0) {throw 'Unpacked application smoke test failed'}
 Write-Output 'Unpacked app tray and PDF test passed'
}
if ($Screenshots) {
 $images=(New-Item -Type Directory "$root\Screenshots" -Force).FullName
 & $compiler /nologo /target:exe /platform:x64 "/out:$work\unpacked\Listing.exe" /main:Listing /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/lib:$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\WPF" /reference:UIAutomationClient.dll /reference:UIAutomationTypes.dll /reference:WindowsBase.dll /reference:System.Core.dll Snibble.cs store\Listing.cs
 if($LASTEXITCODE){throw 'Listing capture compilation failed'}
 & "$work\unpacked\Listing.exe" $images
 if($LASTEXITCODE){throw 'Listing capture failed'}
}
Remove-Item -LiteralPath $work -Recurse -Force
