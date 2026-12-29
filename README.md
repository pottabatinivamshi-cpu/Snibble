# Snibble

![Snibble for Windows — One long scroll, one tidy PDF](docs/assets/hero.png)

<p align="center">
  <a href="https://apps.microsoft.com/detail/9P1SFC8RKB2K"><img alt="Get Snibble from Microsoft Store" src="https://img.shields.io/badge/Get-Microsoft%20Store-FFE35C.svg?style=for-the-badge&amp;labelColor=29261F&amp;logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0iI2YyNTAyMiIgZD0iTTAgMGgxMXYxMUgweiIvPjxwYXRoIGZpbGw9IiM3ZmJhMDAiIGQ9Ik0xMyAwaDExdjExSDEzeiIvPjxwYXRoIGZpbGw9IiMwMGE0ZWYiIGQ9Ik0wIDEzaDExdjExSDB6Ii8%2BPHBhdGggZmlsbD0iI2ZmYjkwMCIgZD0iTTEzIDEzaDExdjExSDEzeiIvPjwvc3ZnPg%3D%3D"></a>
  <a href="https://snibble.vercel.app/"><img alt="Try Live demo" src="https://img.shields.io/badge/Try-Live%20demo-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <a href="https://snibble.vercel.app/Snibble-Setup.exe"><img alt="Download Windows EXE" src="https://img.shields.io/badge/Beta-Windows%20EXE-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <a href="SETUP.md"><img alt="Read Setup guide" src="https://img.shields.io/badge/Read-Setup%20guide-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <br>
  <a href="#walkthrough"><img alt="See Walkthrough" src="https://img.shields.io/badge/See-Walkthrough-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <a href="#architecture"><img alt="Explore Architecture" src="https://img.shields.io/badge/Explore-Architecture-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
  <a href="SETUP.md#troubleshooting"><img alt="Help Troubleshooting" src="https://img.shields.io/badge/Help-Troubleshooting-F7F2EA.svg?style=for-the-badge&amp;labelColor=29261F"></a>
</p>

**Capture a scrolling page, review the strips and save a PDF on Windows.** Snibble works with visible pixels, so you can use it across apps without installing a browser extension or downloading an AI model.

**Now on the Microsoft Store!** [Install Snibble for free](https://apps.microsoft.com/detail/9P1SFC8RKB2K). The standalone unsigned EXE remains an optional beta for custom installation folders. [Privacy policy](https://snibble.vercel.app/privacy.html)

## Portable preview 1.10.1 · Windows x64

[![Download portable preview](https://img.shields.io/badge/Download-1.10.1%20ZIP-FFE35C.svg?style=for-the-badge&labelColor=29261F)](https://snibble.vercel.app/Snibble-1.10.1-Portable.zip) [![Verify checksum](https://img.shields.io/badge/Verify-SHA--256-F7F2EA.svg?style=for-the-badge&labelColor=29261F)](https://snibble.vercel.app/Snibble-1.10.1-Portable.zip.sha256)

Exit Snibble from the tray, extract the unsigned ZIP and keep the EXE and DLL together. The Microsoft Store has a separate release schedule.

- Scrollzilla looks for the top once, then captures downward. It detects repeated views and stalls in desktop apps. Check the last strip on virtualized lists and infinite views.
- Press **F8** to pause or resume and **Esc** to stop. Filter and select up to 25 additional same-site pages.
- Keep scans in separate stacks, merge them, edit copies in Snip Studio and export selected pages as a continuous PNG or an A4, Letter or continuous PDF.
- Source-based filenames and separate PDF and PNG folders keep exports organized.

[Build kit](releases/1.10.1/Snibble-1.10.1-Build-Kit.zip) · [Setup and limitations](SETUP.md)

## Features

| Feature | What it does |
| --- | --- |
| Scrolling screenshot | Capture a long webpage or a scrollable area automatically. |
| **Linked webpage capture** | Capture multiple connected pages automatically. Enable the optional mode, search by URL or title and choose additional pages from the same site. |
| Screenshot to PDF | Review, reorder and export captures into one tidy PDF. |

Linked webpage capture is **off by default** and uses a separate Edge WebView2 session. Follow the [linked webpage capture guide](https://snibble.vercel.app/scrolling-screenshot-windows.html#linked-pages).

## Quick start

**Recommended: Microsoft Store** · Windows 10 or 11 · Free

1. Open the [Microsoft Store listing](https://apps.microsoft.com/detail/9P1SFC8RKB2K) on your PC and install Snibble.
2. Launch Snibble from Start.
3. Open **Scrollzilla** to capture from the top, or select an area manually. Press **Esc** to stop.
4. For multiple pages, enable **Include linked pages** and use **Find links**. Search by title or URL and choose additional pages on the same site. This uses a separate Edge WebView2 session.
5. Review the stack, remove any repeated section and click **Save PDF**.

**Alternative:** [Download the unsigned EXE beta (1.6.3)](https://snibble.vercel.app/Snibble-Setup-1.6.3.exe) if you need the standalone installer and custom folders. [SHA-256 checksum](https://snibble.vercel.app/Snibble-Setup.exe.sha256) · [GitHub mirror](https://github.com/pottabatinivamshi-cpu/Snibble/raw/main/Preview/Snibble-Setup-1.6.3.exe) · [Packaging notes](installer/preview/README.md)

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

The [earlier Windows source](Snibble.cs) compares sampled RGB values between frames. The matcher uses changed pixels to ignore fixed headers. It retries uncertain overlaps, retains unmatched frames for review and reduces the wheel step. The default limit is 200 frames. Consecutive strips from one run are grouped for pagination.

## Tech stack

| Layer | Implementation |
|---|---|
| Desktop | C# · Windows Forms · .NET Framework 4.8 |
| Capture | System.Drawing · Windows mouse wheel input |
| PDF | Local JPEG encoding and PDF writer |
| Interactive preview | HTML · CSS · JavaScript · Motion |

## Beta notes

Close the window to keep Snibble in the tray. Double-tap Alt to reopen it. Use **Exit Snibble** to quit. PDFs are image-based. Animations and delayed images may cause gaps. The 1.6.3 installer uses a compiled 1.6.2 base. The root source builds an earlier version. Store CI packages the versioned portable payload. See [packaging notes](installer/preview/README.md).

[Setup and first-run checks](SETUP.md) · [Original user guide](README.txt)
