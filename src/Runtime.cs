using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Reborn
{
    internal sealed class Runtime
    {
        internal const string Version = "9090088";
        internal const string Url = "https://github.com/xenia-canary/xenia-canary/releases/download/" + Version + "/xenia_canary_windows.7z";
        const string ArchiveHash = "CDF76E3ED3A50B8D3FC0033B6E29A93B53BCF976432440CC559E4B0FE0352EC1";
        const string BinaryHash = "0EAE339AF5FB0258CDDE7B9ECCED631AD69AD6EF835DBFADCA48D5E34C9D8BD4";
        const string LicenseHash = "3D58F25C15634B6EC01D1F133EF798209AE06626AB8D2227B6223D5A9F5113F4";
        internal readonly string Folder, Exe, Content;
        readonly string root;

        internal Runtime(string location)
        {
            root = location;
            Folder = Path.Combine(root, "Xenia");
            Exe = Path.Combine(Folder, "xenia_canary.exe");
            Content = Path.Combine(Folder, "content");
        }

        internal bool HasProfile()
        {
            if (!Directory.Exists(Content)) return false;
            foreach (string folder in Directory.EnumerateDirectories(Content))
            {
                string id = Path.GetFileName(folder);
                if (id.Length != 16 || id == "0000000000000000") continue;
                string profile = Path.Combine(folder, "FFFE07D1", "00010000", id);
                if (File.Exists(Path.Combine(profile, "Account"))) return true;
            }
            return false;
        }

        internal static void CheckFile(string path, string expected)
        {
            using (var file = File.OpenRead(path))
            using (var sha = SHA256.Create())
            {
                string actual = BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "");
                if (actual != expected)
                    throw new InvalidDataException("SHA-256 mismatch for " + Path.GetFileName(path)
                        + ". Nothing was run. Check the pinned Xenia build in the guide.");
            }
        }

        internal void Verify()
        {
            CheckFile(Exe, BinaryHash);
        }

        internal async Task Install()
        {
            Directory.CreateDirectory(Folder);
            if (!File.Exists(Exe))
            {
                string tar = Path.Combine(Environment.SystemDirectory, "tar.exe");
                if (!File.Exists(tar)) throw new FileNotFoundException("Windows tar.exe is missing. See Offline setup in the guide.");
                string temp = Path.Combine(Folder, "install-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(temp);
                string archive = Path.Combine(temp, "xenia.7z");
                string binary = Path.Combine(temp, "xenia_canary.exe");
                string license = Path.Combine(temp, "LICENSE");
                try
                {
                    string offline = Path.Combine(root, "xenia_canary_windows.7z");
                    if (File.Exists(offline)) File.Copy(offline, archive);
                    else
                    {
                        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                        using (var client = new WebClient())
                        {
                            client.Headers[HttpRequestHeader.UserAgent] = "Real-Steel-Reborn/1.0";
                            await client.DownloadFileTaskAsync(new Uri(Url), archive);
                        }
                    }
                    CheckFile(archive, ArchiveHash);
                    var extraction = new ProcessStartInfo(tar, "-xf xenia.7z xenia_canary.exe LICENSE")
                    {
                        WorkingDirectory = temp, UseShellExecute = false, CreateNoWindow = true
                    };
                    using (var child = Process.Start(extraction))
                    {
                        child.WaitForExit();
                        if (child.ExitCode != 0)
                            throw new IOException("Windows could not extract the verified .7z file. See Offline setup in the guide.");
                    }
                    CheckFile(binary, BinaryHash);
                    CheckFile(license, LicenseHash);
                    string destination = Path.Combine(Folder, "LICENSE");
                    if (File.Exists(destination)) CheckFile(destination, LicenseHash);
                    else File.Move(license, destination);
                    File.Move(binary, Exe);
                }
                finally
                {
                    foreach (string file in new[] { archive, binary, license })
                        if (File.Exists(file)) File.Delete(file);
                    if (Directory.GetFileSystemEntries(temp).Length == 0) Directory.Delete(temp, false);
                }
            }
            Verify();
            string portable = Path.Combine(Folder, "portable.txt");
            if (!File.Exists(portable)) File.WriteAllText(portable, "");
            string config = Path.Combine(Folder, "xenia-canary.config.toml");
            if (!File.Exists(config))
            {
                using (var preset = typeof(Runtime).Assembly.GetManifestResourceStream("preset.toml"))
                using (var output = new FileStream(config, FileMode.CreateNew, FileAccess.Write))
                    preset.CopyTo(output);
            }
        }
    }
}
