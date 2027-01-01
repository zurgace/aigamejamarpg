; Per-user Windows installer for the friend playtest build.
; CI passes BuildDir, OutputDir, MyAppVersion, and optionally SetupIconFile.
;
; Compile locally (Windows, Inno Setup 6):
;   ISCC.exe /DBuildDir="C:\path\to\build" /DOutputDir="C:\path\to\out" installer\setup.iss

#ifndef MyAppName
  #define MyAppName "AI Game Jam ARPG"
#endif
#ifndef MyAppExeName
  #define MyAppExeName "AI Game Jam ARPG.exe"
#endif
#ifndef MyAppPublisher
  #define MyAppPublisher "Green Hills"
#endif
#ifndef MyAppVersion
  #define MyAppVersion "0.1.0"
#endif
#ifndef BuildDir
  #define BuildDir "..\build\StandaloneWindows64"
#endif
#ifndef OutputDir
  #define OutputDir "..\dist"
#endif
#ifndef OutputBaseFilename
  #define OutputBaseFilename "AI Game Jam ARPG-Setup"
#endif

[Setup]
AppId={{8F3C2A91-6B47-4E1D-9C58-2A7E4D0B91F3}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
DisableWelcomePage=yes
DisableDirPage=yes
DisableReadyPage=yes
DisableFinishedPage=no
PrivilegesRequired=lowest
OutputDir={#OutputDir}
OutputBaseFilename={#OutputBaseFilename}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayName={#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes
RestartIfNeededByRun=no
DirExistsWarning=no
UsedUserAreasWarning=no
AllowNoIcons=yes
#ifdef SetupIconFile
SetupIconFile={#SetupIconFile}
#endif

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
; Every file Unity produced, including UnityCrashHandler64.exe and *_Data.
Source: "{#BuildDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{autoprograms}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}"
