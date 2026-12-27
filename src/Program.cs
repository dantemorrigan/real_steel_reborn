using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("Real Steel Reborn")]
[assembly: System.Reflection.AssemblyProduct("Real Steel Reborn")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

namespace Reborn
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                bool first;
                using (var guard = new Mutex(true, @"Local\RealSteelReborn.584111E0", out first))
                {
                    if (!first) return;
                    var game = new Game(AppDomain.CurrentDomain.BaseDirectory);
                    if (AlreadyRunning(game.Emulator.Exe)) return;
                    string path = game.FindGame();
                    bool setup = (Control.ModifierKeys & Keys.Shift) != 0 || Array.IndexOf(args, "--setup") >= 0;
                    if (setup || path == null || !File.Exists(game.Emulator.Exe) || !game.Emulator.HasProfile())
                        Application.Run(new SetupForm(game, path));
                    else
                    {
                        game.Emulator.Install().GetAwaiter().GetResult();
                        using (game.Launch(path)) { }
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Real Steel Reborn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static bool AlreadyRunning(string target)
        {
            foreach (var process in Process.GetProcessesByName("xenia_canary"))
            {
                using (process)
                {
                    try
                    {
                        if (!process.HasExited && String.Equals(process.MainModule.FileName, target,
                            StringComparison.OrdinalIgnoreCase)) return true;
                    }
                    catch (InvalidOperationException) { }
                    catch (System.ComponentModel.Win32Exception) { }
                }
            }
            return false;
        }
    }

    internal sealed class SetupForm : Form
    {
        readonly Game game;
        readonly Button choose, play;
        readonly Label file, message;
        string path;
        bool busy;

        static readonly Color Ink = Color.FromArgb(9, 20, 23);
        static readonly Color Mint = Color.FromArgb(103, 228, 216);
        static readonly Color Muted = Color.FromArgb(174, 193, 193);
        static readonly Color Orange = Color.FromArgb(255, 89, 43);

        public SetupForm(Game instance, string initialPath)
        {
            game = instance;
            path = initialPath;
            SuspendLayout();
            Text = "Real Steel Reborn";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            BackColor = Ink;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(624, 538);

            using (var stream = typeof(SetupForm).Assembly.GetManifestResourceStream("banner.png"))
            using (var image = Image.FromStream(stream))
                Controls.Add(new PictureBox { Bounds = new Rectangle(0, 0, 624, 208),
                    Image = new Bitmap(image), SizeMode = PictureBoxSizeMode.Zoom });

            Caption("01    /    GAME FILE", 26, 224, 260, 23, 9, Mint, true);
            Caption("XBOX 360     /     XBLA", 444, 224, 160, 23, 9, Muted, true);
            file = Caption("", 26, 254, 397, 40, 11, Color.WhiteSmoke, true);
            file.AutoEllipsis = true;
            choose = ActionButton("Choose file...", 438, 253, 160, 42, Color.FromArgb(33, 56, 62), Color.WhiteSmoke);
            choose.Click += ChooseGame;
            Caption("Select your own copy of Real Steel. The original file can have no extension.",
                26, 300, 574, 24, 9.5f, Muted, false);
            Controls.Add(new Panel { BackColor = Color.FromArgb(47, 68, 70), Bounds = new Rectangle(26, 338, 572, 1) });
            Caption("02    /    PLAY", 26, 353, 280, 23, 9, Mint, true);
            message = Caption("", 26, 380, 576, 58, 10, Color.WhiteSmoke, false);
            play = ActionButton("", 26, 453, 572, 52, Orange, Ink);
            play.Click += StartGame;
            Caption("4K RENDERING      /      60 FPS TARGET      /      LOCAL MULTIPLAYER", 26, 510, 575, 21, 8, Muted, true);
            AcceptButton = play;
            FormClosing += (sender, ev) => { if (busy && ev.CloseReason == CloseReason.UserClosing) ev.Cancel = true; };
            RefreshSelection();
            ResumeLayout(false);
        }

        Label Caption(string value, int x, int y, int w, int h, float size, Color color, bool bold)
        {
            var label = new Label { Text = value, Bounds = new Rectangle(x, y, w, h), ForeColor = color,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular) };
            Controls.Add(label);
            return label;
        }

        Button ActionButton(string name, int x, int y, int w, int h, Color background, Color foreground)
        {
            var button = new Button { Text = name, Bounds = new Rectangle(x, y, w, h),
                FlatStyle = FlatStyle.Flat, ForeColor = foreground, BackColor = background,
                Cursor = Cursors.Hand, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            button.FlatAppearance.BorderSize = 0;
            Controls.Add(button);
            return button;
        }

        void RefreshSelection()
        {
            bool installed = File.Exists(game.Emulator.Exe);
            bool profile = game.Emulator.HasProfile();
            file.Text = path == null ? "Choose your Real Steel package" : Path.GetFileName(path);
            message.Text = (installed ? "Xenia Canary is installed. " : "Downloads Xenia Canary from GitHub and checks its SHA-256. ")
                + (profile ? "Your game opens in full screen." :
                    "Create a profile in Xenia, then close its window to start the game.");
            play.Text = path == null ? "Choose your game to continue" :
                !installed ? "Set up Xenia" : profile ? "Play Real Steel" : "Open Xenia to create a profile";
            play.Enabled = path != null;
        }

        void ChooseGame(object sender, EventArgs ev)
        {
            using (var dialog = new OpenFileDialog { Title = "Select your Real Steel XBLA package", Filter = "All files|*.*" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (!Game.IsGame(dialog.FileName))
                {
                    MessageBox.Show(this, "Choose the base Xbox 360 game file inside 584111E0\\000D0000. "
                        + "Extract any ZIP first. Updates, DLC and saves cannot start the game.",
                        "Game file not recognized", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                path = dialog.FileName;
                RefreshSelection();
                play.Focus();
            }
        }

        async void StartGame(object sender, EventArgs ev)
        {
            if (busy || path == null) return;
            busy = true;
            play.Enabled = choose.Enabled = false;
            try
            {
                game.Remember(path);
                play.Text = "Preparing Xenia...";
                await game.Emulator.Install();
                if (!game.Emulator.HasProfile())
                {
                    play.Text = "Waiting for your local profile...";
                    using (var xenia = game.Launch(null))
                    {
                        Hide();
                        await Task.Run(() => xenia.WaitForExit());
                    }
                    if (!game.Emulator.HasProfile())
                        throw new InvalidOperationException("Create a local profile in Xenia before closing it. "
                            + "If Xenia did not start, check the Visual C++ x64 runtime.");
                }
                using (game.Launch(path)) { }
                busy = false;
                Close();
            }
            catch (Exception error)
            {
                busy = false;
                Show();
                choose.Enabled = true;
                RefreshSelection();
                MessageBox.Show(this, error.Message, "Setup paused", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
