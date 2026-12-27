$ErrorActionPreference='Stop'
$dist=Join-Path (Split-Path $PSScriptRoot -Parent) 'dist'
$root=Join-Path $dist ('Matrix QA '+[guid]::NewGuid().ToString('N').Substring(0,6))
$e=[Microsoft.Win32.Registry]::CurrentUser.OpenSubKey('Environment',$true)
$path=$e.GetValue('Path',$null,'DoNotExpandEnvironmentNames')
$kind=if($null -ne $path){$e.GetValueKind('Path')}
$prior=$e.GetValue('RTLVIMPath')
$key='Software\Classes\*\shell\RTLVIM'
$backup=Join-Path $env:TEMP ('rtl-menu-'+[guid]::NewGuid()+'.reg')
$hasMenu=$null -ne [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($key)
if($hasMenu){reg.exe export "HKCU\$key" $backup /y; if($LASTEXITCODE){throw 'Registry backup failed'}}
try {
  $p=Start-Process (Join-Path $dist 'RTLVIM-Setup-x64.exe') -ArgumentList ('--install "'+$root+'"') -Wait -PassThru -WindowStyle Hidden
  if($p.ExitCode){throw 'Install failed'}
  $command=[Microsoft.Win32.Registry]::CurrentUser.OpenSubKey("$key\command").GetValue('')
  $env:RTLROOT=$root.Replace('\','/')
  $env:VIMRUNTIME='D:\E_file\Vim\vim81'
  $env:VIMINIT='set compatible'
  $report=@("Installed: $root","Registered shell verb: $command")
  foreach($ext in 'v','sv'){
    $file=Join-Path $root "sample.$ext"
    Set-Content $file 'module sample(input clk, output done);','assign done = clk;','endmodule'
    foreach($entry in 'direct','shell-verb'){
      $env:RTLEXT=$ext
      $env:RTLOUT="$root\$entry-$ext.txt"
      $launch=Join-Path $root 'vim92\RTLVIM.exe'
      if($entry -eq 'shell-verb'){
        if($command -notmatch '^"([^"]+)" -- "%1"$'){throw 'Unexpected shell verb'}
        $launch=$Matches[1]
      }
      $argsForLaunch='-N -i NONE -n -es --cmd "set noconfirm" -S "'+(Join-Path $PSScriptRoot 'Matrix.vim')+'" -- "'+$file+'"'
      Start-Process $launch -ArgumentList $argsForLaunch
      for($i=0;$i -lt 60 -and !(Test-Path $env:RTLOUT);$i++){Start-Sleep -Milliseconds 250}
      $report+=@("[$entry .$ext]") + (Get-Content $env:RTLOUT)
    }
  }
  $env:VIMRUNTIME=Join-Path $root 'vim92'
  $proof=Join-Path $root 'help-proof.txt'
  & "$root\Start-Vim.cmd" -i NONE -n -es -c 'help rtlvim' -c "call writefile([expand('%:t'),string(line('$')),v:errmsg,getline('.')], '$($proof.Replace('\','/'))')" -c 'qa!'
  $help=Get-Content $proof
  if($help[0] -ne 'rtlvim.txt' -or [int]$help[1] -lt 1000 -or $help[2] -or $help[3] -notmatch '^\*rtlvim\*'){throw 'Help failed'}
  Set-Content "$root\user-project.v" 'module preserve; endmodule'
  Add-Content "$root\_vimrc" '" customized'
  New-Item -ItemType Directory "$root\vim92-backup-test" | Out-Null
  Set-Content "$root\vim92-backup-test\keep.txt" 'backup'
  $u=Start-Process "$root\Uninstall-RTLVIM.exe" -ArgumentList '--confirmed' -Wait -PassThru -WindowStyle Hidden
  if($u.ExitCode -or (Test-Path "$root\vim92\vim.exe") -or !(Test-Path "$root\user-project.v") -or !(Test-Path "$root\vim92-backup-test\keep.txt") -or !(Test-Path "$root\_vimrc")){throw 'Uninstall check failed'}
  if([Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($key) -or $e.GetValue('RTLVIMPath')){throw 'Registration cleanup failed'}
  $report += 'PASS full manual opens through :help rtlvim','PASS uninstall removed package and registration while preserving project, modified config and backup'
  $report | Set-Content (Join-Path $dist 'RTLVIM-端到端验证.txt')
  $report | Select-String '^\[|^FAIL'
} finally {
  if($null -eq $path){$e.DeleteValue('Path',$false)}else{$e.SetValue('Path',$path,$kind)}
  if($null -eq $prior){$e.DeleteValue('RTLVIMPath',$false)}else{$e.SetValue('RTLVIMPath',$prior)}
  [Microsoft.Win32.Registry]::CurrentUser.DeleteSubKeyTree($key,$false)
  if($hasMenu){reg.exe import $backup}
  $e.Dispose()
}


