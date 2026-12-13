from pathlib import Path
from collections import Counter
import re, json, wave, struct, sys

root=Path(__file__).resolve().parents[1]
assets=root/'Assets'
errors=[]
def check(condition,message):
 if not condition:errors.append(message)
data=(assets/'Scripts/TheatreData.cs').read_text()
rooms=[]
pattern=r'new Room\("([^"]+)", "([^"]+)", (\d+), (-?\d+), (-?\d+), (\d+), (true|false)(?:, (-?\d+))?'
for name,theme,width,nxt,boss,mobs,rest,trial in re.findall(pattern,data):
 rooms.append(dict(name=name,theme=theme,width=int(width),next=int(nxt),boss=int(boss),mobs=int(mobs),rest=rest=='true',trial=int(trial or '-1')))
check(len(rooms)==23,'23 rooms required')
check(sorted(r['boss'] for r in rooms if r['boss']>=0)==list(range(8)),'boss roster')
check(sorted(r['trial'] for r in rooms if r['trial']>=0)==list(range(5)),'trial roster')
for i,r in enumerate(rooms):
 check(r['next']==-1 or 0<=r['next']<len(rooms),'invalid exit '+str(i))
 check(r['width']>=1280,'room narrower than camera '+str(i))
 check((assets/'Resources/Art'/f"{r['theme']}.png").exists(),'missing background '+r['theme'])
 for suffix in ('','_fight'):
  check((assets/'Resources/Audio'/f"{r['theme']}{suffix}.wav").exists(),'missing music '+r['theme'])
route=[0,1,2,3,4,5,6,7,3,8,9,10,3,11,12,13,14,15,16,3,17,18,19,3,20,21,22]
installed=0;relics=set();defeated=set();key=False
for a,b in zip(route,route[1:]):
 if rooms[a]['boss']>=0:
  boss=rooms[a]['boss'];defeated.add(boss)
  if boss in (1,2,4,5):relics.add((1,2,4,5).index(boss))
  if boss==6:key=True
 if a==3:
  if installed in relics:installed+=1
  req={4:0,8:1,11:2,14:2,17:3,20:4}
  check(0 in defeated and b in req and installed>=req.get(b,999),'locked hub route '+str(b))
 elif a==21:check(key,'office key missing')
 else:check(rooms[a]['next']==b,'bad route '+str(a)+' '+str(b))
check(installed==4,'all relics installed')
check(set(route)==set(range(23)),'campaign coverage incomplete')
for i in range(6):check((assets/'Resources/Art'/f'hero{i}.png').exists(),'hero sprite '+str(i))
for i in range(8):
 for f in range(3):check((assets/'Resources/Art'/f'boss{i}_{f}.png').exists(),'boss sprite missing')
for i in range(9):
 for f in range(3):check((assets/'Resources/Art'/f'enemy{i}_{f}.png').exists(),'enemy sprite missing')
for name in ('menu','oracle','monument','door','mask','grain'):
 check((assets/'Resources/Art'/f'{name}.png').exists(),'missing UI art '+name)
for p in (assets/'Resources/Audio').glob('*.wav'):
 with wave.open(str(p),'rb') as w:
  check(w.getnframes()>0 and w.getnchannels()==1 and w.getframerate()==22050,'bad audio '+p.name)
for p in (assets/'Resources/Art').glob('*.png'):
 with p.open('rb') as f:
  check(f.read(8)==b'\x89PNG\r\n\x1a\n','bad png '+p.name)
guid_map={}
for p in assets.rglob('*.meta'):
 m=re.search(r'^guid: ([0-9a-f]{32})$',p.read_text(),re.M)
 check(m is not None,'missing GUID '+str(p))
 if m:
  check(m.group(1) not in guid_map,'duplicate GUID '+str(p))
  guid_map[m.group(1)]=p
for p in assets.rglob('*'):
 if not p.name.endswith('.meta'):
  check(Path(str(p)+'.meta').exists(),'missing meta '+str(p))
for p in [assets/'Scenes/Theatre.unity',assets/'Resources/Balance.asset',root/'ProjectSettings/EditorBuildSettings.asset']:
 for g in re.findall(r'guid: ([0-9a-f]{32})',p.read_text()):
  check(g in guid_map,'broken serialized reference '+str(p))
for p in assets.rglob('*.cs'):
 source=p.read_text()
 stripped=re.sub(r'"(?:\\.|[^"\\])*"','""',source)
 check(not re.search(r'//|/\*',stripped),'code comment '+p.name)
 stack=[]
 for token in re.findall(r'[{}()\[\]]',stripped):
  if token in '{([':stack.append(token)
  elif not stack or stack.pop()!='{(['['})]'.index(token)]:errors.append('unbalanced delimiter '+p.name);break
 check(not stack,'unclosed delimiter '+p.name)
manifest=json.loads((root/'Packages/manifest.json').read_text())
check('com.unity.modules.imgui' in manifest['dependencies'],'missing IMGUI module')
asset=(assets/'Resources/Balance.asset').read_text()
for field,n in [('bossHealth',8),('upgradePrices',8)]:
 m=re.search(field+r': ([0-9a-f]+)',asset)
 check(bool(m) and len(bytes.fromhex(m.group(1)))==n*4,'invalid serialized '+field)
check(not errors,'validation failed')
if errors:
 print('\n'.join(errors));sys.exit(1)
print('OK: 23 rooms, 8 boss encounters, 5 trials, 4 relic gates, complete campaign route, valid resource headers and Unity GUID references, balanced C# delimiters, no C# comments.')
