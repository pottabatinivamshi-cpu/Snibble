# Windows setup

[Back to Snibble](README.md)

## Install

Use Windows 10 or 11 with Microsoft .NET Framework 4.8 and its C# compiler. Extract the complete repository into a writable folder. Keep the launcher, Snibble.cs and assets together.

If you have Git and access to the private repository, run these commands in PowerShell.

```powershell
git clone https://github.com/pottabatinivamshi-cpu/Snibble.git
cd Snibble
.\Start-Snibble.cmd
```

The launcher builds Snibble.exe on first use. Later launches reuse that file. After updating the source, close Snibble and rename the old executable before running the launcher again.

## Check your first capture

1. Open an ordinary, non-sensitive page behind Snibble. Hide notifications and keep the page on one monitor.
2. Choose **Snip Snap**, drag a rectangle and check the PNG in **Snip Stash**. Clear the stack before the next test.
3. Choose **Scrollzilla**. Drag a box at least 150 × 300 pixels inside the page, excluding fixed headers and scrollbars.
4. Leave the mouse inside the box. To stop early, hold **Esc** or move outside the box. Snibble leaves the page at its new scroll position.
5. Inspect the strips. Use **Up**, **Down** and **Remove** before choosing **Save PDF**. Open the exported file and check the first and last lines.

The default run allows 15 frames with an 850 ms delay. Captures stay under Pictures → Snibble. Clearing the stack does not delete PNGs. Settings and stack order reset on exit.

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

Open Preview/index.html locally for the interactive mockup. For Vercel use the repository root with the Other preset and the Preview output directory defined in [vercel.json](vercel.json). No build step, account keys or database are required by the site. Deploy only the contents of Preview.
