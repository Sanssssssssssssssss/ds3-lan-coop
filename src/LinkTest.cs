using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Ds3Lan
{
    // Separate app ID, short-lived folder, no game executable or real room password.
    public static class LinkTest
    {
        static void Write(string dir, string key, string value)
        {
            Installer.WriteNew(Path.Combine(dir,key), Encoding.ASCII.GetBytes(value));
        }
        public static int Run(string folder, Session team, bool guest, CancellationToken cancel)
        {
            team.Validate(true);
            var parts = new Components(true, s=>{},cancel);
            var dir = Path.Combine(folder,"Check-" + Guid.NewGuid().ToString("N"));
            if (Directory.Exists(dir)) throw new IOException("Choose a clean folder");
            Directory.CreateDirectory(dir);
            try
            {
                foreach (var item in parts.Files.Where(f => f.Source=="Goldberg" || f.Source=="Bridge"))
                {
                    string source = Path.Combine(folder,"Game",item.Name);
                    GameCopy.Regular(source);
                    if (new FileInfo(source).Length > 12*1024*1024) throw new InvalidDataException(item.Name);
                    byte[] dll = File.ReadAllBytes(source);
                    if (Components.Hash(dll) != item.Hash) throw new InvalidDataException(item.Name);
                    Installer.WriteNew(Path.Combine(dir,item.Name),dll);
                }
                Installer.WriteNew(Path.Combine(dir,"steam_settings/steam_interfaces.txt"),Components.Resource("steam_interfaces.txt"));
                string exe = Path.Combine(dir,"RoomCheck.exe");
                Installer.WriteNew(exe,Components.Resource("RoomCheck.exe"));
                Write(dir,"test.txt",team.Ticket + "\n" + team.Player(!guest));
                Write(dir,"steam_appid.txt","14447791");
                Write(dir,"steam_settings/steam_appid.txt","14447791");
                Write(dir,"steam_settings/custom_broadcasts.txt",team.Peer(guest));
                Write(dir,"steam_settings/disable_overlay.txt","");
                Write(dir,"local_save.txt","LANProfile");
                Write(dir,"LANProfile/settings/user_steam_id.txt",team.Player(guest));
                Write(dir,"LANProfile/settings/account_name.txt",guest?"Test-B":"Test-A");
                Write(dir,"LANProfile/settings/listen_port.txt",guest?"47585":"47584");
                Write(dir,"LANProfile/settings/language.txt","english");
                cancel.ThrowIfCancellationRequested();
                using (var child=Process.Start(new ProcessStartInfo(exe,guest?"-join":"-host"){
                    WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden }))
                {
                    var start = Stopwatch.StartNew();
                    while (!child.WaitForExit(200))
                    {
                        if (!cancel.IsCancellationRequested && start.Elapsed.TotalSeconds<62) continue;
                        if (!child.HasExited) {child.Kill();child.WaitForExit();}
                        cancel.ThrowIfCancellationRequested();
                        return 8;
                    }
                    return child.ExitCode;
                }
            }
            finally
            {
                var tmp = new DirectoryInfo(dir);
                if (tmp.Exists && tmp.Name.StartsWith("Check-") && tmp.Parent.FullName == new DirectoryInfo(folder).FullName &&
                    (tmp.Attributes & FileAttributes.ReparsePoint)==0)
                    try {tmp.Delete(true);} catch(IOException) {} catch(UnauthorizedAccessException) {}
            }
        }
    }
}
