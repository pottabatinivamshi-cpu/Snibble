# Snibble 1.10.1.0 · Microsoft Store

Run `./store/build.ps1 -Test` on Windows x64 with the Windows SDK. The Store workflow verifies the portable ZIP checksum, stages the executable and support library, packages with MakeAppx, compares the unpacked files and runs the application self-test. The manifest template is filled in at build time.

Upload the resulting Store MSIX to the existing Snibble submission in Partner Center. The workflow does not publish to Microsoft. Check desktop scrolling, F8, Esc, linked capture, export and restart on Windows before release. Use current captures for the Store listing.

[Public listing](https://apps.microsoft.com/detail/9P1SFC8RKB2K) · [Privacy](https://snibble.vercel.app/privacy.html)
