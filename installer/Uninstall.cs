using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Linq;

static class Uninstall
{
    [STAThread]
    static int Main(string[] args)
    {
        bool quiet = args.Length == 1 && args[0] == "--confirmed";
        if (!quiet && MessageBox.Show(
            "We hope RTLVIM has helped with your RTL work. If you're troubleshooting, the Help menu includes setup and shortcut guidance.\n\nKeep RTLVIM installed?",
            "RTLVIM", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.No) return 0;
        try
        {
            string root = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
            string runtime = Path.Combine(root, "vim92");
            string manifest = Path.Combine(root, "RTLVIM-files.tsv");
            int retained = 0;
            using (var sha = SHA256.Create())
            foreach (string line in File.ReadAllLines(manifest))
            {
                string[] fields = line.Split(new[] { '\t' }, 2);
                string file = Path.GetFullPath(Path.Combine(root, fields[1]));
                if (!file.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase)) throw new IOException("Invalid file manifest.");
                if (!File.Exists(file)) continue;
                bool linked = (File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0;
                for (var dir = new FileInfo(file).Directory; dir != null; dir = dir.Parent)
                    linked |= (dir.Attributes & FileAttributes.ReparsePoint) != 0;
                if (linked) { retained++; continue; }
                string hash;
                using (var stream = File.OpenRead(file)) hash = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
                if (hash != fields[0]) { retained++; continue; }
                try { File.Delete(file); }
                catch (IOException) { retained++; }
                catch (UnauthorizedAccessException) { retained++; }
            }
            const string menu = @"Software\Classes\*\shell\RTLVIM";
            string command;
            using (var key = Registry.CurrentUser.OpenSubKey(menu + @"\command"))
                command = key == null ? "" : key.GetValue("", "").ToString();
            if (String.Equals(command, "\"" + Path.Combine(runtime, "RTLVIM.exe") + "\" -- \"%1\"", StringComparison.OrdinalIgnoreCase))
                Registry.CurrentUser.DeleteSubKeyTree(menu, false);
            using (var key = Registry.CurrentUser.OpenSubKey("Environment", true))
            if (key != null && String.Equals(key.GetValue("RTLVIMPath", "").ToString(), runtime, StringComparison.OrdinalIgnoreCase))
            {
                string path = key.GetValue("Path", "", RegistryValueOptions.DoNotExpandEnvironmentNames).ToString();
                if (key.GetValue("Path") != null)
                    key.SetValue("Path", String.Join(";", path.Split(';').Where(p => !String.Equals(p, runtime, StringComparison.OrdinalIgnoreCase))), key.GetValueKind("Path"));
                key.DeleteValue("RTLVIMPath", false);
            }
            if (!quiet) MessageBox.Show("RTLVIM files removed. User files and backups were kept.\nModified or locked package files kept: " + retained + "\nThe uninstaller and its file list can now be deleted manually.", "RTLVIM");
            return 0;
        }
        catch (Exception e) { if (!quiet) MessageBox.Show(e.Message, "RTLVIM"); return 1; }
    }
}
