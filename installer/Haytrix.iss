; Built by Scripts\build.ps1, which passes AppVersion and SourceDir.
#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\.build\release"
#endif

[Setup]
AppId={{6B0E4D0B-5C1B-4B6C-9C0E-2F6D6A1E7A35}
AppName=Haytrix Screen Saver
AppVersion={#AppVersion}
AppPublisher=Petr Tim
AppPublisherURL=https://github.com/PeterTim/Haytrix
DefaultDirName={autopf}\Haytrix
DisableDirPage=yes
DisableProgramGroupPage=yes
LicenseFile=..\LICENSE
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir={#SourceDir}
OutputBaseFilename=Haytrix-{#AppVersion}-setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Files]
; Windows lists only the screensavers that are in its system folder.
Source: "{#SourceDir}\Haytrix.scr"; DestDir: "{sys}"; Flags: ignoreversion

[Run]
Filename: "{sys}\rundll32.exe"; Parameters: "desk.cpl,InstallScreenSaver {sys}\Haytrix.scr"; \
  Description: "Select Haytrix as the screen saver"; Flags: postinstall nowait skipifsilent runasoriginaluser

[UninstallDelete]
Type: filesandordirs; Name: "{%TEMP}\HaytrixWebView2"

[Code]
const
  WebView2Key = 'Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}';

function HasVersion(RootKey: Integer; Key: String): Boolean;
var
  Version: String;
begin
  Result := RegQueryStringValue(RootKey, Key, 'pv', Version) and (Version <> '') and (Version <> '0.0.0.0');
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not (HasVersion(HKLM32, 'SOFTWARE\' + WebView2Key) or HasVersion(HKCU, 'Software\' + WebView2Key)) then
    SuppressibleMsgBox('Haytrix needs the Microsoft Edge WebView2 Runtime, which was not found on this computer.' + #13#10#13#10 +
      'Setup will continue. Install the runtime from:' + #13#10 +
      'https://developer.microsoft.com/microsoft-edge/webview2/', mbInformation, MB_OK, IDOK);
end;
