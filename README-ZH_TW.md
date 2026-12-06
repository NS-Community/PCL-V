[简体中文](README.md) | [English](README-EN.md) | **繁體中文**

<div align="center">

<img src="PCL.Launcher/Assets/Images/icon.svg" alt="Logo" width="80" height="80">

# PCL V

[![Stars](https://img.shields.io/github/stars/NS-Community/PCL-V?style=for-the-badge&logo=data:image/svg%2bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZlcnNpb249IjEiIHdpZHRoPSIxNiIgaGVpZ2h0PSIxNiI+PHBhdGggZD0iTTggLjI1YS43NS43NSAwIDAgMSAuNjczLjQxOGwxLjg4MiAzLjgxNSA0LjIxLjYxMmEuNzUuNzUgMCAwIDEgLjQxNiAxLjI3OWwtMy4wNDYgMi45Ny43MTkgNC4xOTJhLjc1MS43NTEgMCAwIDEtMS4wODguNzkxTDggMTIuMzQ3bC0zLjc2NiAxLjk4YS43NS43NSAwIDAgMS0xLjA4OC0uNzlsLjcyLTQuMTk0TC44MTggNi4zNzRhLjc1Ljc1IDAgMCAxIC40MTYtMS4yOGw0LjIxLS42MTFMNy4zMjcuNjY4QS43NS43NSAwIDAgMSA4IC4yNVoiIGZpbGw9IiNlYWM1NGYiLz48L3N2Zz4=&logoSize=auto&label=stars&labelColor=444444&color=eac54f)](https://github.com/NS-Community/PCL-V/)
![GitHub Release](https://img.shields.io/github/v/release/NS-Community/PCL-V?label=release&logo=github&style=for-the-badge)
![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/NS-Community/PCL-V/build-test.yml?style=for-the-badge)

[![Issues](https://img.shields.io/github/issues/NS-Community/PCL-V?style=for-the-badge&label=issues&labelColor=444444&color=1F883D&logo=github)](https://github.com/NS-Community/PCL-V/issues)
[![Pull requests](https://img.shields.io/github/issues-pr/NS-Community/PCL-V?style=for-the-badge&label=pull%20requests&labelColor=444444&color=1F883D&logo=github)](https://github.com/NS-Community/PCL-V/pulls)
![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/NS-Community/PCL-V/total?style=for-the-badge)
[![嗶哩嗶哩](https://img.shields.io/badge/作者主頁-bilibili-00A4DB?style=for-the-badge&labelColor=444444&logo=bilibili)](https://space.bilibili.com/429578879) <br />

[下載 PCL V](https://github.com/NS-Community/PCL-V/releases/latest) |
[上游儲存庫 PCL CE](https://github.com/PCL-Community/PCL-CE)

[提交問題](https://github.com/NS-Community/PCL-V/issues/new/choose) |
[更新公告](https://github.com/NS-Community/PCL-V/releases)

</div>

PCL V（Plain Craft Launcher Variant）是基於 PCL Community Edition 二次開發的啟動器，在社群版功能之上加入了正版驗證——每個人都可以登入自己的微軟正版帳號。

PCL V 採用與 PCL2/CE 一致的應用程式內雲端更新：偵測到新版本時會彈窗提示，更新說明與公告直接跟隨本儲存庫的 GitHub Releases。Windows 版本為單檔自包含 exe，放到任意新目錄執行後會在該目錄自動產生 `PCL\` 資料夾。

PCL V 的版本號與 PCL、PCL CE 主線並非嚴格對應關係，請不要向 PCL 官方儲存庫或 PCL CE 儲存庫回饋 PCL V 的問題。

歡迎大家來用用看！

## 🔄 雲端更新與公告

- 啟動器會自動檢查本儲存庫的 [Releases](https://github.com/NS-Community/PCL-V/releases)，發現新版本時彈窗提示並支援一鍵下載更新。
- 更新日誌取自 Release 正文，公告同樣來自 GitHub Releases，因此發布 Release 即同步更新公告。
- 正式版使用非預發布 Release，預覽版（`Beta` 更新通道）使用標記為 Pre-release 的 Release。
- 發布 Windows 更新包時，請上傳 `.exe` 附件；多架構可分別在檔名中標註 `x64` / `arm64`。

## 💻 支援平台

### Windows

| 版本 | 架構 | 支援情況 | 環境要求 |
|---|---|---|---|
| Windows 11 24H2 (E) / 25H2 或以上 | x64、ARM64 | ✅ 完整支援 | .NET 10 Runtime（自包含 exe 無需額外安裝） |
| Windows 10 21H2 / 22H2 | x64、ARM64 | ✅ 完整支援 | .NET 10 Runtime（自包含 exe 無需額外安裝） |
| Windows Server 2022 (20348) 或以上 | x64、ARM64 | ✅ 完整支援 | .NET 10 Runtime（自包含 exe 無需額外安裝） |
| Windows 10 1607 (E) / 1809 (E) | x64 | ⚠️ 有限支援 | .NET 10 Runtime（自包含 exe 無需額外安裝） |
| 其他 Windows 11 / 10 / Windows Server、Windows 8.x、7 或更低版本 | / | ❌ 不支援 | / |

<small>`(E)` 指 Enterprise LTSC / ESU / Server 版本。</small>

<small>位於官方支援週期內的 Windows Insider Preview 版本通常一併受到完整支援，但部分功能有時可能無法正常運作。遇到問題可以嘗試提交 Issue。</small>

### Linux

| 發行版 | 架構 | 支援情況 | 環境要求 |
|---|---|---|---|
| 常見 glibc 桌面發行版<br>（Ubuntu 22.04 及以上、Fedora 43 及以上、Arch Linux 等） | x64 | ✅ 支援 | .NET 10 Runtime、X11、Wayland 實驗 |
| 同上 | ARM64 | ✅ 支援 | .NET 10 Runtime、X11 |
| 其他 glibc 桌面發行版 | x64、ARM64 | ⚠️ 有限支援 | 需要 glibc 2.27 及以上，並能使用 X11 桌面 |
| Alpine 等 musl 發行版 | x64、ARM64 | ❌ 不支援 | 目前產物尚未在 musl 環境驗證 |

<small>預設使用 X11。設定 `PCL_USE_WAYLAND=1` 可以嘗試原生 Wayland。如果初始化失敗，會自動回退到 X11。使用 Wayland 還需要安裝 `libwayland-client` 和 `libxkbcommon`。</small>

### macOS

| 版本 | 架構 | 支援情況 | 環境要求 |
|---|---|---|---|
| macOS 15 Sequoia 或以上 | Apple Silicon (ARM64)、Intel (x64) | ✅ 支援 | .NET 10 Runtime |
| macOS 12 Monterey ~ 14 Sonoma | Apple Silicon (ARM64)、Intel (x64) | ⚠️ 有限支援 | .NET 10 Runtime |
| macOS 11 Big Sur 或更低版本 | / | ❌ 不支援 | / |

<small>最新的 macOS Beta 版通常一併受到完整支援，但部分功能有時可能無法正常運作。遇到問題可以嘗試提交 Issue。</small>

**✅ 完整支援**：會盡量提供支援，但請先確保使用最新版本。

**⚠️ 有限支援**：這些平台通常可以執行，但無法保證所有功能正常。遇到問題時，社群會視情況協助。可能需要先升級到完整支援的平台才可以獲得進一步支援。

**❌ 不支援**：這些平台基本無法正常使用，甚至可能無法啟動。請升級系統後再執行 PCL V。

**註**：
- 社群只為最新版本的啟動器提供支援。
- 有些問題與系統環境有關。例如系統元件不完整時，仍需升級系統才能繼續獲得支援。
- 建議使用較新的作業系統，以獲得更好的體驗。
- 在不受支援的系統上仍可嘗試執行，但可能遇到更多問題。

## 🔒 授權條款

- `PCL.Launcher/` 和 `PCL.Launcher.Core/` 使用 [自訂授權條款](https://github.com/NS-Community/PCL-V/blob/main/PCL.Launcher.Core/LICENCE)
- `其餘所有目錄` 使用 [Apache License 2.0](https://github.com/NS-Community/PCL-V/blob/main/LICENSE)

## 🌟 統計資料

[![Star History Chart](https://api.star-history.com/svg?repos=NS-Community/PCL-V&type=Date)](https://www.star-history.com/#NS-Community/PCL-V&Date)

**此頁瀏覽量**（總計 / 今日）：[![Hits](https://hits.zkitefly.eu.org/?tag=https://github.com/NS-Community/PCL-V)](https://hits.zkitefly.eu.org/?tag=https://github.com/NS-Community/PCL-V&web=true)

## ❤️ 貢獻者

[![](https://contrib.rocks/image?repo=NS-Community/PCL-V)](https://github.com/NS-Community/PCL-V/graphs/contributors)
