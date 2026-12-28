Unicode true
!include "MUI2.nsh"
!include "nsDialogs.nsh"
!include "LogicLib.nsh"
!include "WinVer.nsh"
!include "x64.nsh"
Name "Snibble 1.6.3 Preview"
OutFile "${SETUP}"
InstallDir "$LOCALAPPDATA\Programs\Snibble Preview"
InstallDirRegKey HKCU "Software\Snibble\PrivateSetup" "InstallDir"
RequestExecutionLevel user
ShowInstDetails show
ShowUninstDetails show
SetCompressor /SOLID lzma
!define MUI_ICON "../../assets/Snibble.ico"
!define MUI_UNICON "../../assets/Snibble.ico"
!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN "$INSTDIR\Snibble.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Launch Snibble"
!define MUI_FINISHPAGE_RUN_NOTCHECKED
VIProductVersion "1.6.3.0"
VIAddVersionKey "ProductName" "Snibble Preview"
VIAddVersionKey "FileDescription" "Snibble Preview Setup"
VIAddVersionKey "FileVersion" "1.6.3"
VIAddVersionKey "ProductVersion" "1.6.3"
Var CaptureFolder
Var StorageInput
Var DesktopCheck
Var DesktopWanted
Var Dialog
!insertmacro MUI_PAGE_WELCOME
!define MUI_DIRECTORYPAGE_TEXT_TOP "Choose the folder where Snibble.exe and its uninstaller will be installed. You can use a different drive."
!insertmacro MUI_PAGE_DIRECTORY
Page custom StoragePage StorageLeave
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"

Function .onInit
 SetShellVarContext current
 ${IfNot} ${AtLeastWin10}
  MessageBox MB_ICONSTOP "This preview requires Windows 10 or 11."
  Abort
 ${EndIf}
 ${If} ${RunningX64}
  SetRegView 64
 ${EndIf}
 ReadRegDWORD $0 HKLM "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" "Release"
 ${If} $0 < 528040
  SetRegView 32
  ReadRegDWORD $0 HKLM "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" "Release"
 ${EndIf}
 SetRegView 32
 ${If} $0 < 528040
  MessageBox MB_ICONSTOP "Install .NET Framework 4.8 or later before running Snibble."
  Abort
 ${EndIf}
 ReadRegStr $CaptureFolder HKCU "Software\Snibble\PrivateSetup" "CaptureFolder"
 ${If} $CaptureFolder == ""
  StrCpy $CaptureFolder "$PICTURES\Snibble"
 ${EndIf}
 StrCpy $DesktopWanted ${BST_CHECKED}
FunctionEnd

Function StoragePage
 !insertmacro MUI_HEADER_TEXT "Choose screenshot storage" "Pick a separate folder for captured screenshots and the default PDF export location."
 nsDialogs::Create 1018
 Pop $Dialog
 ${If} $Dialog == error
  Abort
 ${EndIf}
 ${NSD_CreateLabel} 0 8u 100% 28u "Your capture folder can be on any writable drive (for example, D:\Snibble Captures). Existing screenshots will stay where they are."
 Pop $0
 ${NSD_CreateDirRequest} 0 44u 76% 15u "$CaptureFolder"
 Pop $StorageInput
 ${NSD_CreateBrowseButton} 78% 44u 22% 15u "Browse..."
 Pop $0
 ${NSD_OnClick} $0 BrowseStorage
 ${NSD_CreateCheckbox} 0 77u 100% 16u "Create a desktop shortcut"
 Pop $DesktopCheck
 ${NSD_SetState} $DesktopCheck $DesktopWanted
 ${NSD_CreateLabel} 0 105u 100% 40u "Uninstall removes the preview app and shortcuts only. Captures and PDFs are kept. Close all running Snibble windows before installing."
 Pop $0
 nsDialogs::Show
FunctionEnd

Function BrowseStorage
 ${NSD_GetText} $StorageInput $0
 nsDialogs::SelectFolderDialog "Choose screenshot storage" "$0"
 Pop $1
 ${If} $1 != "error"
  ${NSD_SetText} $StorageInput $1
 ${EndIf}
FunctionEnd

Function StorageLeave
 ${NSD_GetText} $StorageInput $CaptureFolder
 ${NSD_GetState} $DesktopCheck $DesktopWanted
 ${If} $CaptureFolder == ""
  MessageBox MB_ICONEXCLAMATION "Choose a screenshot folder."
  Abort
 ${EndIf}
 GetFullPathName $CaptureFolder "$CaptureFolder"
 ClearErrors
 CreateDirectory "$CaptureFolder"
 ${If} ${Errors}
  MessageBox MB_ICONEXCLAMATION "Unable to create or access this capture folder. Choose a writable folder."
  Abort
 ${EndIf}
 ClearErrors
 GetTempFileName $0 "$CaptureFolder"
 ${If} ${Errors}
  MessageBox MB_ICONEXCLAMATION "Cannot write to this capture folder."
  Abort
 ${EndIf}
 Delete "$0"
 ReadRegStr $0 HKCU "Software\Snibble\PrivateSetup" "InstallDir"
 ${If} ${FileExists} "$INSTDIR\Snibble.exe"
 ${AndIf} $0 != $INSTDIR
  MessageBox MB_ICONEXCLAMATION "This folder already contains Snibble. Choose a different installation folder to keep your existing copy."
  Abort
 ${EndIf}
FunctionEnd

Section "Snibble"
 SetShellVarContext current
 SetRegView 32
 ; Avoid conflicting uninstall records if the preview is being relocated.
 ReadRegStr $0 HKCU "Software\Snibble\PrivateSetup" "InstallDir"
 ${If} $0 != ""
 ${AndIf} $0 != $INSTDIR
 ${AndIf} ${FileExists} "$0\Uninstall.exe"
  MessageBox MB_ICONSTOP "An earlier private setup is installed at $0. Uninstall that preview first, then run setup again."
  Abort
 ${EndIf}
 SetOutPath "$INSTDIR"
 SetOverwrite on
 ClearErrors
 File /oname=Snibble.exe "${PAYLOAD}"
 File /oname=SnibbleSupport.dll "${SUPPORT}"
 ${If} ${Errors}
  MessageBox MB_ICONSTOP "Unable to install. Exit Snibble and choose a writable installation folder."
  Abort
 ${EndIf}
 WriteUninstaller "$INSTDIR\Uninstall.exe"
 WriteRegStr HKCU "Software\Snibble\PrivateSetup" "InstallDir" "$INSTDIR"
 WriteRegStr HKCU "Software\Snibble\PrivateSetup" "CaptureFolder" "$CaptureFolder"
 CreateDirectory "$SMPROGRAMS\Snibble Preview"
 CreateShortCut "$SMPROGRAMS\Snibble Preview\Snibble.lnk" "$INSTDIR\Snibble.exe"
 CreateShortCut "$SMPROGRAMS\Snibble Preview\Uninstall.lnk" "$INSTDIR\Uninstall.exe"
 ${If} $DesktopWanted == ${BST_CHECKED}
  CreateShortCut "$DESKTOP\Snibble Preview.lnk" "$INSTDIR\Snibble.exe"
 ${Else}
  Delete "$DESKTOP\Snibble Preview.lnk"
 ${EndIf}
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Snibble.PrivateSetup" "DisplayName" "Snibble 1.6.3 Preview"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Snibble.PrivateSetup" "DisplayVersion" "1.6.3"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Snibble.PrivateSetup" "InstallLocation" "$INSTDIR"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Snibble.PrivateSetup" "DisplayIcon" "$INSTDIR\Snibble.exe"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Snibble.PrivateSetup" "UninstallString" '$\"$INSTDIR\Uninstall.exe$\"'
 WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Snibble.PrivateSetup" "NoModify" 1
 WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Snibble.PrivateSetup" "NoRepair" 1
SectionEnd

Section "Uninstall"
 SetShellVarContext current
 SetRegView 32
 ClearErrors
 Delete "$INSTDIR\Snibble.exe"
 ${If} ${Errors}
  MessageBox MB_ICONSTOP "Close Snibble from the notification area and run uninstall again."
  Abort
 ${EndIf}
 Delete "$INSTDIR\SnibbleSupport.dll"
 Delete "$DESKTOP\Snibble Preview.lnk"
 Delete "$SMPROGRAMS\Snibble Preview\Snibble.lnk"
 Delete "$SMPROGRAMS\Snibble Preview\Uninstall.lnk"
 RMDir "$SMPROGRAMS\Snibble Preview"
 DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\Snibble.PrivateSetup"
 DeleteRegKey HKCU "Software\Snibble\PrivateSetup"
 Delete "$INSTDIR\Uninstall.exe"
 RMDir "$INSTDIR"
SectionEnd
