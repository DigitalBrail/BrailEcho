#define AppName "Brail Echo"
#define AppPublisher "BrailStudio"
#define AppExeName "BrailEcho.exe"
#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\\artifacts\\BrailEcho-win-x64"
#endif

[Setup]
AppId={{7E2F9D4A-8D7B-4D88-9C3B-6D8F2B9C1A40}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\\Programs\\Brail Echo
DefaultGroupName=Brail Echo
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
OutputDir=..\\artifacts
OutputBaseFilename=BrailEcho-Setup-x64
SetupIconFile=..\\assets\\Brail-Echo-Icon.ico
UninstallDisplayIcon={app}\\{#AppExeName}
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
Uninstallable=yes
VersionInfoCompany={#AppPublisher}
VersionInfoDescription=Brail Echo Windows installer
VersionInfoProductName=Brail Echo
VersionInfoProductVersion={#AppVersion}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "{#SourceDir}\\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Dirs]
Name: "{code:GetDataDir}"; Flags: uninsneveruninstall
Name: "{code:GetDataDir}\\plugins"; Flags: uninsneveruninstall
Name: "{code:GetDataDir}\\cache"; Flags: uninsneveruninstall
Name: "{code:GetDataDir}\\logs"; Flags: uninsneveruninstall

[Registry]
Root: HKCU; Subkey: "Software\\BrailStudio\\BrailEcho"; ValueType: string; ValueName: "DataDirectory"; ValueData: "{code:GetDataDir}"; Flags: uninsdeletevalue

[Icons]
Name: "{autoprograms}\\Brail Echo"; Filename: "{app}\\{#AppExeName}"; WorkingDir: "{app}"
Name: "{autodesktop}\\Brail Echo"; Filename: "{app}\\{#AppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\\{#AppExeName}"; Description: "Launch Brail Echo"; Flags: postinstall nowait skipifsilent

[Code]
var
  DataPage: TInputDirWizardPage;
  SelectedDataDir: string;

function DefaultDataDir: string;
begin
  Result := ExpandConstant('{localappdata}') + '\\BrailStudio\\BrailEcho';
end;

function GetDataDir(Param: string): string;
begin
  if SelectedDataDir <> '' then
    Result := SelectedDataDir
  else
    Result := DefaultDataDir;
end;

procedure InitializeWizard;
begin
  DataPage := CreateInputDirPage(wpSelectDir,
    'Choose Brail Echo data location',
    'Select where Brail Echo stores its settings and user data.',
    'This location contains encrypted API keys, chat history, workflows, plugin files, caches and logs. Keep it on this PC and backed up.',
    False, '');
  DataPage.Add('Application data folder:');
  DataPage.Values[0] := DefaultDataDir;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if CurPageID = DataPage.ID then
  begin
    SelectedDataDir := Trim(DataPage.Values[0]);
    if SelectedDataDir = '' then
    begin
      MsgBox('Choose a folder for Brail Echo data.', mbError, MB_OK);
      Result := False;
    end;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    ForceDirectories(SelectedDataDir);
    ForceDirectories(SelectedDataDir + '\\plugins');
    ForceDirectories(SelectedDataDir + '\\cache');
    ForceDirectories(SelectedDataDir + '\\logs');
  end;
end;

function InitializeUninstall: Boolean;
var
  DataDir: string;
begin
  Result := True;
  DataDir := '';
  if RegQueryStringValue(HKEY_CURRENT_USER, 'Software\\BrailStudio\\BrailEcho', 'DataDirectory', DataDir) then
  begin
    if MsgBox('Keep Brail Echo data?'+#13#10+#13#10+
      'Choose Yes to preserve settings, API keys, chat history, workflows and plugin data.'+#13#10+
      'Choose No to permanently delete this data folder: '+DataDir,
      mbConfirmation, MB_YESNO or MB_DEFBUTTON1) = IDNO then
    begin
      if DirExists(DataDir) then
        DelTree(DataDir, True, True, True);
    end;
  end;
  RegDeleteKeyIncludingSubkeys(HKEY_CURRENT_USER, 'Software\\BrailStudio\\BrailEcho');
end;
