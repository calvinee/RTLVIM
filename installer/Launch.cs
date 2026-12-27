using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

static class Launch
{
    [STAThread]
    static void Main()
    {
        try
        {
            string runtime = AppDomain.CurrentDomain.BaseDirectory;
            string folder = Path.GetDirectoryName(runtime.TrimEnd('\\'));
            string raw = Environment.CommandLine;
            int end = raw.StartsWith("\"") ? raw.IndexOf('"', 1) + 1 : raw.IndexOf(' ');
            string args = end > 0 ? raw.Substring(end).TrimStart() : "";
            var launch = new ProcessStartInfo(Path.Combine(runtime, "gvim.exe"),
                "-u \"" + Path.Combine(folder, "_vimrc") + "\" " + args);
            launch.UseShellExecute = false;
            launch.EnvironmentVariables["VIM"] = folder;
            launch.EnvironmentVariables["VIMRUNTIME"] = runtime.TrimEnd('\\');
            launch.EnvironmentVariables.Remove("VIMINIT");
            launch.EnvironmentVariables.Remove("EXINIT");
            Process.Start(launch);
        }
        catch (Exception error) { MessageBox.Show(error.Message, "RTLVIM"); }
    }
}
