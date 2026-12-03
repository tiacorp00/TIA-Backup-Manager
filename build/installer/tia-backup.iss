; TIA Backup - Windows installer (Inno Setup 6)
; Staging: ..\dist\portable
; build-release.ps1 copies setup into ..\..\releases\setup\

#define MyAppName "TIA Backup"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "TIA Corporation Global Technology Systems"
#define MyAppExeName "TIA Backup.exe"

[Setup]
AppId={{8F2C1A90-4B7E-4D11-9C33-1E6A0B9D2F44}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppCopyright=Copyright © 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich
DefaultDirName={localappdata}\Programs\TIA Backup
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename=TIA Backup Setup
SetupIconFile=..\dist\portable\branding\app.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64compatible
ArchitecturesAllowed=x64compatible
CloseApplications=force
RestartApplications=no
VersionInfoVersion={#MyAppVersion}.0
VersionInfoCompany=TIA Corporation Global Technology Systems
VersionInfoCopyright=Copyright © 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich
VersionInfoProductName=TIA Backup
VersionInfoProductVersion={#MyAppVersion}
VersionInfoDescription=TIA Backup - local folder backup utility

[Languages]
; Full privacy policy (same text as in the app), language-matched.
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"; LicenseFile: "..\dist\portable\legal\privacy_policy.txt"
Name: "english"; MessagesFile: "compiler:Default.isl"; LicenseFile: "..\dist\portable\legal\privacy_policy.en.txt"

[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительно:"; Flags: checkedonce

; data\ не входит в установщик. При обновлении правила сохраняются.
[Dirs]
Name: "{app}\data"; Flags: uninsneveruninstall

[Files]
Source: "..\dist\portable\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\branding\app.ico"
Name: "{group}\Удалить {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\branding\app.ico"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Запустить {#MyAppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}\data\tmp"
