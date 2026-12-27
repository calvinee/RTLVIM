param([Parameter(Mandatory)][string]$VimRuntime)
$ErrorActionPreference = 'Stop'
$dist = Join-Path (Split-Path $PSScriptRoot -Parent) 'dist'
$null = New-Item -ItemType Directory -Force $dist
$build = Join-Path ([IO.Path]::GetTempPath()) ('vim92-setup-' + [guid]::NewGuid().ToString('N'))
$payload = Join-Path $build 'payload'
$null = New-Item -ItemType Directory -Force $payload
try {
    robocopy $VimRuntime (Join-Path $payload 'vim92') /E /XJ /XD .git /XF uninstall.exe uninstall-gui.exe install.exe /NFL /NDL /NJH /NJS /NP
    if ($LASTEXITCODE -ge 8) { throw "Copy failed: $LASTEXITCODE" }
    Copy-Item (Join-Path (Split-Path $PSScriptRoot -Parent) 'config/vimrc') (Join-Path $payload 'vim92/user/vimrc') -Force
    & (Join-Path $PSScriptRoot 'Normalize-Templates.ps1') (Join-Path $payload 'vim92')
    Set-Content (Join-Path $payload '_vimrc') "execute 'source ' . fnameescape(`$VIMRUNTIME . '/user/vimrc')" -Encoding ascii
    Copy-Item (Join-Path $payload '_vimrc') (Join-Path $payload 'vimrc')
    foreach ($app in @('Vim','gVim')) {
        Set-Content (Join-Path $payload "Start-$app.cmd") @(
            '@echo off'
            'setlocal'
            'set "VIM=%~dp0"'
            'set "VIMRUNTIME=%~dp0vim92"'
            ('"%~dp0vim92\' + $app.ToLowerInvariant() + '.exe" -u "%~dp0_vimrc" %*')
        ) -Encoding ascii
    }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = Join-Path $build 'payload.zip'
    $stub = Join-Path $build 'setup.exe'
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    $launcher = Join-Path $payload 'vim92\RTLVIM.exe'
    & $compiler /nologo /target:winexe /platform:x64 "/out:$launcher" /r:System.Windows.Forms.dll (Join-Path $PSScriptRoot 'Launch.cs')
    if ($LASTEXITCODE) { throw 'Launcher compilation failed' }
    $doc = Join-Path $payload 'vim92\user\doc'
    $null = New-Item -ItemType Directory -Force $doc
    $manual = Join-Path (Split-Path $PSScriptRoot -Parent) 'manual'
    Copy-Item (Join-Path $manual 'Vim92功能与定制手册.md') (Join-Path $doc 'RTLVIM-manual.md')
    $guide = Get-Content (Join-Path $doc 'RTLVIM-manual.md') -Raw -Encoding utf8
    [IO.File]::WriteAllText((Join-Path $doc 'rtlvim.txt'), "*rtlvim.txt*  RTLVIM 使用与定制手册`n`n*rtlvim*  完整使用说明`n`n"+$guide,[Text.UTF8Encoding]::new($false))
    $tagPath = Join-Path $doc 'tags'
    Add-Content -LiteralPath $tagPath -Value "rtlvim`trtlvim.txt`t3"
    [IO.File]::AppendAllText((Join-Path $payload 'vim92/user/vimrc'), "`n" + 'let g:help_example_languages = {"vim": "vim"}' + "`n")
    $pluginDir = Join-Path $payload 'vim92\user\plugin'
    Set-Content (Join-Path $pluginDir 'rtlvim-help.vim') "amenu Help.RTLVIM\ User\ Manual :help rtlvim<CR>" -Encoding ascii
    $uninstall = Join-Path $payload 'Uninstall-RTLVIM.exe'
    & $compiler /nologo /target:winexe /platform:x64 "/out:$uninstall" /r:System.Windows.Forms.dll (Join-Path $PSScriptRoot 'Uninstall.cs')
    if ($LASTEXITCODE) { throw 'Uninstaller compilation failed' }
    $manifest = Get-ChildItem -LiteralPath $payload -Recurse -File | Where-Object FullName -ne $uninstall | ForEach-Object {
        (Get-FileHash -LiteralPath $_.FullName).Hash + "`t" + $_.FullName.Substring($payload.Length+1)
    }
    $manifest | Set-Content (Join-Path $payload 'RTLVIM-files.tsv') -Encoding utf8
    [IO.Compression.ZipFile]::CreateFromDirectory($payload,$zip)
    & $compiler /nologo /target:winexe /platform:x64 "/out:$stub" /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll (Join-Path $PSScriptRoot 'Setup.cs') (Join-Path $PSScriptRoot 'SetupWindow.cs')
    if ($LASTEXITCODE) { throw 'Installer compilation failed' }
    $output = Join-Path $dist 'RTLVIM-Setup-x64.exe'
    $stream = [IO.File]::Create($output)
    try {
        foreach ($part in @($stub,$zip)) {
            $inputFile = [IO.File]::OpenRead($part)
            try { $inputFile.CopyTo($stream) } finally { $inputFile.Dispose() }
        }
        $length = [BitConverter]::GetBytes([long](Get-Item $zip).Length)
        $stream.Write($length,0,$length.Length)
    } finally { $stream.Dispose() }
    Get-FileHash $output
} finally {
    if ((Resolve-Path -LiteralPath $build).Path -eq $build) { Remove-Item -LiteralPath $build -Recurse -Force }
}







