using System;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;

[assembly: AssemblyTitle("Big Dick Edition | Setup")]
[assembly: AssemblyProduct("Big Dick Edition")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyCompany("bigboys11111")]
class Window : Form {
#if REMOVE
    static readonly bool Remove=true;
#else
    static readonly bool Remove=false;
#endif
    static string docs=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    static string verb=Remove?"Uninstall":"Install";
    TextBox path=new TextBox(); Button browse=new Button(),run=new Button(),cancel=new Button();
    Label status;ProgressBar bar=new ProgressBar();bool busy;
    static string Detect(){
        string here=AppDomain.CurrentDomain.BaseDirectory;
        string[] roots={here,Path.GetFullPath(Path.Combine(here,@"..")),@"C:\Games\X-Men Origins Wolverine",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),@"Activision\X-Men Origins - Wolverine"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),@"Activision\X-Men Origins Wolverine")};
        foreach(string f in roots)if(File.Exists(Path.Combine(f,@"Binaries\Wolverine.exe")) && (!Remove || File.Exists(Path.Combine(f,Setup.Back,"active.json"))))return f;
        return "";
    }
    Label Line(string text,int x,int y,int w,int h,float points,bool bold=false){
        var l=new Label{Text=text,UseMnemonic=false,Font=new Font("Segoe UI",points,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=Color.FromArgb(39,40,44)};
        l.SetBounds(x,y,w,h);Controls.Add(l);return l;
    }
    public Window(){
        Text=verb+" Big Dick Edition";Font=new Font("Segoe UI",10);BackColor=Color.White;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(584,374);FormBorderStyle=FormBorderStyle.FixedDialog;
        MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;ShowIcon=false;
        var band=new Panel{BackColor=Color.FromArgb(29,29,33)};band.SetBounds(0,0,584,92);Controls.Add(band);
        var line=Line("X-MEN ORIGINS   /   WOLVERINE                                      WINDOWS     1.0",26,15,538,22,9,true);
        line.Parent=band;line.ForeColor=Color.FromArgb(252,189,71);
        line=Line((Remove?"Uninstall  ":"")+"Big Dick Edition",24,37,542,49,21,true);
        line.Parent=band;line.ForeColor=Color.White;
        Line(Remove?"Close the game. This restores the previous files from your backup.\nSaved games and personal presets stay in place.":
            "Close the game and select the folder containing Binaries and WGame.\nSetup checks your game files and backs them up before making changes.",26,110,535,52,10);
        Line("Game folder",26,167,520,24,10,true);
        path.SetBounds(28,195,424,30);path.Text=Detect();Controls.Add(path);
        browse.SetBounds(462,192,95,32);browse.Text="Browse...";Controls.Add(browse);browse.Click+=(s,e)=>{
            using(var dlg=new OpenFileDialog{Title="Choose Wolverine.exe in the Binaries folder",Filter="Wolverine.exe|Wolverine.exe",FileName="Wolverine.exe",CheckFileExists=true}){
                if(dlg.ShowDialog()==DialogResult.OK)path.Text=Setup.Normalize(dlg.FileName);
            }
        };
        status=Line(Remove?"Keep the backup until setup confirms the restore.":"Adults only    /    Includes nudity and sexual content",26,240,535,32,9);
        status.ForeColor=Color.FromArgb(92,92,98);
        bar.SetBounds(28,276,527,5);bar.Style=ProgressBarStyle.Marquee;bar.Visible=false;Controls.Add(bar);
        cancel.Text="Close";cancel.SetBounds(290,307,110,39);Controls.Add(cancel);cancel.Click+=(s,e)=>Close();CancelButton=cancel;
        run.Text=verb;run.SetBounds(412,307,145,39);run.Font=new Font("Segoe UI",10,FontStyle.Bold);
        run.BackColor=Color.FromArgb(150,33,38);run.ForeColor=Color.White;run.FlatStyle=FlatStyle.Flat;run.FlatAppearance.BorderSize=0;
        Controls.Add(run);run.Click+=Go;FormClosing+=(s,e)=>{e.Cancel=busy;};
    }
    async void Go(object sender,EventArgs args){
        string folder=path.Text;busy=true;bar.Visible=true;browse.Enabled=path.Enabled=run.Enabled=cancel.Enabled=false;
        try {
            var setup=new Setup(folder,docs,step=>BeginInvoke((Action)(()=>status.Text=step)));
            await Task.Run(()=>setup.Execute(Remove));
            string msg=Remove?"Previous files restored. Your backups have been retained.":"Installed and verified. Launch the game normally and press F6 when Logan is visible.\n\nKeep the extracted folder for Uninstall.exe.";
            if(!Remove && !File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"SysWOW64","d3dx9_43.dll")))
                msg+="\n\nMissing d3dx9_43.dll. Install Microsoft's DirectX End-User Runtimes (June 2010) before playing.";
            if(setup.notes.Count>0)msg+="\n\n"+String.Join("\n",setup.notes);
            MessageBox.Show(this,msg,Text,MessageBoxButtons.OK,MessageBoxIcon.Information);busy=false;Close();
        } catch(Exception e){
            status.Text=verb+" stopped.";MessageBox.Show(this,e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            busy=false;bar.Visible=false;browse.Enabled=path.Enabled=run.Enabled=cancel.Enabled=true;
        }
    }
    [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread] static int Main(string[] args) {
        if(args.Length>0) {
            if((args.Length!=2 && args.Length!=4)||args[0]!="--game" || (args.Length==4&&args[2]!="--documents"))return 2;
            try {new Setup(args[1],args.Length==4?args[3]:docs,Console.WriteLine).Execute(Remove);return 0;}
            catch(Exception e){Console.Error.WriteLine(e.ToString());return 1;}
        }
        SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Window());return 0;
    }
}
