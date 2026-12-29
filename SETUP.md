# Windows setup

[Back to Snibble](README.md)

## Install Snibble 1.10.1 from Microsoft Store (recommended)

1. Open the [Snibble listing](https://apps.microsoft.com/detail/9P1SFC8RKB2K) on a Windows 10 or 11 PC.
2. Choose **Get** or **Install** in Microsoft Store.
3. Launch Snibble from Start. Microsoft Store manages package installation and updates. Exit any running standalone copy first to avoid single-instance conflicts.

To uninstall, use Windows Settings → Apps → Installed apps → Snibble.

## Optional Windows installer 1.10.1 (x64)

[Download Snibble-Setup.exe](https://snibble.vercel.app/Snibble-Setup.exe) · [SHA-256](https://snibble.vercel.app/Snibble-Setup.exe.sha256)

1. Exit any running Snibble copy from its system tray menu. Back up %LOCALAPPDATA%\SnibblePreview if you have existing preview history.
2. Run the unsigned installer on 64-bit Windows 10 or 11 with .NET Framework 4.8. Choose **Browse** to select a folder, including one on D:. Use a fresh folder if the old copy is still installed.
3. Select **Install**, then launch Snibble. The installer includes its support DLL.
4. During scrolling, press **F8** to pause or resume and **Esc** to stop. Review saved strips if scrolling stalls.
5. Use **Stacks / PNG** to select pages, merge stacks and export. Pick a parent folder on first export. The yellow folder button opens saved PDFs and full-page PNGs. Split exports larger than 64 megapixels or 65,500 pixels tall.

To check the downloaded file against the linked checksum, run this in PowerShell.

```powershell
Get-FileHash "$HOME/Downloads/Snibble-Setup.exe" -Algorithm SHA256
```

## Optional linked pages

Check **Include linked pages** before opening Scrollzilla. Confirm a public HTTPS address and choose **Find links**. Use the search box or check up to 25 additional same-site links in 1.10.1. Click **Capture selected** and then **Save PDF**. This mode requires Edge WebView2, loads pages online in a separate session and resets after each run.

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

The default run allows 200 frames with an 850 ms delay. Snip Stash opens your screenshot folder. Clearing the stack does not delete PNGs.

## Troubleshooting

<details><summary>Nothing launches</summary>

Exit any running copy from the tray. Check that you chose a writable installation folder and that SnibbleSupport.dll is next to Snibble.exe. Keep the original error message for diagnosis.
</details>

<details><summary>The page repeats or stops early</summary>

Keep the intended window in front. Select only the moving area. Increase the delay in Knob Lab for slow pages. If a fixed bar or animation still interferes, capture smaller regions manually and combine them with Stack Attack.
</details>

<details><summary>I only see the sample weekend guide</summary>

The Preview folder contains a browser demonstration. Use the Windows installer above for desktop capture.
</details>

## Website

Open Preview/index.html locally for the interactive mockup. The [live website](https://snibble.vercel.app/) deploys from the `Preview` directory on Vercel using the Other preset, with no build step. The Windows source stays outside the website root.

## Installer versions

See the [1.6.3 packaging notes](installer/preview/README.md). The original Windows workflow builds an earlier version.
