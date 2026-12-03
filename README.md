# TIA Backup

<p align="center">
  <img src="docs/icon.png" alt="TIA Backup icon" width="128" height="128">
</p>

Local backup program for Windows. You set folder-to-folder (or folder-to-drive) rules, and TIA Backup copies them on a schedule, after Windows starts, or before shutdown. It can run in the system tray and start with Windows.

This repository publishes the ready-to-use builds. Source code is not included.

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

Get version **1.0.0** from the [Releases](https://github.com/tiacorp00/TIA-Backup-Manager/releases/tag/v1.0.0) page:

| File | What it is |
| --- | --- |
| `TIA-Backup-Setup.exe` | Installer. Adds a desktop shortcut. |
| `TIA-Backup-portable.zip` | Portable build. Unpack anywhere and run `TIA Backup.exe`. |

The `data` folder (your rules and settings) is kept when you update the installed copy. If you uninstall with the installer, `data` may also be left in place so rules are not lost; delete it yourself if you want it gone.

### Windows SmartScreen

The executable files are not Authenticode-signed. Windows SmartScreen may show a warning about an unknown publisher. That does not mean the file is a virus; it is a common warning for unsigned software. If you downloaded the build from this GitHub repository, choose **More info** and **Run anyway** only if you trust this source.

## Privacy

TIA Backup is a local program. It does not send your files, backup rules, or logs to TIA Corporation servers. Settings and `backup.log` stay in the `data` folder on your computer.

The full policy is in the app (**Settings → Privacy policy**) and in `legal\privacy_policy.en.txt` (English) or `legal\privacy_policy.txt` (Russian) next to the program in the portable package.

## License

This project is licensed under the [MIT License](LICENSE). You are free to use, copy, modify, and distribute it, including for commercial purposes, subject to the license terms.

Copyright © 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich
