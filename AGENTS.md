# AGENTS.md

## What this repo is

- .NET MAUI (C#) UI app for CSL RFID handheld readers (CS108 / CS463 / CS710S / CS203XL families). It is the **MAUI successor** of the two Xamarin.Forms + MvvmCross 7 apps:
  - `C:\Projects\GitHub\CS710S-C-Sharp-APP-for-iOS-ANDROID-UWP`
  - `C:\Projects\GitHub\CS203XL-C-Sharp-APP-for-iOS-ANDROID-UWP`
  Goal: one MAUI app that replaces both Xamarin apps.
- **All files, identifiers, comments and docs must be in English.**
- Targets `net10.0-android;net10.0-ios;net10.0-maccatalyst` (+ `net10.0-windows10.0.26100.0` on Windows). Windows / iOS / Android are the shipping platforms; other OSes compile but are untested.

## Layout

| Path | Meaning |
|---|---|
| `CSLRFIDReader-C-Sharp-MAUIAPP.sln` (repo root) | The solution to open: app project **+** `..\CSLibrary2026\CSLibrary2026.csproj` |
| `CSLRFIDReader-C-Sharp-MAUIAPP\CSLRFIDReader-C-Sharp-MAUIAPP.csproj` | The MAUI single project (the only real project) |
| `CSLRFIDReader-C-Sharp-MAUIAPP\MVVM\` | **The only compiled app code** (pages + view models) |
| `CSLRFIDReader-C-Sharp-MAUIAPP\Xamarin_CrossMVVM\` | Legacy Xamarin.Forms/MvvmCross source, **excluded from compilation** by an ItemGroup in the csproj. It is the porting reference/backlog, not live code. Editing it changes nothing at runtime; do not "fix" the exclusion. |
| `...\Services\` | `GlobalVariable`, `CONFIG` (`SystemConfig.cs`), `MauiDialogService`, `SoundPlayer`, `Tools` (`VersionTools.cs`) |
| `...\Converters\`, `...\Platforms\`, `...\Resources\` | Standard MAUI folders |
| `CSLRFIDReader-C-Sharp-MAUIAPP\CSLHandheldReader-C-Sharp-MAUIAPP.sln` | **Stale leftover** – points at a csproj that does not exist. Ignore it; use the root `.sln`. |
| `NuGet.config` **and** `nuget.config` | The same NuGet config is tracked **twice** under different casing (pre-existing repo mistake). Windows keeps only one physical file, so editing it shows up as *both* paths modified in `git status`. Keep them byte-identical, or delete one of them. |

`MVVM\SpecialFeatures\` is an empty placeholder folder (kept alive by a `<Folder Include>` in the csproj).

## Build & verify

There is **no test project, no CI workflow, no lint/format config, no `dotnet test` target**. A successful compile is the only automated check.

```powershell
# Fastest full compile on Windows
dotnet build "CSLRFIDReader-C-Sharp-MAUIAPP\CSLRFIDReader-C-Sharp-MAUIAPP.csproj" -f net10.0-windows10.0.26100.0

# Other TFMs (all of them compile on Windows; iOS/MacCatalyst packaging and signing need macOS)
dotnet build "CSLRFIDReader-C-Sharp-MAUIAPP\CSLRFIDReader-C-Sharp-MAUIAPP.csproj" -f net10.0-android
dotnet build "CSLRFIDReader-C-Sharp-MAUIAPP\CSLRFIDReader-C-Sharp-MAUIAPP.csproj" -f net10.0-ios
dotnet build "CSLRFIDReader-C-Sharp-MAUIAPP\CSLRFIDReader-C-Sharp-MAUIAPP.csproj" -f net10.0-maccatalyst
```

Toolchain: .NET 10 SDK with the `android`, `ios`, `maccatalyst` and `maui-windows` workloads installed (`dotnet workload list`).

## Verified blockers (hit these before anything else)

1. **The local NuGet feed is an absolute Windows path.** `nuget.config` sets `local-cslibrary2026` → `C:\Projects\GitHub\CSLibrary2026\nuget\packages` (it holds the published `CSLibrary2026.*.nupkg` files). NuGet resolves a missing local source as a hard error, so if that folder is moved, renamed or absent on another machine/CI agent, restore fails with:
   `error NU1301: The local source '...' doesn't exist.`
   Fix the path in `nuget.config`, or restore with `--configfile` pointing at a config that only lists nuget.org. The app needs no local feed while it uses a ProjectReference to CSLibrary2026.
2. **MAUI Resizetizer rejects non-conforming resource names.** Image file names must be lowercase, start/end with a letter, contain only alphanumerics/underscores, and be globally unique. `Resources\Images\CSL Logo.ico` + `CSL Logo2.ico` broke **every** TFM with `One or more invalid file names were detected`. They have been renamed to `csllogo.ico` / `csllogo2.ico` — note `csl_logo.ico` collides with the existing `csl_logo.jpg`.

## Known issues (open, deliberately not fixed yet)

- **Audio is not wired up.** `Resources\Music\*.mp3` has no `MauiAsset` entry in the csproj, so the files are not packaged and `SoundPlayer.PlaySound` → `OpenAppPackageFileAsync("beep3s1khz.mp3")` throws at runtime. `MauiProgram` also never calls `ConfigureMauiAudio`, so `IAudioManager` is not registered. Fix = add `<MauiAsset Include="Resources\Music\**" />` + `builder.ConfigureMauiAudio(...)`.
- **iOS has no Bluetooth usage string.** `Platforms\iOS\Info.plist` has no `NSBluetoothAlwaysUsageDescription`, so BLE scanning is rejected on a real device until that key is added.

## Conventions that are not obvious from the folder tree

- **Namespaces do not follow the folders.** Everything lives under `CSLHandheldReader_C_Sharp_MAUIAPP` (the csproj `RootNamespace` says `CSLRFIDReader_C_Sharp_MAUIAPP`, but every file declares its own namespace — trust the files):
  - Pages → `CSLHandheldReader_C_Sharp_MAUIAPP.Maui.Views` (files under `MVVM\<Feature>\Page*.xaml`)
  - View models → `CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels` (files under `MVVM\<Feature>\ViewModel*.cs`)
  - `Services\`, `Converters\` → `CSLHandheldReader_C_Sharp_MAUIAPP.Services` / `.Converters`
  A new XAML page must set `x:Class="CSLHandheldReader_C_Sharp_MAUIAPP.Maui.Views.PageX"` and every `clr-namespace` in XAML must match, or the XAML compiler will not find the code-behind.
- **View models use `CommunityToolkit.Mvvm` 8.4.2.** View models derive from `ObservableObject` and use `[ObservableProperty]` / `[RelayCommand]`. Because the app is a WinUI 3 host, the source generator's field-based form raises `MVVMTK0045` — **always declare the observable members as C# 13 partial properties**:
  ```csharp
  [ObservableProperty]
  public partial string RegionText { get; set; } = "";
  ```
  The generated command name drops a trailing `Async`: `SaveAsync()` → `SaveCommand`.
- **The Settings pages are the reference implementation of MVVM in this app.** `MVVM\Settings\` holds one view model per page (`ViewModelAbout`, `ViewModelSettingOperation`, `ViewModelSettingAdministration`, `ViewModelSettingAntenna`, `ViewModelSettingPowerSequencing`) on top of `SettingsViewModelBase`. The page code-behind only creates the view model, forwards `OnAppearing`/`OnDisappearing` and forwards entry validation callbacks — it holds no business logic.
- **Dialogs go through `IMauiDialogService`, never `Page.DisplayAlert` from a view model.** `ShowAlertAsync`, `ShowConfirmAsync` and `ShowActionSheetAsync` are the only way a view model may talk to the user.
- **View models are created by the page, not by DI.** Each page constructs its VM in the code-behind and assigns `BindingContext`. `IMauiDialogService` is resolved as `Handler?.MauiContext?.Services.GetService<IMauiDialogService>() ?? new MauiDialogService()` (the `Handler` is still null in the constructor, so the fallback is what actually runs).
- **XAML is NOT validated at build time in this project.** A wrong `{Binding Path}` or even a non-existent element property compiles without a warning or error — verify binding paths by hand. `x:DataType` is still set on the Settings pages so the compiler knows the view model type, but it does not turn into a build-time check here.
- **`Entry.Unfocused` / `Completed` / `Switch.PropertyChanged` have no command equivalent in MAUI.** Keep them in the code-behind as thin forwarders to a public view model method (that is how the Settings pages validate their numeric fields).
- **Navigation** is `Shell.Current.Navigation.PushAsync(new PageX())`; the only Shell route is `MainPage` in `AppShell.xaml`. Pages are not registered in `AppShell.xaml`.
- **`GlobalVariable` (static) is the single state holder**: `_reader` (`CSLibrary.HighLevelInterface`), `_config` (`CONFIG`), `_readerID`, plus all cross-page selections/filter masks. `GlobalVariable._config` stays **null until a reader is connected** and `RFState.INITIALIZATION_COMPLETE` fires — always null-guard it.
- **BLE flow**: `CSLibrary.DeviceFinder.Initialize(adapter, bluetoothLe)` → `RFIDReaderFinder.SearchDevice()` → stop the search → `GlobalVariable._reader.ConnectAsync(adapter, device, reader.Protocol)` for BLE, or `ConnectAsync(ip, reader.Protocol)` for TCP/IP. The unified finder returns every reader model over every interface.
- **One shared reader instance** across all pages: always `ClearEventHandler()` on `rfid`/`notification`/`barcode` in `OnDisappearing` and re-subscribe in `OnAppearing`. Stale handlers cause cross-page misbehaviour.
- **CSLibrary2026's unified API is the source of truth.** `HighLevelInterface.DisconnectAsync()` returns **void** (the old HAL returned `Task<bool>`). Do not add `_ =` discards or compatibility shims — fix the app. See `C:\Projects\GitHub\CSLibrary2026\AGENTS.md`.

## CSLibrary2026 dependency

- Local development uses a **ProjectReference** to `C:\Projects\GitHub\CSLibrary2026\CSLibrary2026.csproj` (written as `..\..\CSLibrary2026\CSLibrary2026.csproj` from the app project folder). The `main` branch is expected to consume the **NuGet package `CSLibrary2026`** instead — swap the ProjectReference for a `PackageReference` when merging to main.
- The library lives in its own repository (`C:\Projects\GitHub\CSLibrary2026`, with its own `AGENTS.md`). **Never vendor or patch library source from here**; library bugs are fixed upstream.
- This repo's `nuget.config` applies to the **app project only** — `CSLibrary2026` is a sibling directory with no config of its own, so it restores with the user-level `NuGet.Config` (nuget.org + machine-local sources), not with this repo's sources.

## Porting status (what is missing)

Only these screens are ported and live in `MVVM/`: Main Menu, Device List (connect), Inventory, and Settings (About, Setting, Administration, Antenna, Operation, Power Sequencing). `MVVM\GeigerSearch\ViewModelGeiger.cs` exists but has **no page**.

Not ported yet — they exist only in `Xamarin_CrossMVVM/` and are the backlog: Read/Write, Register Tag, Geiger page, Security/Kill, RFID Filter (pre/post/RSSI), Barcode scan + inventory-n-scan, Special Functions and all of its sub-features (ASYGN, Barcode+RFID, Impinj special features, Wedge forwarder, LED tag, RFMicron S2/S3, MQTT, MultiBank, temp+GPS, UCODE8, Xerxes/Axzon).

In `MVVM\ViewModelMainMenu.cs` the handlers for those screens are commented-out `TODO`s — only Inventory, Settings and Connect navigate today. When porting a screen, copy the Xamarin version from `Xamarin_CrossMVVM\` and replace MvvmCross (`MvxCommand`, `IMvxNavigationService`, `Mvx.IoCProvider`) with plain `ICommand` + `Shell.Current.Navigation`, and `Acr.UserDialogs` with `IMauiDialogService`.

## Runtime / hardware notes

- **Android** BLE scanning needs location permission even on API 31+ (`Permissions.LocationWhenInUse`); it is requested in `ViewModelMainMenu.GetPermission()` and `PageDeviceList.CheckAndRequestPermissions()`. `Platforms\Android\AndroidManifest.xml` declares `BLUETOOTH_SCAN` with `neverForLocation` plus coarse/fine location.
- A reader that is paired in the OS Bluetooth list, or that is in HID mode (fast-flashing Bluetooth LED), cannot be connected; the app tells the user to remove the pairing and leave HID mode.
- On Windows the app is packaged as MSIX (`commandName: MsixPackage` in `Properties\launchSettings.json`); per the legacy Xamarin READMEs, an installer built on Windows 11 may not install on Windows 10.
