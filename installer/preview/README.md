# Snibble 1.6.3 Windows preview

The installer in Preview is the unsigned test build. Its SHA-256 is `c21ad95a8bd6b3c4cfe9de34c80c198f9c84673a4fe12696ba6adef8eb53fa3e`.

This packaging process uses the compiled Snibble 1.6.2 base in this folder. The complete application source for 1.6.2 is unavailable in this checkout. The root Snibble.cs and Inno Setup workflow are older and do not reproduce this release.

1. Compile ConfigurePayload.cs using Mono.Cecil 0.11.6 and run it with Snibble-Preview-1.6.2.exe and Configured.exe as arguments. This adds the per-user screenshot folder preference.
2. Compile KeyboardTray.cs as SnibbleSupport.dll with System.Windows.Forms and System.Drawing. KeyboardTest.cs exercises the shortcut state machine against this DLL.
3. Compile PatchKeyboardTray.cs with Mono.Cecil and Mono.Cecil.Rocks. Pass Configured.exe, SnibbleSupport.dll and Snibble.exe as arguments. Keep the DLL next to the resulting executable.
4. Compile Snibble-Preview.nsi using NSIS 3.11 with SETUP, PAYLOAD and SUPPORT defined as absolute paths to the output setup file, Snibble.exe and SnibbleSupport.dll.

Test installation and removal on Windows before distributing a rebuild. Check both capture modes and confirm the chosen screenshot directory survives uninstall.
