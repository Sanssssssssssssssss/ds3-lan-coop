using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;
using Microsoft.Win32;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
[assembly: System.Reflection.AssemblyTitle("DS3 LAN")]
[assembly: System.Reflection.AssemblyProduct("DS3 LAN")]
[assembly: System.Reflection.AssemblyVersion("0.1.0.0")]

namespace Ds3Lan
{
    public sealed class App
    {
        const string Docs = "https://github.com/Sanssssssssssssssss/ds3-lan-coop/blob/main/docs/";
        readonly string root = Path.GetDirectoryName(typeof(App).Assembly.Location);
        public readonly Window View;
        bool en;
        string source="", archive="", invite="";
        CancellationTokenSource running;

        T UI<T>(string id) where T:FrameworkElement { return (T)View.FindName(id); }
        Button Btn(string id) { return UI<Button>(id); }
        TextBox Box(string id) { return UI<TextBox>(id); }
        string T(string zh, string english) { return en ? english : zh; }
        void Text(string id,string value) { UI<TextBlock>(id).Text=value; }
        bool Guest { get { return UI<RadioButton>("PlayerB").IsChecked==true; } }
        string Folder { get { return Path.Combine(root,Guest?"Lan-B":"Lan-A"); } }
        int Mode { get { return UI<ComboBox>("Mode").SelectedIndex; } }
        bool Installed { get { return Directory.Exists(Folder); } }

        [STAThread]
        public static void Main()
        {
            try
            {
                var app = new Application();
                var form = new App(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="zh",true);
                app.Run(form.View);
            }
            catch (Exception e) { MessageBox.Show(e.GetBaseException().Message,"DS3 LAN"); }
        }

        public App(bool english,bool auto)
        {
            en=english;
            using (var stream=new MemoryStream(Components.Resource("Main.xaml")))
                View=(Window)XamlReader.Load(stream);
            View.MaxHeight=Math.Max(350,SystemParameters.WorkArea.Height-16);
            if (auto)
            {
                try { source=GameCopy.Find(root); } catch (Exception) { source=""; }
                var zips=Directory.EnumerateFiles(root,"*.zip")
                    .Where(s=>Path.GetFileName(s).IndexOf("seamless",StringComparison.OrdinalIgnoreCase)>=0).Take(2).ToArray();
                if (zips.Length==1) archive=zips[0];
                string candidate=Path.Combine(root,Session.FileName);
                if (File.Exists(candidate)) invite=candidate;
                if (!Directory.Exists(Path.Combine(root,"Lan-A")) && (invite!="" || Directory.Exists(Path.Combine(root,"Lan-B"))))
                    UI<RadioButton>("PlayerB").IsChecked=true;
            }
            Btn("Lang").Click+=delegate { en=!en; Render(); };
            Btn("Help").Click+=delegate { Open(Docs+(en?"SETUP.en.md":"SETUP.md")); };
            Btn("Nexus").Click+=delegate { Open("https://www.nexusmods.com/darksouls3/mods/1895?tab=files"); };
            Btn("ChooseInvite").Click+=delegate { Choose("Invite (*.ds3lan)|*.ds3lan"); };
            Btn("ChooseGame").Click+=delegate { Choose("DarkSoulsIII.exe|DarkSoulsIII.exe"); };
            Btn("ChooseMod").Click+=delegate { Choose("Seamless Co-op (*.zip)|*.zip"); };
            Btn("Parts").Click+=delegate {
                try { Open(Directory.CreateDirectory(Path.Combine(root,"parts")).FullName); }
                catch (Exception ex) { Info(ex.Message,true); }
            };
            Btn("Browse").Click+=delegate { Open(Folder); };
            Btn("Share").Click+=delegate {
                try
                {
                    string target=Path.Combine(Folder,Session.FileName);
                    var sent=Session.Read(target,en);
                    if (sent.Data()!=Session.Read(Path.Combine(Folder,Session.Profile),en).Data())
                        throw new IOException(T("邀请与当前配置不一致。","The invitation differs from the current profile."));
                    Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),"/select,\""+target+"\"");
                }
                catch (Exception e) { Info(e.Message,true); }
            };
            Btn("Go").Click+=async delegate { await Act("go"); };
            Btn("Check").Click+=async delegate { await Act("verify"); };
            Btn("Test").Click+=async delegate { await Act("test"); };
            UI<RadioButton>("PlayerA").Checked+=delegate { Render(); };
            UI<RadioButton>("PlayerB").Checked+=delegate {
                if (invite=="" && !Installed)
                {
                    string local=Path.Combine(root,"Lan-A",Session.FileName);
                    try { if (File.Exists(local) && Session.Read(local,en).Local) invite=local; } catch (Exception ex) {Info(ex.Message,true);}
                }
                Render();
            };
            UI<ComboBox>("Mode").SelectionChanged+=delegate { Render(); };
            View.PreviewDragOver+=(s,e)=>{
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                { e.Effects=running==null?DragDropEffects.Copy:DragDropEffects.None; e.Handled=true; }
            };
            View.PreviewDrop+=(s,e)=>{
                if (running!=null || !e.Data.GetDataPresent(DataFormats.FileDrop)) return;
                foreach (var file in (string[])e.Data.GetData(DataFormats.FileDrop)) SelectFile(file);
                e.Handled=true;
            };
            View.Closing+=(s,e)=>{ if (running!=null) {e.Cancel=true;running.Cancel();} };
            Render();
        }

        void Open(string name)
        {
            try { Process.Start(new ProcessStartInfo(name) { UseShellExecute=true }); }
            catch (Exception ex) { Info(ex.Message,true); }
        }

        void Choose(string filter)
        {
            var picker=new OpenFileDialog { CheckFileExists=true,Filter=filter };
            if (picker.ShowDialog(View)==true) SelectFile(picker.FileName);
        }

        public void SelectFile(string path)
        {
            if (running!=null) return;
            if (Directory.Exists(path)) path=Path.Combine(path,"DarkSoulsIII.exe");
            if (path.EndsWith(".ds3lan",StringComparison.OrdinalIgnoreCase))
            {
                invite=path;
                UI<RadioButton>("PlayerB").IsChecked=true;
                if (Installed)
                {
                    try
                    {
                        if (Session.Read(invite,en).Data()!=Session.Read(Path.Combine(Folder,Session.Profile),en).Data())
                            throw new IOException(T("B 已使用另一份邀请。要加入新队伍，请把工具放到新的空目录。","B has a different invite. Use a new app folder to join another host."));
                        Info(T("已使用这份邀请安装。","Already installed with this invite."));
                    }
                    catch (Exception e) { Info(e.Message,true); }
                    return;
                }
            }
            else if (path.EndsWith(".zip",StringComparison.OrdinalIgnoreCase)) archive=path;
            else if (String.Equals(Path.GetFileName(path),"DarkSoulsIII.exe",StringComparison.OrdinalIgnoreCase)) source=path;
            else { Info(T("请选择游戏、无缝 ZIP 或邀请文件。","Choose the game, mod ZIP or invite."),true);return; }
            Render();
        }

        void Info(string message,bool error=false)
        {
            Text("Status",message);
            UI<TextBlock>("Status").Foreground=error?Brushes.Maroon:Brushes.DarkSlateGray;
        }

        void Field(string id,string path,string hint)
        {
            string display = path;
            if (id=="Game" && path.Length>58) display=Path.GetPathRoot(path)+@"…\"+Path.GetFileName(Path.GetDirectoryName(path))+@"\"+Path.GetFileName(path);
            Box(id).Text=path.Length==0 ? hint : id=="Game"?display:Path.GetFileName(path);
            Box(id).ToolTip=path.Length==0?null:path;
        }

        void Render()
        {
            Text("Heading",T("黑暗之魂 3   局域网联机","Dark Souls III   /   LAN"));
            Btn("Lang").Content=T("English","简体中文");
            Btn("Help").Content=T("使用说明","Guide");
            UI<RadioButton>("PlayerA").Content=T("房主 A","Host A");
            UI<RadioButton>("PlayerB").Content=T("队友 B","Guest B");
            UI<StackPanel>("Installed").Visibility=Installed?Visibility.Visible:Visibility.Collapsed;
            UI<StackPanel>("Setup").Visibility=Installed?Visibility.Collapsed:Visibility.Visible;
            if (Installed)
            {
                Text("Location",Folder);
                Text("Next",Guest ? T("房主开好世界后，用灰色石质吊坠加入。","Use the Stone Pendant after the host opens the world.") :
                    T("私发 Invite.ds3lan 给队友。进入游戏后用紫色结晶吊坠开房。","Send Invite.ds3lan privately. Use the Crystalline Pendant to host."));
                Btn("Share").Visibility=Guest?Visibility.Collapsed:Visibility.Visible;
                Btn("Share").Content=T("定位邀请文件","Show invite");
                Btn("Browse").Content=T("打开目录","Open folder");
                Btn("Check").Content=T("检查文件","Check files");
                Btn("Test").Content=T("测试连接","Test link");
                Text("TestHint",T("测试时先退出游戏。两人同时点「测试连接」。本机双开需先装好 A 和 B。","Quit the game and click Test link on both PCs. For a local test, install both players first."));
                Btn("Go").Content=T("启动游戏","Play");
                Info(T("启动前请登录 Steam。","Sign in to Steam before starting."));
                return;
            }
            Btn("ChooseGame").Content=T("选择游戏…","Select game…");
            Btn("ChooseInvite").Content=T("选择邀请…","Select invite…");
            Btn("ChooseMod").Content=T("选择 ZIP…","Select ZIP…");
            Btn("Nexus").Content=T("从 Nexus Mods 下载","Get the mod on Nexus Mods");
            Btn("Parts").Content=T("离线目录","Offline files");
            UI<DockPanel>("InviteRow").Visibility=Guest?Visibility.Visible:Visibility.Collapsed;
            UI<StackPanel>("Network").Visibility=Guest?Visibility.Collapsed:Visibility.Visible;
            UI<Grid>("Addresses").Visibility=Mode==1?Visibility.Visible:Visibility.Collapsed;
            Text("GameTitle",T("原版游戏   1.15.2","Original game   1.15.2"));
            Field("Invite",invite,T("拖入房主的 Invite.ds3lan","Drop Invite.ds3lan here"));
            Field("Game",source,T("请选择 DarkSoulsIII.exe","Select DarkSoulsIII.exe"));
            Field("Mod",archive,T("拖入无缝联机原始 ZIP","Drop the original Seamless Co-op ZIP here"));
            Text("CopyHint",T("独立副本约占 25 GB，保存在本工具旁。","A separate copy needs about 25 GB next to this app."));
            Text("NetworkTitle",T("连接方式","Connection"));
            UI<ComboBoxItem>("Lan").Content=T("同一局域网","Same LAN");
            UI<ComboBoxItem>("Manual").Content=T("指定 IPv4 地址  /  Tailscale","Manual IPv4 addresses  /  Tailscale");
            UI<ComboBoxItem>("Local").Content=T("本机双开测试","Two instances on this PC");
            Text("HostIP",T("房主 A 的 IPv4","Host IPv4"));
            Text("PeerIP",T("队友 B 的 IPv4","Guest IPv4"));
            Text("NetHint",Guest?T("连接方式和房间密码取自邀请文件。","The invite supplies the network and room password."):
                Mode==0?T("同一网络内自动搜索房间。","Use LAN discovery on the same network."):
                Mode==1?T("异地时请填两端 Tailscale 中的 IPv4 地址。","For remote play use both Tailscale IPv4 addresses."):
                T("先安装 A，再选 B 安装第二份。两份共需约 50 GB。","Install A, then B. Allow 50 GB total."));
            UI<CheckBox>("Dlc").Content=T("两人都拥有并安装了两部 DLC","Both players own and have installed both DLCs");
            UI<CheckBox>("Online").Content=T("下载缺少的联机组件（约 20 MB）","Download missing LAN components (about 20 MB)");
            Btn("Go").Content=T("安装联机版","Install");
            Info(T("将安装到 ","Install to ")+Path.GetFileName(Folder)+@"\Game");
            if (Guest && invite!="")
            {
                try
                {
                    var input=Session.Read(invite,en);
                    Text("NetHint",input.Expansions?T("房主选择了两部 DLC。请确认后勾选下方选项。","The host selected both DLCs. Confirm below if you have them."):
                        T("房主使用基础版，请留空 DLC。","The host selected the base game. Leave DLC unchecked."));
                }
                catch (Exception ex) {Info(ex.Message,true);}
            }
        }

        void CheckResult(int code)
        {
            if (code==0) return;
            if (code==6) throw new IOException(T("未找到匹配的房间。请确认另一端也在测试，且双方使用同一邀请。","No match. Start both tests and use the same invitation."));
            if (code==7) throw new IOException(T("已进测试房间，未收到对方确认。请检查两边的网络。","The test room did not receive a peer confirmation."));
            throw new IOException(T("联机组件未完成测试，代码 ","Link test error ")+code);
        }

        void Test(string path,Session team,bool guest,CancellationToken token)
        {
            if (!team.Local) {CheckResult(LinkTest.Run(path,team,guest,token));return;}
            string a=Path.Combine(root,"Lan-A"),b=Path.Combine(root,"Lan-B");
            if (!Directory.Exists(a)||!Directory.Exists(b))
                throw new IOException(T("本机测试需要先装好 A 和 B。","Install A and B first."));
            var other=Installer.Verify(guest?a:b,!guest,en);
            if (team.Data()!=other.Data()) throw new IOException(T("两个目录来自不同邀请。","The two players have different invites."));
            var first=Task.Run(()=>LinkTest.Run(a,team,false,token));
            var second=Task.Run(()=>LinkTest.Run(b,team,true,token));
            Task.WaitAll(first,second);
            CheckResult(first.Result);
            CheckResult(second.Result);
        }

        static bool Running(string path)
        {
            foreach (var p in Process.GetProcessesByName("DarkSoulsIII"))
            {
                try
                {
                    if (path==null || String.Equals(p.MainModule.FileName,Path.Combine(path,@"Game\DarkSoulsIII.exe"),StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                catch (InvalidOperationException) {}
                finally {p.Dispose();}
            }
            return false;
        }

        async Task Act(string action)
        {
            if (running!=null) {running.Cancel();return;}
            string folder=Folder;
            bool guest=Guest, installed=Installed;
            string message="";
            bool error=false;
            running=new CancellationTokenSource();
            var token=running.Token;
            UI<StackPanel>("Inputs").IsEnabled=false;
            Btn("Go").Content=T("取消","Cancel");
            Btn("Go").IsDefault=false;
            try
            {
                Info(T("正在核对文件…","Checking files…"));
                if (!installed)
                {
                    bool dlc=UI<CheckBox>("Dlc").IsChecked==true;
                    if (!guest && Mode==1 && (String.IsNullOrWhiteSpace(Box("AddressA").Text)||String.IsNullOrWhiteSpace(Box("AddressB").Text)))
                        throw new IOException(T("请填两个 IPv4 地址。","Enter both IPv4 addresses."));
                    var team=guest ? Session.Read(invite,en) :
                        Session.Create(Mode==0?"":Mode==1?Box("AddressA").Text:"127.0.0.1",
                            Mode==0?"":Mode==1?Box("AddressB").Text:"127.0.0.1",dlc,en);
                    if (dlc!=team.Expansions) throw new IOException(T("DLC 选择需和房主一致。","The DLC setting must match the host."));
                    var job=new Installer{Root=root,Source=source,Archive=archive,Guest=guest,English=en,
                        Online=UI<CheckBox>("Online").IsChecked==true,Team=team,Cancel=token,
                        Status=s=>View.Dispatcher.Invoke(new Action(()=>Info(s)))};
                    await Task.Run(()=>job.Install());
                    message=T("安装完成。启动前请登录 Steam。","Installed. Sign in to Steam to play.");
                }
                else
                {
                    var team=await Task.Run(()=>Installer.Verify(folder,guest,en));
                    token.ThrowIfCancellationRequested();
                    if (action=="test")
                    {
                        if (Running(null)) throw new IOException(T("先退出游戏再测试连接。","Exit Dark Souls III before testing."));
                        Info(T("等待对方进入测试房间，约 45 秒…","Waiting for the other player, about 45 seconds…"));
                        await Task.Run(()=>Test(folder,team,guest,token));
                        message=T("测试房间已有两人，已双向确认。进游戏后仍需用吊坠联机。","Two players exchanged test messages. Use the pendants to meet in game.");
                    }
                    else if (action=="verify") message=T("组件、配置与游戏文件检查通过。","Components, settings and game files checked.");
                    else
                    {
                        if (Running(folder) || !team.Local && Running(null)) throw new IOException(T("游戏正在运行。","The game is already running."));
                        if (Process.GetProcessesByName("steam").Length==0) throw new IOException(T("请先打开 Steam 并登录。","Start Steam and sign in first."));
                        var game=Path.Combine(folder,"Game");
                        var start=new ProcessStartInfo(Path.Combine(game,"ds3sc_launcher.exe")){WorkingDirectory=game,UseShellExecute=false};
                        var tmp=Directory.CreateDirectory(Path.Combine(folder,"Runtime","Temp")).FullName;
                        start.EnvironmentVariables["TEMP"]=tmp;
                        start.EnvironmentVariables["TMP"]=tmp;
                        using (Process.Start(start)) {}
                        message=T("已启动加载器，请在标题画面核对 Seamless Co-op v0.1.1。","Launcher started. Look for Seamless Co-op v0.1.1 at the title screen.");
                    }
                }
            }
            catch (OperationCanceledException) {message=T("已取消。","Cancelled.");}
            catch (Exception e) {error=true;message=token.IsCancellationRequested?T("已取消。","Cancelled."):e.Message;}
            finally
            {
                running.Dispose();running=null;
                UI<StackPanel>("Inputs").IsEnabled=true;
                Btn("Go").IsDefault=true;
                Render();
                Info(message,error);
            }
        }
    }
}
