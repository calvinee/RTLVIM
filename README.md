# RTLVIM
RTLVIM is a Windows Vim 9.2 toolkit for FPGA and digital logic development. It offers Verilog/SystemVerilog highlighting, auto-indent, instance generation, code alignment, a file tree, and Universal Ctags navigation, plus offline setup, Explorer right-click integration, a Chinese guide, and an uninstaller that preserves user files and backups.

## Layout

The layout follows the separation used in FPGA reference projects: configuration, build scripts, and verification fixtures. RTLVIM is an independent project.

- `config/` — RTLVIM editor settings.
- `installer/` — Windows launcher, installer, uninstaller, and scripted smoke test.
- `manual/` — Chinese user guide bundled into Vim help.

## Build and verify

Use Windows x64 and a prepared Vim 9.2 runtime containing the RTLVIM plugins and Universal Ctags under its `user` directory. Pass its path explicitly. The build copies the input runtime and stages the package in a temporary directory.

```powershell
.\installer\Build.ps1 -VimRuntime 'C:\path\to\vim92'
.\installer\Test-Matrix.ps1
```

The smoke test installs into a fresh folder and checks Verilog and SystemVerilog through the launcher and registered shell command. It also checks built-in help and preservation of user files during uninstall. The result is written under `dist`.

Open `:help rtlvim` after installation. Close running RTLVIM windows before upgrading or uninstalling.

Vim, Universal Ctags, and bundled plugins retain their own upstream notices and licenses.
