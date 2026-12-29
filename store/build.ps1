[CmdletBinding()]
param(
 [string]$IdentityName, [string]$Publisher, [string]$PublisherDisplayName,
 [string]$DisplayName='Snibble',
 [ValidatePattern('^[1-9]\d*\.\d+\.\d+\.0$')][string]$Version='1.10.1.0',
 [switch]$Test, [switch]$Screenshots
)
$ErrorActionPreference='Stop'
Set-Location (Join-Path $PSScriptRoot '..')
if (!$IdentityName -and !$Publisher -and !$PublisherDisplayName) {
 $IdentityName='VamshiPottabatini.Snibble'
 $Publisher='CN=746A3EED-05FE-44D2-82AE-6EFC6B61BC51'
 $PublisherDisplayName='Vamshi Pottabatini'
}
if ($Version -ne '1.10.1.0') { throw 'Version must match the pinned portable payload.' }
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
$archive='Preview/Snibble-1.10.1-Portable.zip'
if ((Get-FileHash $archive).Hash -ne 'a7eb4f2334ee5e3a187ae87ab6f828774cd9458b12c79ff64923e57ae86a47b5') {throw 'Unexpected 1.10.1 package hash'}
Expand-Archive -LiteralPath $archive -DestinationPath "$work\portable"
Copy-Item "$work\portable\Snibble-Preview-1.10.1.exe" "$stage\Snibble.exe"
Copy-Item "$work\portable\SnibbleSupport.dll" $stage
if ([Reflection.AssemblyName]::GetAssemblyName("$stage\Snibble.exe").Version.ToString() -ne $Version) { throw 'Incorrect app version' }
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
if ($Screenshots) { Write-Output 'Use real capture screenshots for the 1.10.1 listing.' }
Remove-Item -LiteralPath $work -Recurse -Force
