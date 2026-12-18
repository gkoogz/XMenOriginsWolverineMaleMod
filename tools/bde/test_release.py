"""Integration test. Requires hash-matched original game packages and local PC texture cache. Never runs the game."""
import sys,shutil,hashlib,tempfile,subprocess,json,os,stat,uuid
from pathlib import Path as P
package,original,game=map(lambda s:P(s).resolve(),sys.argv[1:4])
m=json.loads((package/'manifest.json').read_text())
root=package.parent/('test '+uuid.uuid4().hex[:7])
target=root/'My Games (x86)'/'Wolverine'
docs=root/'My Documents'
cook=target/'WGame/CookedPC'
b=target/'Binaries'
backup=target/'WGame/ModBackups/Big Dick Edition'
active=backup/'active.json'
doc=docs/'Wolverine/WGame/Config/WCheckpoints.ini'
ini=target/'WGame/Config/DefaultCheckpoints.ini'
cache=cook/'coalesced.tfc'
def digest(p):
 with p.open('rb') as f:
  h=hashlib.sha256()
  for c in iter(lambda:f.read(524288),b''):h.update(c)
  return h.hexdigest()
def put(p,x):
 p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(x)
def check(name,good=True,folder=None,source=package,reason=None):
 # Match an Explorer launch. Do not inherit a PowerShell 7 host's incompatible modules.
 env={k:v for k,v in os.environ.items() if k.upper()!='PSMODULEPATH'}
 result=subprocess.run(['powershell.exe','-NoProfile','-NonInteractive','-ExecutionPolicy','RemoteSigned',
                        '-File',str(source/(name+'.ps1')),'-GamePath',str(folder or target),'-Documents',str(docs)],
                       env=env,capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW,timeout=120)
 if result.returncode!=(0 if good else 1):
  print(result.stdout.decode(errors='replace'),result.stderr.decode(errors='replace'),result.returncode)
  raise RuntimeError(name)
 if not good:
  message=result.stderr.decode(errors='replace').split('\n')[0][:190]
  print('Guard:',message)
  if reason: assert reason in message, message
def snap():
 return {p.relative_to(root).as_posix():(digest(p),p.stat().st_mode) for p in root.rglob('*') if p.is_file() and p!=cache and backup not in p.parents}
def same(old):
 now=snap()
 assert old==now,[k for k in set(old)|set(now) if old.get(k)!=now.get(k)]
def verify():
 assert active.is_file()
 for name,key,_,out in m['patches']:assert digest(target/key)==out,key
 assert digest(b/'d3d9.dll')==m['installedRuntime']
 assert digest(b/'MenuBranding/title-and-blood.png')==m['menu']
 assert b'mOutfit=CH_Wolverine_Natural' in ini.read_bytes() and b'mOutfit=CH_Wolverine_Natural' in doc.read_bytes()
 for name,h in m['files'].items():
  if name.endswith('.wbx') or name in ('d3d9.dll','TeachingFluid.ini','TankCameraPresets.txt'):continue
  f=(b/'MenuBranding'/name if name=='edition-stamp.png' else b/name)
  assert digest(f)==h,f
 print('All installed runtime, texture, audio, menu, package and movie hashes match.')
put(b/'Wolverine.exe',b'fixture only')
for name,key,before,after in m['patches']:
 path=target/key;path.parent.mkdir(exist_ok=True,parents=True);shutil.copyfile(original/path.name,path)
 assert digest(path)==before
 path.chmod(stat.S_IREAD)
shutil.copyfile(game/'WGame/CookedPC/Startup_int.xxx',cook/'Startup_int.xxx')
with (game/'WGame/CookedPC/coalesced.tfc').open('rb') as f,cache.open('wb') as out:
 for _,_,_,at,count,_,_ in m['textures']:
  if count:
   f.seek(at);out.seek(at);out.write(f.read(count))
put(ini,b'[Outfit]\r\nmOutfit=CH_Wolverine_Tank\r\n; \xfe\n');ini.chmod(stat.S_IREAD)
put(doc,b'mOutfit=CH_Wolverine_Alkali\n')
put(docs/'Wolverine/WGame/SaveData/Save1',b'unchanged')
before=snap()
print('Fixture',root)
check('Install',folder=b/'Wolverine.exe');verify()
for n in ['TankCameraPresets.txt','TeachingFluid.ini']:assert digest(b/n)==m['files'][n]
check('Install',False)
check('Uninstall');same(before)
print('PASS clean install, duplicate prevention, read-only and exact rollback')
if '--quick' not in sys.argv:
 check('Uninstall',False)
 # Mutations happen only in our own disposable duplicate, never in the supplied download.
 damaged=root/'extracted [copy]'
 shutil.copytree(package,damaged)
 for name,reason in [('manifest.json','Checksum error'),('Setup/Patch.cs','Checksum error'),('Data/WGame.wbx','Missing or damaged')]:
  item=damaged/name
  saved=item.read_bytes()
  put(item,saved+b'corrupt')
  prior=snap()
  check('Install',False,source=damaged,reason=reason)
  same(prior)
  put(item,saved)
 print('PASS corrupt manifest, source and data blocked before installation')
 put(b/'d3d9.dll',b'other mod');prior=snap();check('Install',False);same(prior);(b/'d3d9.dll').unlink()
 cp=cook/'WGame.xxx';cp.chmod(stat.S_IWRITE);put(cp,b'conflict');prior=snap();check('Install',False);same(prior)
 for name,key,_,after in m['patches'][:3]:
  path=target/key;path.chmod(stat.S_IWRITE);shutil.copyfile(game/key,path);assert digest(path)==after
 if len(sys.argv)>4 and not sys.argv[4].startswith('--'):shutil.copyfile(sys.argv[4],b/'d3d9.dll')
 for n in ['TeachingFluid.ini','WolverineLive.ini','TankCameraPresets.txt','WolverineIdle/custom-01.wav','TeachingAudio/Phase1/test.wav','SharedBody-normal.dds']:
  put(b/n,b'custom')
 before=snap();check('Install',folder=b);verify()
 for n in ['TeachingFluid.ini','WolverineLive.ini','TankCameraPresets.txt','TeachingAudio/Phase1/test.wav']:assert (b/n).read_bytes()==b'custom'
 stamp=b/'MenuBranding/edition-stamp.png';saved=stamp.read_bytes();put(stamp,b'modified');prior=snap();check('Uninstall',False);same(prior);put(stamp,saved)
 prev=next((active.parent/json.loads(active.read_text(encoding='utf-8-sig'))['Id']).glob('*.bak'))
 orig=prev.read_bytes();put(prev,b'damaged');prior=snap();check('Uninstall',False);same(prior);put(prev,orig)
 check('Uninstall');same(before)
 print('PASS patched upgrade, settings, personal audio, conflict and damaged backup protection, exact rollback')
 check('Install');check('Uninstall');same(before);print('PASS reinstall')
# Remove only temporary test files, never a supplied location or linked directory.
assert root.resolve().parent==package.parent and root.name.startswith('test ') and (b/'Wolverine.exe').read_bytes()==b'fixture only'
for path in sorted(root.rglob('*'),key=lambda q:-len(q.parts)):
 assert root in path.resolve().parents
 if path.is_file():path.chmod(stat.S_IWRITE);path.unlink()
 else:path.rmdir()
root.rmdir()
