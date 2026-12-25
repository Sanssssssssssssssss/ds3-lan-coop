using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Ds3Lan
{
    // Strict data-only invite. It never contains paths, commands or executable files.
    public sealed class Session
    {
        public string Host, Guest, AddressA, AddressB, Password, Ticket;
        public bool Expansions;
        public bool Local { get { return AddressA == "127.0.0.1"; } }
        public const string FileName = "Invite.ds3lan";
        public const string Profile = "Profile.ds3lan";
        public string Player(bool guest) { return guest ? Guest : Host; }
        public string Peer(bool guest) { return guest ? AddressA : AddressB; }

        static string PlayerId()
        {
            var bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return ((1L << 56) + (1L << 52) + (1L << 32) + 1 + (BitConverter.ToUInt32(bytes,0) % 2147483646)).ToString();
        }

        static bool Private(string s)
        {
            IPAddress ip;
            if (!IPAddress.TryParse(s, out ip) || ip.ToString() != s) return false;
            var b = ip.GetAddressBytes();
            return b.Length == 4 && (b[0] == 10 || b[0] == 192 && b[1] == 168 ||
                b[0] == 172 && b[1] >= 16 && b[1] <= 31 || b[0] == 100 && b[1] >= 64 && b[1] <= 127);
        }

        internal void Validate(bool en)
        {
            if (!(Local && AddressB == AddressA || AddressA == "" && AddressB == "" ||
                Private(AddressA) && Private(AddressB) && AddressA != AddressB &&
                AddressA.StartsWith("100.") == AddressB.StartsWith("100.")))
                throw new InvalidDataException(en ? "Use two different LAN addresses or two Tailscale IPv4 addresses." : "请填两个不同的局域网地址，或两个 Tailscale IPv4 地址。");
            if (Host == Guest || !Regex.IsMatch(Host, @"\A[0-9]{17}\z") || !Regex.IsMatch(Guest, @"\A[0-9]{17}\z") ||
                !Regex.IsMatch(Password, @"\A[0-9a-f]{16}\z") || !Regex.IsMatch(Ticket, @"\A[0-9a-f]{32}\z"))
                throw new InvalidDataException(en ? "Invalid player profile." : "玩家配置无效。");
        }

        public static Session Create(string a, string b, bool dlc, bool en)
        {
            var s = new Session { AddressA = a.Trim(), AddressB = b.Trim(), Host=PlayerId(), Guest=PlayerId(),
                Password=Guid.NewGuid().ToString("N").Substring(0,16), Ticket=Guid.NewGuid().ToString("N"), Expansions=dlc };
            s.Validate(en);
            return s;
        }

        internal string Data()
        {
            return String.Join("\n", new[]{"DS3LAN/1", Host, Guest, AddressA, AddressB, Expansions ? "DLC" : "BASE", Password, Ticket});
        }

        public static Session Read(string path, bool en)
        {
            var info = new FileInfo(path);
            string bad = en ? "Invalid invite. Ask the host for the original Invite.ds3lan." : "邀请文件无效，请向房主索取原始 Invite.ds3lan。";
            if (!info.Exists || info.Length > 512 || (info.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException(bad);
            string[] v = File.ReadAllText(path).Replace("\r\n","\n").Split('\n');
            if (v.Length != 8 || v[0] != "DS3LAN/1" || (v[5]!="DLC" && v[5]!="BASE"))
                throw new InvalidDataException(bad);
            var s = new Session { Host=v[1],Guest=v[2],AddressA=v[3],AddressB=v[4],Expansions=v[5]=="DLC",Password=v[6],Ticket=v[7] };
            s.Validate(en);
            return s;
        }

        internal Dictionary<string,string> Config(bool guest, bool chinese)
        {
            string locale = chinese ? "schinese" : "english";
            return new Dictionary<string,string> {
                {"SeamlessCoop/ds3sc_settings.ini", Encoding.UTF8.GetString(Components.Resource("settings.ini"))
                    .Replace("@ROOM@",Password).Replace("@EXT@",guest ? "p2b" : "p1a").Replace("@LOCALE@",locale)},
                {"LANProfile/settings/user_steam_id.txt", Player(guest)},
                {"LANProfile/settings/account_name.txt", guest ? "DS3-B" : "DS3-A"},
                {"LANProfile/settings/language.txt",locale},
                {"LANProfile/settings/listen_port.txt",guest ? "47585" : "47584"},
                {"local_save.txt","LANProfile"}, {"steam_appid.txt","374320"},
                {"steam_settings/steam_appid.txt","374320"},
                {"steam_settings/custom_broadcasts.txt",Peer(guest)},
                {"steam_settings/disable_overlay.txt",""},
                {"steam_settings/build_id.txt","10167187"},
                {"steam_settings/steam_interfaces.txt",Encoding.UTF8.GetString(Components.Resource("steam_interfaces.txt")).Trim()},
                {"steam_settings/DLC.txt",Expansions ? "506970=Ashes of Ariandel\n506971=The Ringed City\n" : ""},
                {"steam_settings/depots.txt",Expansions ? "374321\n506970\n506971\n" : "374321\n"}
            };
        }
    }

    public sealed class Installer
    {
        public string Root, Source, Archive;
        public bool Guest, English, Online;
        public Session Team;
        public CancellationToken Cancel;
        public Action<string> Status = s => {};
        public string Folder { get { return Path.Combine(Root,Guest ? "Lan-B" : "Lan-A"); } }

        internal static void WriteNew(string path, byte[] bytes)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (var file = File.Open(path,FileMode.CreateNew,FileAccess.Write))
                file.Write(bytes,0,bytes.Length);
        }

        internal async Task Overlay(string stage)
        {
            var parts = new Components(English,Status,Cancel);
            await parts.Collect(Archive,Path.Combine(Root,"parts"),Online);
            string game = Path.Combine(stage,"Game");
            foreach (var part in parts.Files.Where(f => f.Bytes != null && (!f.Optional || !English)))
                WriteNew(Path.Combine(game,part.Target),part.Bytes);
            bool zh = !English && parts.Files.Any(f => f.Optional && f.Bytes != null);
            foreach (var item in Team.Config(Guest,zh))
                WriteNew(Path.Combine(game,item.Key),Encoding.UTF8.GetBytes(item.Value));
            WriteNew(Path.Combine(stage,Session.Profile),Encoding.ASCII.GetBytes(Team.Data()));
            if (!Guest) WriteNew(Path.Combine(stage,Session.FileName),Encoding.ASCII.GetBytes(Team.Data()));
        }

        public async Task Install()
        {
            Team.Validate(English);
            string target = Path.GetFullPath(Folder);
            if (Directory.Exists(target) || File.Exists(target))
                throw new IOException(English ? "This player already has a folder. Use the existing launcher." : "该玩家已有目录，请使用现有启动器。");
            var game = new GameCopy(Source,target,Team.Expansions,English);
            string stage = Path.Combine(Root,"Stage-" + Guid.NewGuid().ToString("N"));
            if (Directory.Exists(stage)) throw new IOException("Folder already present");
            Directory.CreateDirectory(stage);
            try
            {
                await Overlay(stage);
                game.Copy(Path.Combine(stage,"Game"),Status,Cancel);
                Verify(stage,Guest,English);
                Cancel.ThrowIfCancellationRequested();
                Directory.Move(stage,target);
            }
            catch
            {
                var tmp = new DirectoryInfo(stage);
                if (tmp.Exists && tmp.Parent.FullName == new DirectoryInfo(Root).FullName &&
                    tmp.Name.StartsWith("Stage-") && (tmp.Attributes & FileAttributes.ReparsePoint)==0)
                    try { tmp.Delete(true); } catch (IOException) {} catch (UnauthorizedAccessException) {}
                throw;
            }
        }

        public static Session Verify(string folder, bool guest, bool en)
        {
            string game = Path.Combine(folder,"Game");
            GameCopy.Regular(folder);
            GameCopy.Regular(game);
            Session team = Session.Read(Path.Combine(folder,Session.Profile),en);
            string fail = en ? "Missing or changed file: " : "文件缺失或被改动  ";
            bool zh = false;
            var manifest = new Components(en, s=>{},CancellationToken.None);
            foreach (var f in manifest.Files)
            {
                string p = Path.Combine(game,f.Target);
                if (f.Optional && !File.Exists(p)) continue;
                if (!File.Exists(p) || new FileInfo(p).Length > 12*1024*1024 || GameCopy.Digest(p)!=f.Hash)
                    throw new InvalidDataException(fail+f.Target);
                GameCopy.Regular(p);
                if (f.Optional) zh = true;
            }
            foreach (var item in team.Config(guest,zh))
            {
                string p = Path.Combine(game,item.Key);
                if (!File.Exists(p) || new FileInfo(p).Length>65536)
                    throw new InvalidDataException(fail+item.Key);
                GameCopy.Regular(p);
                var text = File.ReadAllText(p).Trim().Replace("\r\n","\n");
                var want = item.Value.Trim().Replace("\r\n","\n");
                if (item.Key.EndsWith(".ini"))
                {
                    foreach (string setting in new[]{"cooppassword","save_file_extension"})
                    {
                        var lines = text.Split('\n').Where(s=>Regex.IsMatch(s,@"^\s*"+setting+@"\s*=")).ToArray();
                        if (lines.Length != 1 || lines[0].Split(new[]{'='},2)[1].Trim() != want.Split('\n').Single(s=>s.StartsWith(setting+" ")).Split('=')[1].Trim())
                            throw new InvalidDataException(fail+item.Key+" ("+setting+")");
                    }
                }
                else if (text!=want) throw new InvalidDataException(fail+item.Key);
            }
            foreach (var item in GameCopy.List(team.Expansions))
            {
                if (item.Name=="steam_api64.dll") continue;
                var p = new FileInfo(Path.Combine(game,item.Name));
                if (!p.Exists || p.Length!=item.Size || (p.Attributes & FileAttributes.ReparsePoint)!=0 ||
                    (item.Size<100000000 && GameCopy.Digest(p.FullName)!=item.Hash))
                    throw new InvalidDataException(fail+item.Name);
            }
            return team;
        }
    }
}
