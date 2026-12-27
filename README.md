# Snibble

![Snibble for Windows — One long scroll, one tidy PDF](docs/assets/hero.png)

<p align="center">
  <a href="https://snibble.vercel.app/"><img alt="Try Live demo" src="https://img.shields.io/badge/Try-Live%20demo-FFE35C.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <a href="https://snibble.vercel.app/Snibble-Setup.exe"><img alt="Download Windows EXE" src="https://img.shields.io/badge/Beta-Windows%20EXE-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <a href="SETUP.md"><img alt="Read Setup guide" src="https://img.shields.io/badge/Read-Setup%20guide-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <br>
  <a href="#walkthrough"><img alt="See Walkthrough" src="https://img.shields.io/badge/See-Walkthrough-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <a href="#architecture"><img alt="Explore Architecture" src="https://img.shields.io/badge/Explore-Architecture-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <a href="SETUP.md#troubleshooting"><img alt="Help Troubleshooting" src="https://img.shields.io/badge/Help-Troubleshooting-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
</p>

**Capture a scrolling page, review the strips and save a PDF on Windows.** Snibble works with visible pixels, so you can use it across apps without installing a browser extension or downloading an AI model.

**Microsoft Store** · In preparation. The [MSIX preview](store/README.md) is for packaging review. The unsigned EXE remains available for beta testing. [Privacy policy](https://snibble.vercel.app/privacy.html)

## Quick start

1. Download [Snibble-Setup.exe](https://snibble.vercel.app/Snibble-Setup.exe) for Windows 10 or 11 with .NET Framework 4.8. This beta is unsigned. [SHA-256 checksum](https://snibble.vercel.app/Snibble-Setup.exe.sha256)
2. Run the installer. Choose a desktop shortcut and optionally start Snibble in the tray at sign-in.
3. Put a page behind Snibble, open **Scrollzilla** and press **Enter** to accept the highlighted page. You can also drag a custom area. Hold **Esc** to stop.
4. Review the stack, remove any repeated section and click **Save PDF**.

## Walkthrough

[Open the live demo](https://snibble.vercel.app/) · [Open the sample PDF](Preview/weekend.pdf)

[Scrolling screenshots on Windows](https://snibble.vercel.app/scrolling-screenshot-windows.html) · [Combine screenshots into a PDF](https://snibble.vercel.app/screenshots-to-pdf.html)

Open the live demo or launch `Preview/index.html` locally. Choose **Try the tools → Watch scroll to PDF**. Switch to the coffee recipe to replay with a different page. The website simulates the flow with sample documents. Only the Windows utility captures your screen.

<details open>
<summary><b>Explore a sample capture</b></summary>

| The page | The exported result |
| :---: | :---: |
| [<img src="Preview/weekend.webp" width="260" alt="Weekend guide and Saturday itinerary">](Preview/weekend.webp) | [Weekend guide · 2 pages](Preview/weekend.pdf) |
| [<img src="Preview/coffee.webp" width="260" alt="Iced coffee recipe">](Preview/coffee.webp) | [Coffee recipe · 2 pages](Preview/coffee.pdf) |

</details>

<details>
<summary><b>Which tool should I use?</b></summary>

| Tool | Windows action |
|---|---|
| <img src="assets/snap.png" width="28" alt=""> Snip Snap | Save one selected area as a PNG |
| <img src="assets/long.png" width="28" alt=""> Scrollzilla | Scroll and capture overlapping frames |
| <img src="assets/page.png" width="28" alt=""> PDF Press | Export the ordered stack to a local PDF |
| <img src="assets/belly.png" width="28" alt=""> Stack Attack | Add PNGs and JPEGs, then reorder them |
| <img src="assets/book.png" width="28" alt=""> Snip Stash | Open saved files in Explorer |
| <img src="assets/settings.png" width="28" alt=""> Knob Lab | Adjust frame limit and delay for this session |

</details>

## Architecture

<p align="center">
  <img src="docs/assets/capture-flow.png" width="640" alt="Snip Snap saves one PNG. Scrollzilla trims overlapping frames into PNG strips. Review and reorder these captures or imported PNG and JPEG files, then export a PDF.">
</p>

The [Windows source](Snibble.cs) compares sampled RGB values between frames. The matcher uses changed pixels to ignore fixed headers. It retries uncertain overlaps, retains unmatched frames for review and reduces the wheel step. The default limit is 200 frames. Consecutive strips from one run are grouped for pagination.

## Tech stack

| Layer | Implementation |
|---|---|
| Desktop | C# · Windows Forms · .NET Framework 4.8 |
| Capture | System.Drawing · Windows mouse wheel input |
| PDF | Local JPEG encoding and PDF writer |
| Interactive preview | HTML · CSS · JavaScript · Motion |

## Beta notes

The desktop app uses a static mascot. The animated mascot, double-Alt shortcut and sample text search belong to the website. PDFs are image-based. Fixed headers, animations and repeated patterns can cause gaps or duplicates. The [Windows build](https://github.com/pottabatinivamshi-cpu/Snibble/actions/workflows/windows.yml) checks installation, tray initialization, PDF export and removal. The regression test checks a long Chrome page with a sticky header and animated widget, including the final footer and total image height.

[Setup and first-run checks](SETUP.md) · [Original user guide](README.txt)
