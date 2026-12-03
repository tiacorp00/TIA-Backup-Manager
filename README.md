# TIA Backup

<p align="center">
  <img src="docs/icon.png" alt="TIA Backup icon" width="128" height="128">
</p>

<p align="center">
  <a href="https://github.com/tiacorp00/TIA-Backup-Manager/releases/latest"><img src="https://img.shields.io/badge/DOWNLOAD-TIA%20Backup%20v1.0.0-2ea44f?style=for-the-badge&logo=windows" alt="Download TIA Backup v1.0.0"></a>
</p>

<p align="center">
  <a href="https://github.com/tiacorp00/TIA-Backup-Manager/releases/latest/download/TIA-Backup-Setup.exe">Installer (TIA-Backup-Setup.exe)</a>
  ·
  <a href="https://github.com/tiacorp00/TIA-Backup-Manager/releases/latest/download/TIA-Backup-portable.zip">Portable zip (TIA-Backup-portable.zip)</a>
</p>

Local backup program for Windows. You set folder-to-folder (or folder-to-drive) rules, and TIA Backup copies them on a schedule, after Windows starts, or before shutdown. It can run in the system tray and start with Windows.

Ready-to-use builds are on the [Releases](https://github.com/tiacorp00/TIA-Backup-Manager/releases/latest) page. You can also build from source (see below).

## Features

- Backup rules with a name, source folder, destination folder or drive, and schedule
- Copying with standard Windows tools (including robocopy) or built-in file copy
- Run after Windows startup, or attempt a copy before shutdown, for rules you enable
- System tray mode
- Start with Windows (current-user autostart)
- Notification when a backup finishes
- Settings, rules, and a local operation log stay in a `data` folder on your computer
- No internet connection is required for normal use
- No ads and no third-party analytics

## Screenshots

![Adding a backup rule: source, destination, and when to copy](docs/screenshots/add-backup-rule.png)

Adding a backup rule: source, destination, and when to copy.

![The rules list, with last-run status](docs/screenshots/backup-rules.png)

The rules list, with last-run status.

![The operation log](docs/screenshots/operation-log.png)

The operation log.

## Download

Get the latest version from the [Releases](https://github.com/tiacorp00/TIA-Backup-Manager/releases/latest) page, or use these links:

| File | What it is |
| --- | --- |
| [TIA-Backup-Setup.exe](https://github.com/tiacorp00/TIA-Backup-Manager/releases/latest/download/TIA-Backup-Setup.exe) | Installer. Adds a desktop shortcut. |
| [TIA-Backup-portable.zip](https://github.com/tiacorp00/TIA-Backup-Manager/releases/latest/download/TIA-Backup-portable.zip) | Portable build. Unpack anywhere and run `TIA Backup.exe`. |

The `data` folder (your rules and settings) is kept when you update the installed copy. If you uninstall with the installer, `data` may also be left in place so rules are not lost; delete it yourself if you want it gone.

### Windows SmartScreen

The executable files are not Authenticode-signed. Windows SmartScreen may show a warning about an unknown publisher. That does not mean the file is a virus; it is a common warning for unsigned software. If you downloaded the build from this GitHub repository, choose **More info** and **Run anyway** only if you trust this source.

## Build from source

### Requirements

- Windows
- .NET Framework 4.x (the scripts call `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`)
- [Inno Setup 6](https://jrsoftware.org/isinfo.php) to build the installer (optional). Default path: `C:\Program Files (x86)\Inno Setup 6\ISCC.exe`

### Layout

- `app/` — `version.json`, license, branding, and privacy policy files. The compiled `TIA Backup.exe` is written here.
- `build/` — build scripts, the Inno Setup script, and C# source under `build/tools/app/`.
- `releases/` — portable zip and installer created by the release script.

Set the version in `app/version.json` before a release build.

### Commands

From the `build` folder:

- App only: run `build-app.bat` (or `build-app.ps1`). Writes `app\TIA Backup.exe`.
- Portable zip and installer: run `build-release.bat` (or `build-release.ps1`). Output goes to `releases\portable\` and `releases\setup\`. If Inno Setup is not installed, the portable zip is still created.

## Privacy

TIA Backup is a local program. It does not send your files, backup rules, or logs to TIA Corporation servers. Settings and `backup.log` stay in the `data` folder on your computer (that folder is not part of this repository).

The full policy is in the app (**Settings → Privacy policy**) and in `app/legal/privacy_policy.en.txt` (English) or `app/legal/privacy_policy.txt` (Russian). The same files ship next to the program in the portable package.

## License

This project is licensed under the [MIT License (with Attribution requirement)](LICENSE). You are free to use, copy, modify, and distribute it, including for commercial purposes, subject to the license terms.

Anyone who uses the code or the program, in whole or in part, must give visible credit:

> TIA Backup by TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich — https://github.com/tiacorp00/TIA-Backup-Manager

The credit must appear in the documentation, the About/credits screen, or the project README, and must be reasonably visible to end users. See the [LICENSE](LICENSE) file for the full terms.

Copyright © 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich
