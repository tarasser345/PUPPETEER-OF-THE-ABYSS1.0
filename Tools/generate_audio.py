import numpy as np
import wave, math
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Audio'
out.mkdir(parents=True,exist_ok=True)
rate=22050
themes={
'menu':(61,[0,3,7,10],.85),
'warehouse':(52,[0,2,7,10],.9),
'lobby':(57,[0,3,7,9],.75),
'opera':(45,[0,3,7,11],.76),
'circus':(60,[0,3,6,8],.55),
'attic':(48,[0,1,6,10],.98),
'workshop':(64,[0,3,5,8],.68),
'ice':(61,[0,2,5,9],.84),
'return':(50,[0,3,6,10],.95),
'office':(43,[0,3,7,10],.7),
'ending':(57,[0,3,7,12],1.05)
}
def freq(n):return 440*2**((n-69)/12)
def write(name,a):
 a=np.clip(a,-1,1)
 with wave.open(str(out/(name+'.wav')),'wb') as w:
  w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes((a*32767).astype('<i2').tobytes())
def note(a,start,duration,n,amp,profile):
 i=int(start*rate); k=min(int(duration*rate),len(a)-i)
 if k<=0:return
 t=np.arange(k)/rate; f=freq(n)
 env=np.minimum(t/.045,1)*np.minimum((duration-t)/.09,1)*np.exp(-t*(1.2 if profile!='organ' else .1))
 s=np.sin(2*np.pi*f*t)
 if profile=='organ':s+=.34*np.sin(2*np.pi*f*2*t)+.17*np.sin(2*np.pi*f*3*t)
 elif profile=='bell':s+=.28*np.sin(2*np.pi*f*2.79*t)*np.exp(-t*4)
 elif profile=='flute':s+=.11*np.sin(2*np.pi*f*2*t)
 else:s+=.23*np.sin(2*np.pi*f*2*t)*np.exp(-t*3)
 a[i:i+k]+=s*env*amp
for k,(root,scale,beat) in themes.items():
 for fight in (False,True):
  b=beat*(.66 if fight else 1)
  length=b*16
  a=np.zeros(int(length*rate))
  profile='organ' if k=='opera' else 'bell' if k in ('workshop','ice','menu','ending') else 'flute' if k=='return' else 'piano'
  for i in range(16):
   chord=scale[(i//4)%4]
   melody=scale[[0,2,1,3,0,1,3,2,2,0,3,1,0,3,1,0][i]]
   note(a,i*b,b*.92,root+12+melody,.095 if fight else .07,profile)
   if i%2==0:note(a,i*b,b*1.75,root-12+chord,.086 if fight else .06,'organ')
   if fight:
    note(a,i*b+b*.49,b*.41,root+melody+7,.06,profile)
    t=np.arange(int(b*.4*rate))/rate;start=int(i*b*rate);end=min(start+len(t),len(a)); t=t[:end-start]
    a[start:end]+=.13*np.sin(2*np.pi*(52*t-21*t*t))*np.exp(-t*23)
   elif i%4==0:note(a,i*b,b*3.65,root+chord,.06,'organ')
  n=int(.05*rate);a[:n]*=np.linspace(0,1,n);a[-n:]*=np.linspace(1,0,n)
  write(k+('_fight' if fight else ''),a)
rng=np.random.default_rng(42)
for i in range(7):
 duration=[.19,.13,.2,.28,.25,.42,.62][i]
 t=np.arange(int(rate*duration))/rate
 f=[150,300,90,65,45,430,110][i]
 sweep=[-190,180,220,-95,-40,250,-70][i]
 signal=.26*np.sin(2*np.pi*(f*t+sweep*t*t))*np.exp(-t*8)+rng.normal(0,.12 if i in (0,2,3,4) else .025,len(t))*np.exp(-t*16)
 signal*=np.minimum(t/.007,1)*np.minimum((duration-t)/.05,1)
 write('sfx'+str(i),signal)
