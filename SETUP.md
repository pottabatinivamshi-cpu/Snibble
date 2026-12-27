# Windows setup

[Back to Snibble](README.md)

## Install

Download [Snibble-Setup.exe](https://snibble.vercel.app/Snibble-Setup.exe). The installer targets Windows 10 and 11 with .NET Framework 4.8. The beta has no code-signing certificate. Check the [SHA-256 file](https://snibble.vercel.app/Snibble-Setup.exe.sha256) against the installer before running it.

```powershell
Get-FileHash "$HOME/Downloads/Snibble-Setup.exe" -Algorithm SHA256
```

- Setup installs to your Windows user profile and creates a Start menu shortcut.
- The desktop shortcut is selected by default. Launch at sign-in is optional and starts in the tray.
- Minimize to hide the window. Double-click the tray mascot to restore it or right-click for capture tools and Exit. Closing the main window exits.
- Remove Snibble through Windows Settings → Apps. Screenshots and exported PDFs remain in your folders.

## Build from source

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
3. Choose **Scrollzilla**. Click the highlighted page or press **Enter** to accept it. If your browser does not expose a document area or you prefer a smaller selection, drag a box at least 150 × 300 pixels.
4. Leave the mouse inside the box. To stop early, hold **Esc** or move outside the box. Snibble leaves the page at its new scroll position.
5. Inspect the strips. Use **Up**, **Down** and **Remove** before choosing **Save PDF**. Open the exported file and check the first and last lines.

The default run allows 200 frames with an 850 ms delay. Captures stay under Pictures → Snibble. Clearing the stack does not delete PNGs. Settings and stack order reset on exit.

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

## Build the installer

The [Windows workflow](https://github.com/pottabatinivamshi-cpu/Snibble/actions/workflows/windows.yml) runs on desktop changes or manual dispatch. It compiles with .NET Framework and Inno Setup 6, tests the installer on a disposable runner and uploads the EXE and SHA-256 file. Publication is a separate step. Verify both files before replacing the pair under Preview.
