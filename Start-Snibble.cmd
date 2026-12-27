@echo off
setlocal
pushd "%~dp0" || exit /b 1
if exist Snibble.exe goto run
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
 echo Microsoft .NET Framework 4.8 is required. Check Windows Features.
 pause
 exit /b 1
)
"%CSC%" /nologo /target:winexe /optimize+ /win32icon:assets\Snibble.ico /out:Snibble.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/lib:%WINDIR%\Microsoft.NET\Framework\v4.0.30319\WPF" /reference:UIAutomationClient.dll /reference:UIAutomationTypes.dll /reference:WindowsBase.dll /reference:System.Core.dll Snibble.cs
if errorlevel 1 (
 echo Build failed. Extract all files to a writable folder first.
 pause
 exit /b 1
)
:run
start "" "%CD%\Snibble.exe"
popd
