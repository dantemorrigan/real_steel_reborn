using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Reborn
{
    internal sealed class Game
    {
        readonly string root, selection;
        internal readonly Runtime Emulator;

        internal Game(string rootDirectory)
        {
            root = rootDirectory;
            selection = Path.Combine(root, "local-game.txt");
            Emulator = new Runtime(root);
        }

        // Only identify the content type and title. Xenia reads the actual game.
        internal static bool IsGame(string path)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(path) || !File.Exists(path)) return false;
                using (var stream = File.OpenRead(path))
                using (var reader = new BinaryReader(stream))
                {
                    if (stream.Length < 0x971A) return false;
                    string signature = Encoding.ASCII.GetString(reader.ReadBytes(4));
                    if (signature != "LIVE" && signature != "PIRS" && signature != "CON ") return false;
                    stream.Position = 0x344;
                    if (ReadBigEndian(reader) != 0x000D0000) return false;
                    stream.Position = 0x360;
                    return ReadBigEndian(reader) == 0x584111E0;
                }
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        static int ReadBigEndian(BinaryReader reader)
        {
            return reader.ReadByte() << 24 | reader.ReadByte() << 16 | reader.ReadByte() << 8 | reader.ReadByte();
        }

        internal string FindGame()
        {
            if (File.Exists(selection))
            {
                string saved = File.ReadAllText(selection).Trim();
                if (IsGame(saved)) return saved;
            }
            foreach (string folder in new[] {
                Path.Combine(root, "Game"),
                Path.Combine(Emulator.Content, "0000000000000000", "584111E0", "000D0000"),
                Path.Combine(Emulator.Content, "584111E0", "000D0000") })
            {
                if (!Directory.Exists(folder)) continue;
                foreach (var path in Directory.EnumerateFiles(folder))
                    if (IsGame(path)) return path;
            }
            return null;
        }

        internal void Remember(string path)
        {
            if (!IsGame(path)) throw new InvalidDataException("Select the base Real Steel XBLA file for Xbox 360.");
            File.WriteAllText(selection, Path.GetFullPath(path));
        }

        [StructLayout(LayoutKind.Sequential, Size = 20)]
        struct Capabilities { }

        [DllImport("xinput1_4.dll", ExactSpelling = true)]
        static extern uint XInputGetCapabilities(uint index, uint flags, out Capabilities capabilities);

        internal static bool HasController()
        {
            Capabilities capabilities;
            return XInputGetCapabilities(0, 0, out capabilities) == 0;
        }

        internal ProcessStartInfo Plan(string path, bool pad)
        {
            string args = path == null ? "--fullscreen=false" :
                "--hid=xinput --keyboard_mode=1 --keyboard_user_index=" + (pad ? 1 : 0)
                + " --fullscreen=true \"" + path + "\"";
            return new ProcessStartInfo(Emulator.Exe, args)
            {
                WorkingDirectory = Emulator.Folder,
                UseShellExecute = false
            };
        }

        internal Process Launch(string path)
        {
            if (path != null && !IsGame(path)) throw new InvalidDataException("Game file missing. Open setup again.");
            Emulator.Verify();
            return Process.Start(Plan(path, HasController()));
        }
    }
}
