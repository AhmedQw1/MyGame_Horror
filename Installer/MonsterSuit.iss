; The installer of Monster Suit, for Inno Setup 6.7 or newer.
; Do not open this one by hand: "Make installer.bat" finds the newest game in Builds and fills in the names below.
; Settings and progress are saved outside of the game folder (AppData\LocalLow\AhmedQw1\Monster Suit), so nothing in here ever touches them.

#ifndef Version
  #error Use "Make installer.bat"
#endif

[Setup]
; Never change this number: Windows recognizes the older version by it.
AppId={{6B0E2C52-0E6A-4C5B-9C0B-7E4A1D5F3A90}
AppName=Monster Suit
AppVersion={#Version}
AppVerName=Monster Suit {#Version}
AppPublisher=AhmedQw1
VersionInfoVersion={#Version}
VersionInfoProductName=Monster Suit
VersionInfoDescription=Monster Suit Setup
; Only for the person who installs it, so nobody needs an administrator.
PrivilegesRequired=lowest
DefaultDirName={autopf}\Monster Suit
DisableProgramGroupPage=yes
DisableDirPage=no
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
SetupIconFile=MonsterSuit.ico
UninstallDisplayIcon={app}\MonsterSuit.exe
UninstallDisplayName=Monster Suit
WizardStyle=modern dark
; A running game is closed before its files are replaced.
CloseApplications=yes
RestartApplications=no
; Windows remembers icons by path. This makes it look again, so an update with a new icon shows it at once.
ChangesAssociations=yes
Compression=lzma2/max
LZMADictionarySize=65536
LZMANumBlockThreads=4
LZMAUseSeparateProcess=yes
SolidCompression=yes
OutputDir={#Out}
OutputBaseFilename=MonsterSuitSetup-{#Version}

[Tasks]
Name: "desktop"; Description: "Put a shortcut on the desktop"

[InstallDelete]
; What an older version left behind would only take up space.
Type: filesandordirs; Name: "{app}\MonsterSuit_Data"
Type: filesandordirs; Name: "{app}\MonoBleedingEdge"
Type: filesandordirs; Name: "{app}\D3D12"

[Files]
Source: "{#Game}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*DoNotShip*,*DontShip*,*BackUpThisFolder*,*.pdb,*.log"

[Icons]
Name: "{autoprograms}\Monster Suit"; Filename: "{app}\MonsterSuit.exe"; WorkingDir: "{app}"
Name: "{autodesktop}\Monster Suit"; Filename: "{app}\MonsterSuit.exe"; WorkingDir: "{app}"; Tasks: desktop

[Run]
Filename: "{app}\MonsterSuit.exe"; Description: "Start Monster Suit"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent

[Code]
{ The game can tell Windows to open monstersuit:// invitations with it (a switch in its settings). That entry goes too, but only if it belongs to this copy. }
procedure CurUninstallStepChanged(Step: TUninstallStep);
var
  Command: String;
begin
  if (Step = usPostUninstall) and RegQueryStringValue(HKEY_CURRENT_USER, 'Software\Classes\monstersuit\shell\open\command', '', Command) then
    if Pos(Lowercase(ExpandConstant('{app}\')), Lowercase(Command)) > 0 then
      RegDeleteKeyIncludingSubkeys(HKEY_CURRENT_USER, 'Software\Classes\monstersuit');
end;
