using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

sealed class SetupWindow : Form
{
    public int Result;
    public SetupWindow(Func<string, Action<int>, string> install)
    {
        Text = "RTLVIM Setup";
        ClientSize = new Size(620, 395);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        var cat = new CatLogo { Bounds = new Rectangle(20, 18, 580, 145) };
        var title = new Label { Text = "RTLVIM  |  Vim 9.2 x64", Font = new Font("Segoe UI", 18, FontStyle.Bold), Bounds = new Rectangle(20, 174, 580, 36) };
        var credits = new Label { Text = "Installer developer: KS shi  |  Universal Ctags 6.1.0", Bounds = new Rectangle(20, 213, 580, 25) };
        var locationLabel = new Label { Text = "Installation folder", Bounds = new Rectangle(20, 245, 580, 23) };
        var path = new TextBox { Text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RTLVIM"), Bounds = new Rectangle(20, 270, 476, 27) };
        var browse = new Button { Text = "Browse...", Bounds = new Rectangle(505, 268, 95, 30) };
        var bar = new ProgressBar { Bounds = new Rectangle(20, 308, 580, 12) };
        var status = new Label { Text = "Existing configuration will be backed up.", Bounds = new Rectangle(20, 328, 470, 60), AutoEllipsis = true };
        var start = new Button { Text = "Install", Bounds = new Rectangle(505, 338, 95, 34) };
        Controls.AddRange(new Control[] { cat, title, credits, locationLabel, path, browse, bar, status, start });
        AcceptButton = start;
        bool busy = false;
        FormClosing += (s,e) => { if (busy) e.Cancel = true; };
        browse.Click += (s,e) => {
            using (var picker = new FolderBrowserDialog { Description = "Select installation folder", SelectedPath = path.Text })
                if (picker.ShowDialog(this) == DialogResult.OK) path.Text = picker.SelectedPath;
        };
        start.Click += async (s,e) => {
            if (start.Text == "Close") { Close(); return; }
            busy = true;
            start.Enabled = browse.Enabled = path.Enabled = false;
            var target = path.Text;
            var progress = new Progress<int>(value => { bar.Value = value; status.Text = value < 90 ? "Extracting files..." : "Backing up and installing..."; });
            try {
                status.Text = "Preparing installation...";
                string backup = await Task.Run(() => install(target, ((IProgress<int>)progress).Report));
                bar.Value = 100;
                Result = 0;
                status.Text = "Installed. Open Start-gVim.cmd in the selected folder.";
                start.Text = "Close";
                if (backup != null) MessageBox.Show(this, backup, "Configuration backup");
            } catch (Exception error) {
                Result = 1;
                status.Text = "Installation failed.";
                MessageBox.Show(this, error.Message, Text);
                browse.Enabled = path.Enabled = true;
            } finally { busy = false; start.Enabled = true; }
        };
    }
}

sealed class CatLogo : Control
{
    readonly Timer timer = new Timer { Interval = 105 };
    int frame;
    public CatLogo()
    {
        DoubleBuffered = true;
        timer.Tick += (s,e) => { frame = (frame + 1) % 56; Invalidate(); };
        timer.Start();
    }
    protected override void Dispose(bool disposing) { if (disposing) timer.Dispose(); base.Dispose(disposing); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.FromArgb(21, 33, 41));
        int step = frame < 16 ? frame : 0;
        bool jump = frame >= 16 && frame < 27;
        bool lick = frame >= 29 && frame < 49;
        int j = frame - 16;
        int x = Width / 2 - 54 + (frame < 16 ? -64 + step * 8 : jump ? (64 * (10-j)) / 10 : 0);
        int y = 43 - (jump ? 4 * j * (10-j) / 3 : 0);
        Action<int,int,int,int,Color> pixel = (a,b,w,h,c) => {
            using (var brush = new SolidBrush(c)) g.FillRectangle(brush,x+a*4,y+b*4,w*4,h*4);
        };
        var white = Color.FromArgb(250,239,213);
        var gold = Color.FromArgb(226,146,55);
        var dark = Color.FromArgb(48,39,44);
        var pink = Color.FromArgb(245,137,147);
        using (var shadow = new SolidBrush(Color.FromArgb(45,65,77))) g.FillRectangle(shadow,x-4,119,116,5);
        int stride = frame < 16 ? (frame % 4 < 2 ? 1 : -1) : 0;
        pixel(0,9,5,2,gold); pixel(0,7,2,2,dark);
        pixel(4,6,16,9,white); pixel(5,5,11,2,gold); pixel(6,7,6,5,dark); pixel(12,8,4,5,gold);
        pixel(16,3,9,9,white); pixel(24,7,3,4,white);
        pixel(17,0,3,4,dark); pixel(22,0,3,4,gold); pixel(18,1,1,2,pink); pixel(23,1,1,2,pink);
        pixel(17,4,4,3,gold); pixel(23,5,1,2,dark); pixel(26,8,1,1,pink);
        pixel(6,14,3,jump ? 2 : 4+stride,white); pixel(11,14,3,4-stride,white);
        pixel(16,13,3,5+stride,white);
        if (lick) { pixel(20,11,4,2,white); pixel(23,9,2,3,white); if(frame%4<2) pixel(25,10,2,1,pink); }
        else pixel(19,13,3,jump ? 2 : 5-stride,white);
    }
}

