using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace Reborn
{
    internal static class Checks
    {
        static void Require(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Checks.exe <new test directory> [your XBLA file]");
                return 2;
            }
            string folder = Path.GetFullPath(args[0]);
            Require(!Directory.Exists(folder), "Use a fresh empty location for testing.");
            Directory.CreateDirectory(folder);
            var game = new Game(folder);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var form = new SetupForm(game, null))
            {
                form.Show();
                form.Update();
                using (var snapshot = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(snapshot, new Rectangle(0, 0, form.Width, form.Height));
                    snapshot.Save(Path.Combine(folder, "setup.png"), System.Drawing.Imaging.ImageFormat.Png);
                }
                form.Close();
            }
            Require(game.FindGame() == null && !game.Emulator.HasProfile(), "Unexpected first-run state.");
            Require(!Game.IsGame(Path.Combine(folder, "setup.png")), "Rejected file expected.");
            Require(game.Plan(null, true).Arguments == "--fullscreen=false", "Profile setup should be windowed.");
            if (args.Length > 1)
            {
                string file = Path.GetFullPath(args[1]);
                Require(Game.IsGame(file), "Expected Real Steel package.");
                game.Remember(file);
                Require(game.FindGame() == file, "Remembered file mismatch.");
                File.Delete(Path.Combine(folder, "local-game.txt"));
                foreach (bool pad in new[] {false, true})
                {
                    var command = game.Plan(file, pad);
                    Require(command.Arguments.Contains("--keyboard_user_index=" + (pad ? "1" : "0")), "Slot mismatch.");
                    Require(command.Arguments.EndsWith("--fullscreen=true \"" + file + "\""), "Argument mismatch.");
                }
            }
            Console.WriteLine("Selection, input plans and setup window passed.");
            // No game or emulator process is launched by this check.
            System.Threading.SynchronizationContext.SetSynchronizationContext(null);
            game.Emulator.Install().GetAwaiter().GetResult();
            string config = Path.Combine(game.Emulator.Folder, "xenia-canary.config.toml");
            string preset = File.ReadAllText(config);
            Require(preset.Contains("d3d12_allow_variable_refresh_rate_and_tearing = false")
                && preset.Contains("vsync = true") && preset.Contains("framerate_limit = 60")
                && !preset.Contains("xuid") && !preset.Contains("license_mask"), "Preset mismatch.");
            File.AppendAllText(config, "\n# local change\n");
            game.Emulator.Install().GetAwaiter().GetResult();
            Require(File.ReadAllText(config).EndsWith("# local change\n"), "Existing config overwritten.");
            Console.WriteLine("Download, SHA-256, tar, portable preset and existing config passed.");
            return 0;
        }
    }
}
