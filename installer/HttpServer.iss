; Instalador de HttpServer (Inno Setup 6.3 o posterior). Lo compila build.ps1, que define Version, Runtime, Origen y Destino.

[Setup]
; AppId identifica la aplicación al actualizar: no debe cambiar entre versiones.
AppId={{6C0B7B0E-5D0B-4B0C-9C55-2F3B9A7E41D8}
AppName=HttpServer
AppVersion={#Version}
AppVerName=HttpServer v{#Version}
AppPublisher=FranciscoFdez05
AppPublisherURL=https://github.com/FranciscoFdez05
AppSupportURL=https://github.com/FranciscoFdez05/HttpSever/issues
AppUpdatesURL=https://github.com/FranciscoFdez05/HttpSever/releases
AppCopyright=© 2026 FranciscoFdez05
VersionInfoVersion={#Version}
VersionInfoDescription=Instalador de HttpServer
DefaultDirName={autopf}\HttpServer
DisableProgramGroupPage=yes
; Por defecto se instala solo para el usuario actual, sin pedir permisos de administrador.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog commandline
#if Runtime == "win-arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#elif Runtime == "win-x86"
; Solo Windows de 32 bits: así no puede quedar instalada junto a la versión de 64 bits.
ArchitecturesAllowed=x86os
#else
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#endif
MinVersion=10.0
LicenseFile=..\LICENSE.txt
SetupIconFile=..\Assets\logo.ico
UninstallDisplayIcon={app}\HttpServer.exe
WizardStyle=modern
Compression=lzma2/max
SolidCompression=yes
OutputDir={#Destino}
OutputBaseFilename=HttpServer-v{#Version}-{#Runtime}-setup

[Languages]
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Origen}\HttpServer.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\HttpServer"; Filename: "{app}\HttpServer.exe"
Name: "{autodesktop}\HttpServer"; Filename: "{app}\HttpServer.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\HttpServer.exe"; Description: "{cm:LaunchProgram,HttpServer}"; Flags: nowait postinstall skipifsilent
