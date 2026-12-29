# Snibble for Microsoft Store

[Windows build](https://github.com/pottabatinivamshi-cpu/Snibble/actions/workflows/store.yml) · [Listing and reviewer notes](Listing.md) · [Privacy](https://snibble.vercel.app/privacy.html)

**Public release:** [Snibble on Microsoft Store](https://apps.microsoft.com/detail/9P1SFC8RKB2K). The Store listing is live as of December 29, 2026. The preview and submission instructions below are for developers preparing future builds, not end-user installation.

The x64 MSIX contains the WinForms app, icons and third-party notice. It does not launch the EXE installer, create desktop shortcuts or register startup tasks. The EXE is a separate beta distribution.

## Preview

The preview uses a placeholder publisher. It is unsigned and intended for package review. Do not distribute it as an installer or upload it to Partner Center.

On a disposable x64 Windows machine with .NET Framework 4.8, PowerShell 7 and the Windows SDK, run from the repository root with no other Snibble instance running.

```powershell
pwsh -File store/build.ps1 -Test -Screenshots
```

Look in `out/MSIX-Preview` for the package, SHA-256 and two 1366 × 768 listing images. The script uses MakeAppx to pack and unpack the app, verifies each payload hash and runs the unpacked app's tray and PDF self-test. The separate screenshot harness renders the Windows form with sample data and is excluded from the package.

## Prepare the Store submission

1. [Register and verify the publisher](https://storedeveloper.microsoft.com/). Reserve the app name in [Partner Center](https://partner.microsoft.com/dashboard). Choose the packaged MSIX path. Review the name and rights before release.
2. Under **Product management → Product identity**, copy the exact strings into the following GitHub Actions repository variables. These are public manifest values. Never put credentials, identity documents or signing keys here.

| Partner Center | Repository variable |
| --- | --- |
| Package/Identity/Name | STORE_IDENTITY_NAME |
| Package/Identity/Publisher | STORE_PUBLISHER |
| Package/Properties/PublisherDisplayName | STORE_PUBLISHER_DISPLAY_NAME |

3. Confirm the reserved name matches the manifest display name. If it differs, adjust the display name and listing before submission. Run **Store MSIX** manually and check the resulting manifest and version. Increment the third version component for later submissions and keep the fourth component zero.
4. Use a private Store flight or restricted audience to test the signed package on Windows 10 and 11. Check installation, launch, scrolling, PDF export, tray, file locations, uninstall and upgrades. Exit the EXE beta first to avoid single-instance conflicts. Run the Windows App Certification Kit and address any failures before public release.
5. Complete pricing, markets, age rating, privacy declarations and support details. Review the full-trust justification and listing screenshots. Submit only the identity-matched Store build for certification.
6. Once the public listing is active, verify its product URL before making it the primary link on the website and README. Keep the unsigned EXE labeled as an optional beta.
