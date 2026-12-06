[简体中文](README.md) | **English** | [繁體中文](README-ZH_TW.md)

<div align="center">

<img src="PCL.Launcher/Assets/Images/icon.svg" alt="Logo" width="80" height="80">

# PCL V

[![Stars](https://img.shields.io/github/stars/NS-Community/PCL-V?style=for-the-badge&logo=data:image/svg%2bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZlcnNpb249IjEiIHdpZHRoPSIxNiIgaGVpZ2h0PSIxNiI+PHBhdGggZD0iTTggLjI1YS43NS43NSAwIDAgMSAuNjczLjQxOGwxLjg4MiAzLjgxNSA0LjIxLjYxMmEuNzUuNzUgMCAwIDEgLjQxNiAxLjI3OWwtMy4wNDYgMi45Ny43MTkgNC4xOTJhLjc1MS43NTEgMCAwIDEtMS4wODguNzkxTDggMTIuMzQ3bC0zLjc2NiAxLjk4YS43NS43NSAwIDAgMS0xLjA4OC0uNzlsLjcyLTQuMTk0TC44MTggNi4zNzRhLjc1Ljc1IDAgMCAxIC40MTYtMS4yOGw0LjIxLS42MTFMNy4zMjcuNjY4QS43NS43NSAwIDAgMSA4IC4yNVoiIGZpbGw9IiNlYWM1NGYiLz48L3N2Zz4=&logoSize=auto&label=stars&labelColor=444444&color=eac54f)](https://github.com/NS-Community/PCL-V/)
![GitHub Release](https://img.shields.io/github/v/release/NS-Community/PCL-V?label=release&logo=github&style=for-the-badge)
![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/NS-Community/PCL-V/build-test.yml?style=for-the-badge)

[![Issues](https://img.shields.io/github/issues/NS-Community/PCL-V?style=for-the-badge&label=issues&labelColor=444444&color=1F883D&logo=github)](https://github.com/NS-Community/PCL-V/issues)
[![Pull requests](https://img.shields.io/github/issues-pr/NS-Community/PCL-V?style=for-the-badge&label=pull%20requests&labelColor=444444&color=1F883D&logo=github)](https://github.com/NS-Community/PCL-V/pulls)
![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/NS-Community/PCL-V/total?style=for-the-badge)
[![Bilibili](https://img.shields.io/badge/Author-bilibili-00A4DB?style=for-the-badge&labelColor=444444&logo=bilibili)](https://space.bilibili.com/429578879) <br />

[Download PCL V](https://github.com/NS-Community/PCL-V/releases/latest) |
[Upstream: PCL CE](https://github.com/PCL-Community/PCL-CE)

[Submit issues](https://github.com/NS-Community/PCL-V/issues/new/choose) |
[Release notes](https://github.com/NS-Community/PCL-V/releases)

</div>

PCL V (Plain Craft Launcher Variant) is a launcher derived from PCL Community Edition. On top of the community features, it adds genuine verification so that every user can sign in with their own Microsoft account.

PCL V uses the same in-app cloud update as PCL2/CE: when a new version is available it shows a popup and can install it in one click. Changelogs and announcements come directly from this repository's GitHub Releases. The Windows build is a single self-contained executable; running it in any new folder automatically creates a `PCL\` data directory there.

PCL V version numbers do not strictly correspond to PCL or PCL CE. Please do not report PCL V issues to the official PCL repository or to PCL CE.

Everyone is welcome to try it out!

## 🔄 Cloud Update and Announcements

- The launcher checks this repository's [Releases](https://github.com/NS-Community/PCL-V/releases) and prompts you when a newer version exists.
- Changelogs are taken from the release body, and announcements follow GitHub Releases as well — publishing a release publishes the announcement.
- Stable updates use normal releases; the `Beta` update channel uses releases marked as pre-release.
- For Windows updates, upload an `.exe` asset. For multiple architectures, label the file names with `x64` / `arm64`.

## 💻 Supported Platforms

### Windows

| Version | Architecture | Support | Requirements |
|---|---|---|---|
| Windows 11 24H2 (E) / 25H2 or later | x64, ARM64 | ✅ Fully supported | .NET 10 Runtime (not needed for the self-contained exe) |
| Windows 10 21H2 / 22H2 | x64, ARM64 | ✅ Fully supported | .NET 10 Runtime (not needed for the self-contained exe) |
| Windows Server 2022 (20348) or later | x64, ARM64 | ✅ Fully supported | .NET 10 Runtime (not needed for the self-contained exe) |
| Windows 10 1607 (E) / 1809 (E) | x64 | ⚠️ Limited support | .NET 10 Runtime (not needed for the self-contained exe) |
| Other Windows 11 / 10 / Windows Server, Windows 8.x, 7 or earlier | / | ❌ Not supported | / |

<small>`(E)` means Enterprise LTSC / ESU / Server editions.</small>

<small>Windows Insider Preview versions with official support are usually fully supported as well, but sometimes a few features may not work properly. Please submit an Issue if you encounter problems.</small>

### Linux

| Distribution | Architecture | Support | Requirements |
|---|---|---|---|
| Common glibc desktop distributions<br>(Ubuntu 22.04 or later, Fedora 43 or later, Arch Linux, etc.) | x64 | ✅ Supported | .NET 10 Runtime, X11, Wayland experimental |
| Same as above | ARM64 | ✅ Supported | .NET 10 Runtime, X11 |
| Other glibc desktop distributions | x64, ARM64 | ⚠️ Limited support | Requires glibc 2.27 or later and a working X11 desktop |
| Alpine and other musl distributions | x64, ARM64 | ❌ Not supported | Current artifacts have not been tested on musl |

<small>X11 is used by default. Set `PCL_USE_WAYLAND=1` to try native Wayland. If initialization fails, it falls back to X11 automatically. Wayland also requires `libwayland-client` and `libxkbcommon`.</small>

### macOS

| Version | Architecture | Support | Requirements |
|---|---|---|---|
| macOS 15 Sequoia or later | Apple Silicon (ARM64), Intel (x64) | ✅ Supported | .NET 10 Runtime |
| macOS 12 Monterey ~ 14 Sonoma | Apple Silicon (ARM64), Intel (x64) | ⚠️ Limited support | .NET 10 Runtime |
| macOS 11 Big Sur or earlier | / | ❌ Not supported | / |

<small>The latest macOS Beta version is usually fully supported as well, but sometimes a few features may not work properly. Please submit an Issue if you encounter problems.</small>

**✅ Fully supported**: We will provide as much support as possible. Please make sure you are using the latest version.

**⚠️ Limited support**: These platforms usually work, but we cannot guarantee every feature works correctly. The community will help when possible. You may need to upgrade to a fully supported platform before getting further support.

**❌ Not supported**: These platforms generally cannot run PCL V and may not even start. Please upgrade your system before using PCL V.

**Note**:
- Only the latest version of the launcher is supported.
- Some issues depend on the system environment. For example, incomplete system components may still require a system upgrade.
- We recommend a newer OS for a better experience.
- You can still try PCL V on unsupported systems, but you may run into more problems.

## If you like it, Thanks for you give a STAR!

## 🔒 License

- `PCL.Launcher/` and `PCL.Launcher.Core/` use a [custom license](https://github.com/NS-Community/PCL-V/blob/main/PCL.Launcher.Core/LICENCE)
- `All other directories` use [Apache License 2.0](https://github.com/NS-Community/PCL-V/blob/main/LICENSE)

## 🌟 Statistics

[![Star History Chart](https://api.star-history.com/svg?repos=NS-Community/PCL-V&type=Date)](https://www.star-history.com/#NS-Community/PCL-V&Date)

**Views** (Total / Today): [![Hits](https://hits.zkitefly.eu.org/?tag=https://github.com/NS-Community/PCL-V)](https://hits.zkitefly.eu.org/?tag=https://github.com/NS-Community/PCL-V&web=true)

## ❤️ Contributors

[![](https://contrib.rocks/image?repo=NS-Community/PCL-V)](https://github.com/NS-Community/PCL-V/graphs/contributors)
