using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Linq;

static class Setup
{
    [STAThread]
    static int Main(string[] args)
    {
        bool silent = args.Length == 2 && args[0] == "--install";
        try
        {
            if (silent) { InstallTarget(args[1], value => {}); return 0; }
            if (args.Length == 2 && args[0] == "--register")
            {
                string folder = Path.GetFullPath(args[1]);
                RegisterUser(folder);
                string globalConfig = Path.Combine(folder, "vimrc");
                if (!File.Exists(globalConfig)) File.Copy(Path.Combine(folder, "_vimrc"), globalConfig);
                MessageBox.Show("RTLVIM registered for this Windows account.", "RTLVIM");
                return 0;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var window = new SetupWindow(InstallTarget))
            {
                Application.Run(window);
                return window.Result;
            }
        }
        catch (Exception error)
        {
            if (silent) File.WriteAllText(Path.Combine(Path.GetTempPath(), "vim92-setup-error.txt"), error.ToString());
            else MessageBox.Show(error.Message, "Vim 9.2 setup");
            return 1;
        }
    }

    static string InstallTarget(string target, Action<int> progress)
    {
        if (String.IsNullOrWhiteSpace(target)) throw new IOException("Choose an installation folder.");
        string folder = Path.GetFullPath(target).TrimEnd('\\');
        if (folder == Path.GetPathRoot(folder + "\\").TrimEnd('\\')) throw new IOException("Choose a folder below the drive root.");
        if (Overlaps(folder, @"D:\E_file\Vim\vim81")) throw new IOException("The Vim 8.1 installation is protected.");
        for (var dir = new DirectoryInfo(folder); dir != null; dir = dir.Parent)
            if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Choose a folder without junctions or symbolic links.");
        Directory.CreateDirectory(folder);
        string backup = Install(folder, progress);
        RegisterUser(folder);
        return backup;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern IntPtr SendMessageTimeout(IntPtr window, uint message, IntPtr wParam,
        string lParam, uint flags, uint timeout, out IntPtr result);

    static void RegisterUser(string folder)
    {
        string runtime = Path.Combine(folder, "vim92");
        string gui = Path.Combine(runtime, "gvim.exe");
        string config = Path.Combine(folder, "_vimrc");
        if (!File.Exists(gui) || !File.Exists(config))
            throw new IOException("Select the RTLVIM installation folder.");
        using (var menu = Registry.CurrentUser.CreateSubKey(@"Software\Classes\*\shell\RTLVIM"))
        {
            menu.SetValue("", "Edit with RTLVIM (Vim)");
            menu.SetValue("Icon", gui + ",0");
            using (var command = menu.CreateSubKey("command"))
            {
                string launcher = Path.Combine(runtime, "RTLVIM.exe");
                command.SetValue("", File.Exists(launcher)
                    ? "\"" + launcher + "\" -- \"%1\""
                    : "\"" + gui + "\" -u \"" + config + "\" -- \"%1\"");
            }
        }
        using (var environment = Registry.CurrentUser.CreateSubKey("Environment"))
        {
            string path = (string)environment.GetValue("Path", "", RegistryValueOptions.DoNotExpandEnvironmentNames);
            string prior = (string)environment.GetValue("RTLVIMPath", "");
            var entries = path.Split(';').Where(entry => entry.Length > 0
                && !SamePath(entry, runtime) && (prior.Length == 0 || !SamePath(entry, prior)));
            environment.SetValue("Path", String.Join(";", new[] { runtime }.Concat(entries)), RegistryValueKind.ExpandString);
            environment.SetValue("RTLVIMPath", runtime);
        }
        IntPtr ignored;
        SendMessageTimeout(new IntPtr(0xffff), 0x1a, IntPtr.Zero, "Environment", 2, 1000, out ignored);
    }

    static bool SamePath(string a, string b)
    {
        return String.Equals(a.Trim().Trim('"').TrimEnd('\\'), b.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
    }
    static bool Overlaps(string a, string b)
    {
        return (a + "\\").StartsWith(b + "\\", StringComparison.OrdinalIgnoreCase)
            || (b + "\\").StartsWith(a + "\\", StringComparison.OrdinalIgnoreCase);
    }

    static string Install(string folder, Action<int> progress)
    {
        string stage = Path.Combine(folder, ".vim92-stage-" + Guid.NewGuid().ToString("N"));
        string backup = Path.Combine(folder, "vim92-backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0,8));
        string[] names = { "vim92", "_vimrc", "vimrc", "Start-gVim.cmd", "Start-Vim.cmd", "Uninstall-RTLVIM.exe", "RTLVIM-files.tsv" };
        bool[] saved = new bool[names.Length], placed = new bool[names.Length];
        try
        {
            using (var exe = File.OpenRead(Application.ExecutablePath))
            using (var zip = new MemoryStream())
            {
                exe.Seek(-8, SeekOrigin.End);
                long size = new BinaryReader(exe).ReadInt64();
                if (size <= 0 || size > exe.Length - 8) throw new IOException("Invalid installation payload.");
                exe.Seek(-8 - size, SeekOrigin.End);
                byte[] buffer = new byte[65536];
                while (size > 0)
                {
                    int read = exe.Read(buffer, 0, (int)Math.Min(size, buffer.Length));
                    if (read == 0) throw new EndOfStreamException();
                    zip.Write(buffer, 0, read);
                    size -= read;
                }
                zip.Position = 0;
                using (var archive = new ZipArchive(zip, ZipArchiveMode.Read))
                {
                    int done = 0;
                    foreach (var entry in archive.Entries)
                    {
                        string destination = Path.GetFullPath(Path.Combine(stage, entry.FullName));
                        if (!destination.StartsWith(stage + "\\", StringComparison.OrdinalIgnoreCase))
                            throw new IOException("Invalid archive entry.");
                        if (entry.Name.Length == 0) Directory.CreateDirectory(destination);
                        else
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(destination));
                            entry.ExtractToFile(destination);
                        }
                        if (++done % 32 == 0) progress(5 + 84 * done / archive.Entries.Count);
                    }
                }
                progress(90);
            }
            for (int i = 0; i < names.Length; i++)
            {
                string live = Path.Combine(folder, names[i]);
                if (!File.Exists(live) && !Directory.Exists(live)) continue;
                if ((File.GetAttributes(live) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Cannot replace linked item: " + live);
                Directory.CreateDirectory(backup);
                Move(live, Path.Combine(backup, names[i]));
                saved[i] = true;
            }
            for (int i = 0; i < names.Length; i++)
            {
                Move(Path.Combine(stage, names[i]), Path.Combine(folder, names[i]));
                placed[i] = true;
            }
            return Directory.Exists(backup) ? backup : null;
        }
        catch
        {
            for (int i = names.Length - 1; i >= 0; i--)
            {
                string live = Path.Combine(folder, names[i]);
                if (placed[i]) Move(live, Path.Combine(stage, names[i]));
                if (saved[i]) Move(Path.Combine(backup, names[i]), live);
            }
            throw;
        }
        finally { if (Directory.Exists(stage)) Directory.Delete(stage, true); }
    }

    static void Move(string source, string target)
    {
        if (Directory.Exists(source)) Directory.Move(source, target);
        else File.Move(source, target);
    }
}

