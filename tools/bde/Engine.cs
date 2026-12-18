using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using System.Linq;

public class Manifest {
    public Dictionary<string,string> files {get;set;}
    public string[][] patches {get;set;}
    public object[][] textures {get;set;}
    public string installedRuntime {get;set;}
    public string menu {get;set;}
}
public class Entry {
    public string Key {get;set;}
    public string Before {get;set;}
    public string After {get;set;}
    public int Attr {get;set;}
    public long Utc {get;set;}
    public bool Preference {get;set;}
    [ScriptIgnore] public string Input;
}
public class Receipt {
    public string Id {get;set;}
    public string Folder {get;set;}
    public string Documents {get;set;}
    public List<Entry> Files {get;set;}
}
public class Setup {
    public const string Back=@"WGame\ModBackups\Big Dick Edition";
    public const string Doc=@"Wolverine\WGame\Config\WCheckpoints.ini";
    const string Ini="WGame/Config/DefaultCheckpoints.ini", Menu="Binaries/MenuBranding/title-and-blood.png";
    const string Proxy="Binaries/d3d9.dll";
    const string B2="4f4900a5e70ce9bb127b46c3d7fe57ef74ffeace8a5ae704d3da1eff6e2ba9a3";
    const string B1="fed0695979d6da9d0c7b21466ff9e1f36009e496687e89a552aa443737c1b71d";
    string game,docs,backup,current,temp,dir,package;
    Manifest m;
    JavaScriptSerializer json=new JavaScriptSerializer();
    Dictionary<string,string> paths=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    Action<string> progress;
    public List<string> notes=new List<string>();
    public static string Hex(byte[] b){return BitConverter.ToString(b).Replace("-","").ToLowerInvariant();}
    public static string Sha(byte[] b,int start=0,int count=-1){using(var h=new SHA256Cng())return Hex(h.ComputeHash(b,start,count<0?b.Length:count));}
    public static string Sha(string path){using(var h=new SHA256Cng())using(var f=File.OpenRead(path))return Hex(h.ComputeHash(f));}
    static string Hash(string path){return File.Exists(path)?Sha(path):"";}
    static void Require(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
    static string Join(string a,string b){return Path.GetFullPath(Path.Combine(a,b));}
    static string Target(string name){return name=="edition-stamp.png"?"Binaries/MenuBranding/"+name:"Binaries/"+name;}
    public static string Normalize(string path) {
        if(String.IsNullOrWhiteSpace(path)) return "";
        string s=Path.GetFullPath(path.Trim().Trim('"')).TrimEnd('\\');
        if(File.Exists(s))s=Path.GetDirectoryName(s);
        if(String.Equals(Path.GetFileName(s),"Binaries",StringComparison.OrdinalIgnoreCase))s=Path.GetDirectoryName(s);
        return s;
    }
    static void CheckPath(string file,string boundary) {
        string path=file;
        while(!String.Equals(path,boundary,StringComparison.OrdinalIgnoreCase)) {
            Require(path!=null,"Invalid installation path.");
            if(File.Exists(path)||Directory.Exists(path))
                Require((File.GetAttributes(path)&FileAttributes.ReparsePoint)==0,"Linked subfolder or file detected. Restore a regular file at "+path);
            path=Path.GetDirectoryName(path);
        }
    }
    public Setup(string root,string folder,string userDocs,Action<string> report) {
        package=Path.GetFullPath(root);
        progress=report;game=Normalize(folder);docs=String.IsNullOrEmpty(userDocs)?"":Path.GetFullPath(userDocs).TrimEnd('\\');
        Require(game.Length>2 && File.Exists(Join(game,@"Binaries\Wolverine.exe")) && Directory.Exists(Join(game,"WGame/CookedPC")),
            "Select the Wolverine folder containing Binaries and WGame.");
        string exe=Join(game,@"Binaries\Wolverine.exe");
        foreach(var process in Process.GetProcessesByName("Wolverine"))using(process) {
            try {
                Require(!String.Equals(process.MainModule.FileName,exe,StringComparison.OrdinalIgnoreCase),"Close Wolverine before continuing.");
            } catch(InvalidOperationException) { /* Already exited. */ }
            catch(System.ComponentModel.Win32Exception) {
                // When Windows restricts process details, require exclusive access.
                try {using(File.Open(exe,FileMode.Open,FileAccess.Read,FileShare.None)){}}
                catch(IOException) {throw new IOException("Close Wolverine before continuing.");}
            }
        }
        backup=Join(game,Back);current=Join(backup,"active.json");
        CheckPath(current,game);
        string manifest=Join(package,"manifest.json");
        var contents=File.ReadAllBytes(manifest);
        Require(Sha(contents)=="a791765b2d6ac62e5d328c72cd45a59b916ff98a7d5112c2e838520e1d2a86dc","Manifest checksum failed. Extract the archive again.");
        m=json.Deserialize<Manifest>(Encoding.UTF8.GetString(contents));
        foreach(var spec in m.patches)paths[spec[1]]=Join(game,spec[1]);
        foreach(string name in m.files.Keys)if(!name.EndsWith(".wbx"))paths[Target(name)]=Join(game,Target(name));
        paths[Menu]=Join(game,Menu);paths[Ini]=Join(game,Ini);
        if(docs.Length>2)paths["Documents"]=Join(docs,Doc);
        foreach(var x in paths)CheckPath(x.Value,x.Key=="Documents"?docs:game);
    }
    string Payload(string name){return Join(package,"Data/"+name);}
    string Backup(Entry e){return Join(dir,Sha(Encoding.UTF8.GetBytes(e.Key))+".bak");}
    string Stage(){return Join(temp,Guid.NewGuid().ToString("N"));}
    void Add(List<Entry> list,string key,string input,bool preference=false) {
        string path=paths[key],before=Hash(path),after=Sha(input);
        Require(!Directory.Exists(path),"A folder blocks the file "+path);
        if(before==after)return;
        list.Add(new Entry{Key=key,Before=before,After=after,Input=input,Preference=preference,
            Attr=before==""?0:(int)File.GetAttributes(path),Utc=before==""?0:File.GetLastWriteTimeUtc(path).Ticks});
    }
    List<Entry> Plan(){
        Require(!File.Exists(current),"This installation already has a backup. Run Uninstall.ps1 before reinstalling.");
        string proxy=Hash(paths[Proxy]);
        Require(proxy=="" || proxy==m.installedRuntime || proxy==B2 || proxy==B1,
            "Another d3d9.dll is installed. Move it out of Binaries or uninstall its mod first. Your files have not been changed.");
        progress("Verifying the download and game version...");
        foreach(var pair in m.files)
            Require(Hash(Payload(pair.Key))==pair.Value,"Missing or damaged Data\\"+pair.Key+". Extract the entire archive again.");
        var list=new List<Entry>();
        string start=null;
        foreach(var spec in m.patches) {
            string key=spec[1],path=paths[key],h=Hash(path);
            if(h!=spec[3]) {
                if(spec[0]=="Loading.wbx" && h!=spec[2]) {notes.Add("Kept the existing loading screen.");continue;}
                Require(h==spec[2],"Unsupported or missing game file "+key+". Restore the original Windows PC file and retry.");
                string patch=Stage();
                WolverinePatchCodec.Apply(path,Payload(spec[0]),patch);
                Require(Sha(patch)==spec[3],"Patch verification failed for "+key);
                Add(list,key,patch); path=patch;
            }
            if(spec[0]=="WStart.wbx")start=path;
        }
        progress("Reading outfit textures from your game...");
        string dll=Stage();
        File.WriteAllBytes(dll,Stock.Complete(Join(game,"WGame/CookedPC"),File.ReadAllBytes(Payload("d3d9.dll")),m));
        string title=Stage();WolverinePatchCodec.Apply(start,Payload("Menu.wbx"),title);
        Require(Sha(title)==m.menu,"Menu patch verification failed.");Add(list,Menu,title);
        foreach(string name in m.files.Keys) {
            if(name.EndsWith(".wbx")||name=="d3d9.dll")continue;
            bool pref=name=="TeachingFluid.ini" || name=="TankCameraPresets.txt";
            string key=Target(name);
            if(pref && File.Exists(paths[key]))continue;
            Add(list,key,Payload(name),pref);
        }
        Encoding latin=Encoding.GetEncoding(28591);
        foreach(string key in new[]{Ini,"Documents"}) {
            if(!paths.ContainsKey(key)||!File.Exists(paths[key]))continue;
            string prev=latin.GetString(File.ReadAllBytes(paths[key]));
            string next=Regex.Replace(prev,@"(?m)^([ \t]*mOutfit[ \t]*=[ \t]*)CH_Wolverine_[A-Za-z0-9_]+([ \t]*\r?)$","$1CH_Wolverine_Natural$2");
            if(prev!=next) {string file=Stage();File.WriteAllBytes(file,latin.GetBytes(next));Add(list,key,file);}
        }
        Add(list,Proxy,dll);
        Require(list.Count!=0,"The files already match this version. No installation was needed.");
        return list;
    }
    // Replace each file on its own volume. The last complete receipt survives interruption.
    static void Write(string target,string source,string expected,FileAttributes attr,long ticks) {
        string parent=Path.GetDirectoryName(target);Directory.CreateDirectory(parent);
        string tmp=Join(parent,".bde-"+Guid.NewGuid().ToString("N")+".tmp");
        try {
            File.Copy(source,tmp);File.SetAttributes(tmp,FileAttributes.Normal);
            Require(Sha(tmp)==expected,"File changed while copying "+target);
            if(File.Exists(target)) {
                var old=File.GetAttributes(target);
                File.SetAttributes(target,old&~FileAttributes.ReadOnly);
                try { File.Replace(tmp,target,null,true); }
                catch { File.SetAttributes(target,old);throw; }
            } else File.Move(tmp,target);
            if(ticks!=0)File.SetLastWriteTimeUtc(target,new DateTime(ticks,DateTimeKind.Utc));
            File.SetAttributes(target,attr==0?FileAttributes.Normal:attr);
            Require(Sha(target)==expected,"Write verification failed for "+target);
        } finally {if(File.Exists(tmp))File.Delete(tmp);}
    }
    void Restore(Receipt receipt,bool recovery) {
        Guid guid;
        Require(Guid.TryParseExact(receipt.Id,"N",out guid) && receipt.Files!=null && receipt.Files.Count>0,"Invalid backup record.");
        dir=Join(backup,receipt.Id);CheckPath(dir,game);
        Require(!receipt.Files.Any(e=>e.Key=="Documents")||String.Equals(docs,receipt.Documents,StringComparison.OrdinalIgnoreCase),
            "Run Uninstall under the Windows account used to install the mod.");
        var keep=new HashSet<string>();
        foreach(var e in receipt.Files) {
            Require(paths.ContainsKey(e.Key),"Unknown backup entry.");
            string h=Hash(paths[e.Key]);
            if(e.Before!="") {
                CheckPath(Backup(e),game);
                Require(Hash(Backup(e))==e.Before,"Damaged backup for "+e.Key+". Keep the backup folder and restore its original files.");
            }
            if(h!=e.Before && h!=e.After && h!="") {
                if(e.Preference) {keep.Add(e.Key);notes.Add("Kept edited "+Path.GetFileName(e.Key)+".");continue;}
                throw new IOException("Another tool changed "+paths[e.Key]+". Move that file aside and run Uninstall again. Your backup is intact.");
            }
        }
        foreach(var e in receipt.Files.AsEnumerable().Reverse()) {
            if(keep.Contains(e.Key))continue;
            string path=paths[e.Key],h=Hash(path);
            if(h==e.Before)continue;
            Require(h==""||h==e.After,"File changed during restore. Run Uninstall again.");
            if(e.Before!="")Write(path,Backup(e),e.Before,(FileAttributes)e.Attr,e.Utc);
            else {File.SetAttributes(path,FileAttributes.Normal);File.Delete(path);}
            Require(Hash(path)==e.Before,"Could not restore "+e.Key);
        }
        File.Move(current,Join(dir,recovery?"recovered.json":"restored.json"));
    }
    public void Execute(bool remove) {
        using(var mutex=new System.Threading.Mutex(false,@"Local\WolverineBDE10")) {
            bool taken=false;
            try {
                try {taken=mutex.WaitOne(0);} catch(System.Threading.AbandonedMutexException){taken=true;}
                Require(taken,"Another copy of Setup is already open.");
                if(remove) {
                    progress("Checking your backups and restoring files...");
                    Require(File.Exists(current),"No active Big Dick Logan or Big Dick Edition backup in that game folder.");
                    Restore(json.Deserialize<Receipt>(File.ReadAllText(current)),false);return;
                }
                temp=Path.Combine(Path.GetTempPath(),"BDE-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
                var list=Plan();
                progress("Backing up original files...");
                var rec=new Receipt{Id=Guid.NewGuid().ToString("N"),Folder=game,Documents=docs,Files=list};
                dir=Join(backup,rec.Id);Directory.CreateDirectory(dir);
                foreach(var e in list)if(e.Before!=""){
                    File.Copy(paths[e.Key],Backup(e));
                    Require(Sha(Backup(e))==e.Before,"Backup verification failed for "+e.Key);
                }
                string pending=Join(dir,"pending.json");File.WriteAllText(pending,json.Serialize(rec));File.Move(pending,current);
                try {
                    int i=0;
                    foreach(var e in list) {
                        progress("Installing and checking file "+(++i)+" of "+list.Count+"...");
                        Require(Hash(paths[e.Key])==e.Before,"A game file changed. Please close the game.");
                        Write(paths[e.Key],e.Input,e.After,(FileAttributes)e.Attr,0);
                    }
                } catch(Exception err) {
                    try {Restore(rec,true);}
                    catch(Exception rollback) {throw new IOException(err.Message+"\nKeep your backup and run Uninstall again.\n"+rollback.Message);}
                    throw new IOException(err.Message+"\nPrevious files restored.");
                }
            } finally {
                if(temp!=null && Directory.Exists(temp))try {
                    foreach(var file in Directory.GetFiles(temp))File.Delete(file);
                    Directory.Delete(temp);
                } catch(IOException){}
                if(taken)mutex.ReleaseMutex();
            }
        }
    }
}
