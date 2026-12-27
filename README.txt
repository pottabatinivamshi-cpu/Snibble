SNIBBLE   /   WINDOWS BETA
===========================
Extract the whole ZIP to a writable folder, e.g. D:\Snibble.
Double-click Start-Snibble.cmd. On first run it builds Snibble.exe in this
folder using the Microsoft .NET Framework C# compiler on your computer.
Keep the assets folder beside the EXE. Launch Snibble.exe directly thereafter.
The source is included for inspection. To rebuild, remove the generated EXE
and run the launcher again. No admin access or online services are required.

Target: Windows 10 or 11 with .NET Framework 4.8 and its csc.exe.
If launch fails, run the CMD from a command prompt and note the message.
Managed devices may restrict locally built applications.
This beta was packaged on Linux. Windows compilation and live capture have
not been tested. Test with an ordinary non-sensitive page first.

CAPTURE A WEBSITE
1. Open your page, let it load and scroll to the desired starting point.
   Put Snibble in front of that window. Keep other windows out of the way.
2. Pick Scrollzilla, accept the capture prompt, then drag a rectangle over
   the scrolling content. Keep browser tabs, scrollbars and fixed headers
   outside. Use one monitor and select at least 150 x 300 pixels.
3. Release. The pointer moves to the middle and sends wheel input. Leave
   it there. To stop, hold Esc or move outside the selected rectangle.
   The original scroll position is not restored. Keep notifications off
   as anything covering the selected area can appear in the images.
4. The first view and each new strip save under Pictures\Snibble as PNGs.
   Check the stack. A short strip after a full image is normal. Scrollzilla
   stops on unchanged content, uncertain overlap or the frame limit.
   For a slow page increase the delay in Knob Lab. Animated, sticky, zoomed
   or repetitive content may cause duplicates, gaps or an early stop.
5. Pick Save PDF. Consecutive strips from the same capture are assembled
   into page-sized sections. The final page is trimmed. Image-only PDFs
   may break across text lines. Use Clear stack before a new job.

OTHER TOOLS
Snip Snap     Drag to capture a single area. Esc cancels selection.
Stack Attack  Import local PNG/JPG files. Use Up and Down to reorder.
Snip Stash    Open the saved folder. Use Explorer to search filenames.
PDF Press     Export the current stack. Empty stack opens a file picker.
Knob Lab      Change maximum frames and delay for this session.

No browser extension, OCR, AI model or account. Only visible pixels are
captured. No background crawling, HTML extraction or protected video capture.
The stack resets on exit. Removing rows does not delete saved files.

Preview\index.html is the separate interactive website mockup with animated
mascot, sample documents and demo shortcuts. The desktop utility uses a
static mascot and buttons. Website shortcuts and sample text search are
preview features. Paper texture and font credits are in Preview, including
Gobble-LICENSE.txt. All source and assets are local.
