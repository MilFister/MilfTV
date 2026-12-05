# Third-party notices

MilfTV itself is free software, released under the GNU General Public License, version 3 or (at your option) any later version (GPL-3.0-or-later): see `licenses/GPL-3.0.txt`.

MilfTV ships with the components below. Their licence texts are in the `licenses` folder, next to this file (in the source repository and in the installed application).

## Native components

| Component | Version | Licence | Source |
|---|---|---|---|
| libmpv (`libmpv-2.dll`): mpv with FFmpeg, libass, libplacebo and the other libraries of the build | shinchiro build 20261111: mpv v0.42.0-38-gbcde6b93c, FFmpeg N-128766-gcd4e96eb3 | GPL-2.0-or-later, as built (it includes GPL components such as rubberband and libdvdnav) | See "Source code of libmpv" below |
| Vulkan loader (`vulkan-1.dll`) | 1.4.357 | Apache-2.0. Copyright © 2015-2026 The Khronos Group Inc., Valve Corporation, LunarG, Inc. | <https://github.com/KhronosGroup/Vulkan-Loader> |
| ANGLE (OpenGL ES on Direct3D 11, through Avalonia.Angle.Windows.Natives) | 2.1.25547 | BSD-3-Clause, see `licenses/ANGLE-LICENSE.txt` | <https://chromium.googlesource.com/angle/angle> |
| Skia and HarfBuzz (through SkiaSharp and HarfBuzzSharp) | 2.88.9 / 8.3.1.1 | MIT, with the notices in `licenses/SkiaSharp-HarfBuzzSharp-THIRD-PARTY-NOTICES.txt` | <https://github.com/mono/SkiaSharp> |
| SQLite (through SQLitePCLRaw.lib.e_sqlite3) | 3.x | Public domain | <https://sqlite.org> |
| Icon font (`Assets/Fonts/MilfTVIcons.ttf`): 76 icons from Fluent UI System Icons, remapped by MilfTV | commit a3de632 (2026) | MIT. Copyright © 2020 Microsoft Corporation | <https://github.com/microsoft/fluentui-system-icons> |

The ARM64 version ships the ARM64 build of the same Khronos loader published by the Silk.NET project (.NET Foundation, package `Silk.NET.Vulkan.Loader.Native` 2025.9.12, Apache-2.0), and the ARM64 (aarch64) build of libmpv from the same source and date as the x64 one.

### Android version (phone, tablet and TV)

| Component | Version | Licence | Source |
|---|---|---|---|
| libmpv-android (`libmpv.so`, `libplayer.so`): mpv with FFmpeg and the other libraries of the build, for arm64-v8a, armeabi-v7a, x86 and x86_64 | 1.1.0 (Maven Central `dev.jdtech.mpv:libmpv`): mpv 0.42.0, FFmpeg 9.0.2 | GPL-3.0-or-later | See "Source code of libmpv" below |
| Avalonia.Android | 11.3.23 | MIT. Copyright © The AvaloniaUI Project | <https://github.com/AvaloniaUI/Avalonia> |
| Skia, HarfBuzz and SQLite for Android (SkiaSharp and SkiaSharp.NativeAssets.Android, HarfBuzzSharp.NativeAssets.Android, SQLitePCLRaw.lib.e_sqlite3.android); SkiaSharp 3 is used on Android for its 16 KB page-aligned native library | 3.119.4 / 8.3.1.1 / 2.1.13 | MIT / MIT / Apache-2.0 (SQLite itself: public domain) | <https://github.com/mono/SkiaSharp>, <https://github.com/ericsink/SQLitePCL.raw> |
| AndroidX, Kotlin standard library, Guava ListenableFuture, JetBrains annotations (through the Xamarin.AndroidX.*, Xamarin.Kotlin.*, Xamarin.Google.Guava.ListenableFuture and Xamarin.Jetbrains.Annotations packages) | as resolved by Avalonia.Android 11.3.23 | Apache-2.0 for the libraries (see `licenses/Apache-2.0.txt`); MIT for the .NET bindings (© Microsoft Corporation) | <https://developer.android.com/jetpack/androidx>, <https://github.com/dotnet/android-libraries> |

The Android version is not affected by the Windows-only components above (Vulkan loader, ANGLE, WebView2, Velopack runtime features).

The Vulkan loader is used only when Windows does not already provide one (it normally comes with the graphics driver). libmpv needs it to start, even though MilfTV draws the video through OpenGL.

MilfTV itself is licensed under the GNU General Public License, version 3 or any later version (see `LICENSE`), which is compatible with libmpv (GPL-2.0-or-later on Windows, GPL-3.0-or-later on Android; texts in `licenses/GPL-2.0.txt` and `licenses/GPL-3.0.txt`) and with the Apache-2.0 Vulkan loader.

### Source code of libmpv

MilfTV ships libmpv unmodified, as built by the projects below.

**Windows (x64 and ARM64)**: shinchiro build of 11 November 2026 (release `20261111`, files `mpv-dev-x86_64-20261111-git-bcde6b93cc.7z` and `mpv-dev-aarch64-20261111-git-bcde6b93cc.7z`).

- Complete corresponding source, kept with MilfTV so that it remains available: `MilfTV-libmpv-windows-20261111-sources.tar.xz` (310 MB), attached to MilfTV 1.0.0-beta.4: <https://github.com/MilFister/MilfTV/releases/download/v1.0.0-beta.4/MilfTV-libmpv-windows-20261111-sources.tar.xz>, SHA-256 `bf6c6ac22bfaa5284fd9c7873dabcc6b23fef9ef8adf536302811459f5f443df`. It holds the source of every library of the build at the exact commit used, the build scripts with their patches and the Rust crates; its `README.md` explains how the versions were determined and how to rebuild.
- mpv, commit `bcde6b93cca4d128d84e1a60d1a6db2cd81c889e` (v0.42.0-38-gbcde6b93c): <https://github.com/mpv-player/mpv/tree/bcde6b93cca4d128d84e1a60d1a6db2cd81c889e>
- FFmpeg, commit `cd4e96eb314630788b7ff2f9820c395788c023e2` (N-128766-gcd4e96eb3): <https://github.com/FFmpeg/FFmpeg/tree/cd4e96eb314630788b7ff2f9820c395788c023e2>
- Build scripts, commit `bda10a2816ce9908d419b3f4b564227330457e76`: <https://github.com/shinchiro/mpv-winbuild-cmake/tree/bda10a2816ce9908d419b3f4b564227330457e76>. Their `packages` folder lists every other library of the build (libass, libplacebo, HarfBuzz, FreeType, FriBidi, dav1d, rubberband, libdvdnav…) with its source repository. These libraries were built from the state of those repositories on 11 November 2026, when the build ran; the archive above lists the exact commit of each one.

**Android (phone, tablet and TV)**: libmpv-android 1.1.0, tag `v1.1.0` (commit `85a2445098b7cba99576c2963b1417b17b4debdd`): <https://github.com/jarnedemeulemeester/libmpv-android/tree/v1.1.0>. Its file `buildscripts/include/depinfo.sh` sets the version of every library: mpv 0.42.0, FFmpeg 9.0.2, libass 0.17.5, libplacebo 7.387.0, HarfBuzz 15.1.0, FreeType 2.15.0, FriBidi 1.0.18, fontconfig 2.18.3, libxml2 2.15.4, Mbed TLS 3.6.7, dav1d 1.5.4, curl 8.23.0, Lua 5.2.4 and libunibreak 8.0.

## .NET packages

| Package | Version | Licence | Copyright |
|---|---|---|---|
| Avalonia (Avalonia, Desktop, Win32, Skia, Themes.Fluent, Themes.Simple, Controls.ColorPicker, FreeDesktop, Native, X11, Remote.Protocol) | 11.3.23 | MIT | © 2013-2026 The AvaloniaUI Project |
| Avalonia.Controls.ItemsRepeater | 11.1.5 | MIT | © 2013-2024 The AvaloniaUI Project |
| BouncyCastle.Cryptography | 2.7.0 | MIT | © 2000-2026 The Legion of the Bouncy Castle Inc. |
| CommunityToolkit.Mvvm | 8.4.2 | MIT | © .NET Foundation and Contributors |
| HarfBuzzSharp, HarfBuzzSharp.NativeAssets.Win32 | 8.3.1.1 | MIT | © Microsoft Corporation |
| MicroCom.Runtime | 0.11.0 | MIT | © 2021 Nikita Tsukanov |
| Net.Codecrete.QrCodeGenerator (QR code of the in-app problem report; Windows and Android) | 3.2.1 | MIT | © Manuel Bleichenbacher, © Project Nayuki |
| Microsoft.Data.Sqlite.Core | 10.0.15 | MIT | © Microsoft Corporation |
| Microsoft.Extensions.DependencyInjection.Abstractions, Microsoft.Extensions.Logging.Abstractions | 8.0.2, 8.0.3 | MIT | © Microsoft Corporation |
| Microsoft.Web.WebView2 | 1.0.4370.26 | BSD-style, see `licenses/WebView2-SDK-LICENSE.txt` | © Microsoft Corporation |
| SkiaSharp, SkiaSharp.NativeAssets.Win32 | 2.88.9 | MIT | © Microsoft Corporation |
| SQLitePCLRaw (bundle_e_sqlite3, core, lib.e_sqlite3, provider.e_sqlite3) | 2.1.13 | Apache-2.0, see `licenses/Apache-2.0.txt` | © 2014-2024 SourceGear, LLC |
| SSH.NET | 2026.0.1 | MIT | © 2010-2026 Renci |
| System.Security.Cryptography.ProtectedData | 10.0.15 | MIT | © Microsoft Corporation |
| Tmds.DBus.Protocol | 0.21.3 | MIT | © Tom Deseyn |
| Velopack | 1.2.161 | MIT | © Velopack Ltd. |
| .NET runtime (self-contained) | 10.0 | MIT | © .NET Foundation and Contributors |

### MIT licence

The packages marked MIT above are distributed under the following terms, with the copyright notice of each package as listed.

```
Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Online services

- Posters, synopses and trailers: [TMDB](https://www.themoviedb.org), with the user's own API key. This product uses the TMDB API but is not endorsed or certified by TMDB.
