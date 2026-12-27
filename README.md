# Snibble

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/assets/hero-dark.svg">
  <img src="docs/assets/hero-light.svg" width="100%" alt="Snibble for Windows — One long scroll, one tidy PDF">
</picture>

<p align="center">
  <a href="SETUP.md"><img src="docs/assets/platform.svg" alt="Windows 10 and 11"></a>
  <a href="Start-Snibble.cmd"><img src="docs/assets/runtime.svg" alt=".NET Framework 4.8"></a>
  <a href="#beta-notes"><img src="docs/assets/status.svg" alt="Beta"></a>
  <a href="#architecture"><img src="docs/assets/privacy.svg" alt="Local capture"></a>
</p>

**Capture a scrolling page, review the strips and save a PDF on Windows.** Snibble works with visible pixels, so you can use it across apps without installing a browser extension or downloading an AI model.

[Windows setup](SETUP.md) · [Try the walkthrough](#walkthrough) · [Architecture](#architecture) · [Troubleshooting](SETUP.md#troubleshooting)

## Quick start

1. Choose **Code → Download ZIP** and extract the entire folder.
2. Run **Start-Snibble.cmd** on Windows 10 or 11. The first launch builds Snibble.exe using the .NET Framework compiler.
3. Put a page behind Snibble, open **Scrollzilla** and drag around the scrolling content. Hold **Esc** to stop.
4. Review the stack, remove any repeated section and click **Save PDF**.

## Walkthrough

[Interactive preview](Preview/index.html) · [Open the sample PDF](Preview/weekend.pdf)

Open the extracted `Preview/index.html` in Edge or Chrome. Choose **Try the tools → Watch scroll to PDF**. Switch to the coffee recipe to replay with a different page. The website simulates the flow with sample documents. Only the Windows utility captures your screen.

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

```mermaid
flowchart TD
  A[Drag a rectangle] --> B[Copy visible pixels]
  B --> C{Scroll capture?}
  C -->|Yes| D[Compare frames and trim overlap]
  D -->|Next wheel step| B
  D --> E[PNG strips in Pictures / Snibble]
  C -->|No| E
  E --> F[Review and reorder]
  G[Import PNG or JPEG] --> F
  F --> H[Paginate and write PDF]
  classDef local fill:#ded7ff,color:#171324,stroke:#6045eb
  class E,F,H local
```

The [Windows source](Snibble.cs) compares sampled RGB values between frames. If overlap is uncertain, it keeps the last full frame and stops for review. Consecutive strips from one run are grouped for pagination.

## Tech stack

| Layer | Implementation |
|---|---|
| Desktop | C# · Windows Forms · .NET Framework 4.8 |
| Capture | System.Drawing · Windows mouse wheel input |
| PDF | Local JPEG encoding and PDF writer |
| Interactive preview | HTML · CSS · JavaScript · Motion |

## Beta notes

The desktop app uses a static mascot. The animated mascot, double-Alt shortcut and sample text search belong to the website. PDFs are image-based. Fixed headers, animations and repeated patterns can cause gaps or duplicates. Windows compilation and live capture still need validation.

[Setup and first-run checks](SETUP.md) · [Original user guide](README.txt) · [Gobble asset notice](Preview/Gobble-LICENSE.txt) · [Motion notice](Preview/motion-license.txt)
