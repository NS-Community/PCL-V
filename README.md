**简体中文** | [English](README-EN.md) | [繁體中文](README-ZH_TW.md)

<div align="center">

<img src="PCL.Launcher/Assets/Images/icon.svg" alt="Logo" width="80" height="80">

# PCL V

[![Stars](https://img.shields.io/github/stars/NS-Community/PCL-V?style=for-the-badge&logo=data:image/svg%2bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZlcnNpb249IjEiIHdpZHRoPSIxNiIgaGVpZ2h0PSIxNiI+PHBhdGggZD0iTTggLjI1YS43NS43NSAwIDAgMSAuNjczLjQxOGwxLjg4MiAzLjgxNSA0LjIxLjYxMmEuNzUuNzUgMCAwIDEgLjQxNiAxLjI3OWwtMy4wNDYgMi45Ny43MTkgNC4xOTJhLjc1MS43NTEgMCAwIDEtMS4wODguNzkxTDggMTIuMzQ3bC0zLjc2NiAxLjk4YS43NS43NSAwIDAgMS0xLjA4OC0uNzlsLjcyLTQuMTk0TC44MTggNi4zNzRhLjc1Ljc1IDAgMCAxIC40MTYtMS4yOGw0LjIxLS42MTFMNy4zMjcuNjY4QS43NS43NSAwIDAgMSA4IC4yNVoiIGZpbGw9IiNlYWM1NGYiLz48L3N2Zz4=&logoSize=auto&label=stars&labelColor=444444&color=eac54f)](https://github.com/NS-Community/PCL-V/)
![GitHub Release](https://img.shields.io/github/v/release/NS-Community/PCL-V?label=release&logo=github&style=for-the-badge)
![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/NS-Community/PCL-V/build-test.yml?style=for-the-badge)

[![Issues](https://img.shields.io/github/issues/NS-Community/PCL-V?style=for-the-badge&label=issues&labelColor=444444&color=1F883D&logo=github)](https://github.com/NS-Community/PCL-V/issues)
[![Pull requests](https://img.shields.io/github/issues-pr/NS-Community/PCL-V?style=for-the-badge&label=pull%20requests&labelColor=444444&color=1F883D&logo=github)](https://github.com/NS-Community/PCL-V/pulls)
![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/NS-Community/PCL-V/total?style=for-the-badge)
[![哔哩哔哩](https://img.shields.io/badge/作者主页-bilibili-00A4DB?style=for-the-badge&labelColor=444444&logo=bilibili)](https://space.bilibili.com/429578879) <br />

[下载 PCL V](https://github.com/NS-Community/PCL-V/releases/latest) |
[上游存储库 PCL CE](https://github.com/PCL-Community/PCL-CE)

[提交问题](https://github.com/NS-Community/PCL-V/issues/new/choose) |
[更新公告](https://github.com/NS-Community/PCL-V/releases)

</div>

PCL V（Plain Craft Launcher Variant）是基于 PCL Community Edition 二次开发的启动器，在社区版功能之上加入了正版验证——每个人都可以登录自己的微软正版账号。

PCL V 采用与 PCL2/CE 一致的应用内云更新：检测到新版本时弹窗提示，更新说明与公告直接跟随本仓库的 GitHub Releases。Windows 版本为单文件自包含 exe，放到任意新目录运行后会在该目录自动生成 `PCL\` 数据文件夹。

PCL V 的版本号与 PCL、PCL CE 主线并非严格对应关系，请不要向 PCL 官方仓库或 PCL CE 仓库反馈 PCL V 的问题。

欢迎大家来用用看！

## 🔄 云更新与公告

- 启动器会自动检查本仓库的 [Releases](https://github.com/NS-Community/PCL-V/releases)，发现新版本时弹窗提示并支持一键下载更新。
- 更新日志取自 Release 正文，公告同样来自 GitHub Releases，因此发布 Release 即同步更新公告。
- 正式版使用非预发布 Release，预览版（`Beta` 更新通道）使用标记为 Pre-release 的 Release。
- 发布 Windows 更新包时，请上传 `.exe` 附件；多架构可分别在文件名中标注 `x64` / `arm64`。

## 💻 支持平台

### Windows

| 版本 | 架构 | 支持情况 | 环境要求 |
|---|---|---|---|
| Windows 11 24H2 (E) / 25H2 或以上 | x64、ARM64 | ✅ 完整支持 | .NET 10 Runtime（自包含 exe 无需额外安装） |
| Windows 10 21H2 / 22H2 | x64、ARM64 | ✅ 完整支持 | .NET 10 Runtime（自包含 exe 无需额外安装） |
| Windows Server 2022 (20348) 或以上 | x64、ARM64 | ✅ 完整支持 | .NET 10 Runtime（自包含 exe 无需额外安装） |
| Windows 10 1607 (E) / 1809 (E) | x64 | ⚠️ 有限支持 | .NET 10 Runtime（自包含 exe 无需额外安装） |
| 其他 Windows 11 / 10 / Windows Server、Windows 8.x、7 或更低版本 | / | ❌ 不支持 | / |

<small>`(E)` 指 Enterprise LTSC / ESU / Server 版本。</small>

<small>位于官方支持周期内的 Windows Insider Preview 版本通常一并受到完整支持，但部分功能有时可能无法正常工作。遇到问题可以尝试提交 Issue。</small>

### Linux

| 发行版 | 架构 | 支持情况 | 环境要求 |
|---|---|---|---|
| 常见 glibc 桌面发行版<br>（Ubuntu 22.04 及以上、Fedora 43 及以上、Arch Linux 等） | x64 | ✅ 支持 | .NET 10 Runtime、X11、Wayland 实验 |
| 同上 | ARM64 | ✅ 支持 | .NET 10 Runtime、X11 |
| 其他 glibc 桌面发行版 | x64、ARM64 | ⚠️ 有限支持 | 需要 glibc 2.27 及以上，并能使用 X11 桌面 |
| Alpine 等 musl 发行版 | x64、ARM64 | ❌ 不支持 | 当前产物尚未在 musl 环境验证 |

<small>默认使用 X11。设置 `PCL_USE_WAYLAND=1` 可以尝试原生 Wayland。如果初始化失败，会自动回退到 X11。使用 Wayland 还需要安装 `libwayland-client` 和 `libxkbcommon`。</small>

### macOS

| 版本 | 架构 | 支持情况 | 环境要求 |
|---|---|---|---|
| macOS 15 Sequoia 或以上 | Apple Silicon (ARM64)、Intel (x64) | ✅ 支持 | .NET 10 Runtime |
| macOS 12 Monterey ~ 14 Sonoma | Apple Silicon (ARM64)、Intel (x64) | ⚠️ 有限支持 | .NET 10 Runtime |
| macOS 11 Big Sur 或更低版本 | / | ❌ 不支持 | / |

<small>最新的 macOS Beta 版通常一并受到完整支持，但部分功能有时可能无法正常工作。遇到问题可以尝试提交 Issue。</small>

**✅ 完整支持**：会尽量提供支持，但请先确保使用最新版本。

**⚠️ 有限支持**：这些平台通常可以运行，但无法保证所有功能正常。遇到问题时，社区会视情况协助。可能需要先升级到完整支持的平台才可以获得进一步支持。

**❌ 不支持**：这些平台基本无法正常使用，甚至可能无法启动。请升级系统后再运行 PCL V。

**注**：
- 社区只为最新版本的启动器提供支持。
- 有些问题与系统环境有关。例如系统组件不完整时，仍需升级系统才能继续获得支持。
- 建议使用较新的操作系统，以获得更好的体验。
- 在不受支持的系统上仍可尝试运行，但可能遇到更多问题。

## 喜欢请给个STAR谢谢！

## 🔒 许可证

- `PCL.Launcher/` 和 `PCL.Launcher.Core/` 使用 [自定义许可证](https://github.com/NS-Community/PCL-V/blob/main/PCL.Launcher.Core/LICENCE)
- `其余所有目录` 使用 [Apache License 2.0](https://github.com/NS-Community/PCL-V/blob/main/LICENSE)

## 🌟 统计数据

[![Star History Chart](https://api.star-history.com/svg?repos=NS-Community/PCL-V&type=Date)](https://www.star-history.com/#NS-Community/PCL-V&Date)

**此页浏览量**（总计 / 今日）：[![Hits](https://hits.zkitefly.eu.org/?tag=https://github.com/NS-Community/PCL-V)](https://hits.zkitefly.eu.org/?tag=https://github.com/NS-Community/PCL-V&web=true)

## ❤️ 贡献者

[![](https://contrib.rocks/image?repo=NS-Community/PCL-V)](https://github.com/NS-Community/PCL-V/graphs/contributors)
