# Windows setup

[Back to Snibble](README.md)

## Portable 1.10.1 preview

[Download the unsigned Windows x64 ZIP](https://snibble.vercel.app/Snibble-1.10.1-Portable.zip) · [SHA-256](https://snibble.vercel.app/Snibble-1.10.1-Portable.zip.sha256)

1. Exit running copies using the tray menu. Back up %LOCALAPPDATA%\SnibblePreview if you have an existing preview history.
2. Extract the ZIP to a writable folder. Run Snibble-Preview-1.10.1.exe with SnibbleSupport.dll beside it.
3. For desktop apps, leave linked capture off. Press F8 to pause and resume, or Esc to stop. If scrolling stalls, inspect the last strip and try a manual selection.
4. Use Stacks / PNG to check pages, merge stacks and export. Choose your export root once. The yellow folder button opens saved exports.
5. Split exports larger than 64 megapixels or 65,500 pixels tall. Avoid protected surfaces. Review filenames and captures for sensitive details before sharing.

The installer instructions below apply to the older standalone build.

## Install from Microsoft Store (recommended)

1. Open the [Snibble listing](https://apps.microsoft.com/detail/9P1SFC8RKB2K) on a Windows 10 or 11 PC.
2. Choose **Get** or **Install** in Microsoft Store.
3. Launch Snibble from Start. Microsoft Store manages package installation and updates. Exit any running EXE beta first to avoid single-instance conflicts.

To uninstall, use Windows Settings → Apps → Installed apps → Snibble.

## Optional standalone EXE beta

Download [Snibble-Setup.exe](https://snibble.vercel.app/Snibble-Setup.exe). The installer targets Windows 10 and 11 with .NET Framework 4.8. The beta has no code-signing certificate. Check the [SHA-256 file](https://snibble.vercel.app/Snibble-Setup.exe.sha256) against the installer before running it.

```powershell
Get-FileHash "$HOME/Downloads/Snibble-Setup.exe" -Algorithm SHA256
```

- Exit any running copy from the tray. Choose the app folder and a separate screenshot folder, then select the optional desktop shortcut. Existing captures stay in their original location.
- Open Snibble Preview from Start. Closing the window hides it in the tray. Double-tap Alt to reopen. Right-click the tray icon for **Stop capture** or **Exit Snibble**.
- The app uses a global keyboard listener for shortcuts while running. Any physical key during auto-scrolling can stop the capture.
- Remove Snibble through Windows Settings → Apps. Screenshots and exported PDFs remain in your folders.

## Optional linked pages

Check **Include linked pages** before opening Scrollzilla. Confirm a public HTTPS address and choose **Find links**. Use the search box or check up to five same-site links. Click **Capture selected** and then **Save PDF**. This mode requires Edge WebView2, loads pages online in a separate session and resets after each run.

## Build the earlier version from source

Use Windows 10 or 11 with Microsoft .NET Framework 4.8 and its C# compiler. Extract the complete repository into a writable folder. Keep the launcher, Snibble.cs and assets together.

If you have Git, run these commands in PowerShell.

```powershell
git clone https://github.com/pottabatinivamshi-cpu/Snibble.git
cd Snibble
.\Start-Snibble.cmd
```

The launcher builds Snibble.exe on first use. Later launches reuse that file. After updating the source, close Snibble and rename the old executable before running the launcher again.

## Check your first capture

1. Open an ordinary, non-sensitive page behind Snibble. Hide notifications and keep the page on one monitor.
2. Choose **Snip Snap**, drag a rectangle and check the PNG in **Snip Stash**. Clear the stack before the next test.
3. Choose **Scrollzilla** for automatic capture from the top. For a custom area, choose **Select scroll area manually** and drag a box at least 150 × 300 pixels.
4. Leave the mouse inside the box. To stop early, press **Esc** or move outside the box. Snibble leaves the page at its new scroll position.
5. Inspect the strips. Use **Up**, **Down** and **Remove** before choosing **Save PDF**. Open the exported file and check the first and last lines.

The default run allows 200 frames with an 850 ms delay. Snip Stash opens the folder chosen during setup. Clearing the stack does not delete PNGs. Settings and stack order reset on exit.

## Troubleshooting

<details><summary>Nothing launches</summary>

Run the launcher from a command prompt in the extracted folder. Check for a missing .NET Framework compiler, a read-only folder or an application restriction. Keep the original error message for diagnosis.
</details>

<details><summary>The page repeats or stops early</summary>

Keep the intended window in front. Select only the moving area. Increase the delay in Knob Lab for slow pages. If a fixed bar or animation still interferes, capture smaller regions manually and combine them with Stack Attack.
</details>

<details><summary>I only see the sample weekend guide</summary>

The Preview folder contains a browser demonstration. Return to the repository root and run Start-Snibble.cmd for desktop capture.
</details>

## Website

Open Preview/index.html locally for the interactive mockup. The [live website](https://snibble.vercel.app/) deploys from the `Preview` directory on Vercel using the Other preset, with no build step. The Windows source stays outside the website root.

## Installer versions

See the [1.6.3 packaging notes](installer/preview/README.md). The original Windows workflow builds an earlier version.
