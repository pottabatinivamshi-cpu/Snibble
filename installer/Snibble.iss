[Setup]
AppId=Snibble.Windows.2B4AA09D
AppName=Snibble
AppVersion=1.1.0
AppVerName=Snibble 1.1 Beta
AppPublisher=Vamshi Pottabatini
AppPublisherURL=https://snibble.vercel.app/
DefaultDirName={localappdata}\Programs\Snibble
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
DisableWelcomePage=no
WizardStyle=modern
WizardImageFile=wizard.bmp
WizardSmallImageFile=small.bmp
SetupIconFile=..\assets\Snibble.ico
UninstallDisplayIcon={app}\Snibble.exe
OutputDir=..\out
OutputBaseFilename=Snibble-Setup
Compression=lzma2
SolidCompression=yes
MinVersion=10.0
CloseApplications=yes
RestartApplications=no
VersionInfoVersion=1.1.0.0
VersionInfoDescription=Snibble for Windows Setup

[Messages]
WelcomeLabel1=Meet Snibble
WelcomeLabel2=Capture a scrolling page, review the strips and save a PDF on your PC.%n%nSetup installs Snibble for your Windows account. You can choose shortcuts and decide whether to start Snibble when you sign in.

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Shortcuts"
Name: "autostart"; Description: "Start Snibble in the notification area when I sign in"; GroupDescription: "Startup"; Flags: unchecked

[Files]
Source: "..\out\Snibble.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\assets\*.png"; DestDir: "{app}\assets"; Flags: ignoreversion
Source: "..\assets\Snibble.ico"; DestDir: "{app}\assets"; Flags: ignoreversion
Source: "..\Preview\Gobble-LICENSE.txt"; DestDir: "{app}\Notices"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\Snibble"; Filename: "{app}\Snibble.exe"
Name: "{userdesktop}\Snibble"; Filename: "{app}\Snibble.exe"; Tasks: desktopicon
Name: "{userstartup}\Snibble"; Filename: "{app}\Snibble.exe"; Parameters: "--tray"; Tasks: autostart

[Run]
Filename: "{app}\Snibble.exe"; Description: "Open Snibble"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup(): Boolean;
var Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) and (Release >= 528040);
  if not Result then
    SuppressibleMsgBox('Install Microsoft .NET Framework 4.8 or later before running Snibble Setup.', mbError, MB_OK, IDOK);
end;
