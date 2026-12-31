; Instalador de HttpServer (Inno Setup 6.3 o posterior). Lo compila build.ps1, que define Version, Runtime, Origen y Destino.

[Setup]
; AppId identifica la aplicación al actualizar: no debe cambiar entre versiones.
AppId={{6C0B7B0E-5D0B-4B0C-9C55-2F3B9A7E41D8}
AppName=HttpServer
AppVersion={#Version}
AppVerName=HttpServer {#Version}
AppPublisher=FranciscoFdez05
AppPublisherURL=https://github.com/FranciscoFdez05
AppSupportURL=https://github.com/FranciscoFdez05/HttpSever/issues
AppUpdatesURL=https://github.com/FranciscoFdez05/HttpSever/releases
AppCopyright=© 2026 FranciscoFdez05
VersionInfoVersion={#Version}
VersionInfoDescription=Instalador de HttpServer
DefaultDirName={autopf}\HttpServer
DisableProgramGroupPage=yes
; Para que el Explorador muestre la opción del menú sin reiniciar.
ChangesAssociations=yes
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
OutputBaseFilename=HttpServer-{#Version}-{#Runtime}-setup

[Languages]
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "menuexplorador"; Description: "{cm:MenuExplorador}"; GroupDescription: "{cm:Integracion}"

[CustomMessages]
es.Integracion=Explorador de archivos:
en.Integracion=File Explorer:
es.MenuExplorador=Añadir «Compartir con HttpServer» al menú del botón derecho
en.MenuExplorador=Add "Share with HttpServer" to the right-click menu
es.Compartir=Compartir con HttpServer
en.Compartir=Share with HttpServer

[Registry]
; Al actualizar sin marcar la opción, se quita lo que añadió la versión anterior.
Root: HKA; Subkey: "Software\Classes\*\shell\HttpServer"; Flags: deletekey dontcreatekey; Tasks: not menuexplorador
Root: HKA; Subkey: "Software\Classes\*\shell\HttpServer"; ValueType: string; ValueData: "{cm:Compartir}"; Flags: uninsdeletekey; Tasks: menuexplorador
Root: HKA; Subkey: "Software\Classes\*\shell\HttpServer"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\HttpServer.exe"; Tasks: menuexplorador
Root: HKA; Subkey: "Software\Classes\*\shell\HttpServer\command"; ValueType: string; ValueData: """{app}\HttpServer.exe"" ""%1"""; Tasks: menuexplorador
Root: HKA; Subkey: "Software\Classes\Directory\shell\HttpServer"; Flags: deletekey dontcreatekey; Tasks: not menuexplorador
Root: HKA; Subkey: "Software\Classes\Directory\shell\HttpServer"; ValueType: string; ValueData: "{cm:Compartir}"; Flags: uninsdeletekey; Tasks: menuexplorador
Root: HKA; Subkey: "Software\Classes\Directory\shell\HttpServer"; ValueType: string; ValueName: "Icon"; ValueData: "{app}\HttpServer.exe"; Tasks: menuexplorador
Root: HKA; Subkey: "Software\Classes\Directory\shell\HttpServer\command"; ValueType: string; ValueData: """{app}\HttpServer.exe"" ""%1"""; Tasks: menuexplorador

[Files]
Source: "{#Origen}\HttpServer.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\HttpServer"; Filename: "{app}\HttpServer.exe"
Name: "{autodesktop}\HttpServer"; Filename: "{app}\HttpServer.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\HttpServer.exe"; Description: "{cm:LaunchProgram,HttpServer}"; Flags: nowait postinstall skipifsilent
; La aplicación pasa /REINICIAR=1 al actualizarse sola; así una instalación silenciosa normal no la abre.
Filename: "{app}\HttpServer.exe"; Flags: nowait runasoriginaluser skipifnotsilent; Check: Reiniciar

[Code]
function Reiniciar: Boolean;
begin
  Result := ExpandConstant('{param:REINICIAR|0}') = '1';
end;
