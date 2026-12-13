from PIL import Image, ImageDraw, ImageFilter, ImageFont
import random, math
from pathlib import Path
import numpy as np

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Art'
out.mkdir(parents=True,exist_ok=True)
ink='#141018'
ivory='#e8d9bc'
gold='#c29a53'
pal={
'warehouse':('#292632','#50433f','#987357'),
'lobby':('#301a29','#672e3d','#c59b57'),
'opera':('#271b31','#673540','#ce9e54'),
'circus':('#2c2533','#775143','#bda261'),
'attic':('#121824','#353343','#8b9391'),
'workshop':('#33292f','#6b4739','#b28b58'),
'ice':('#242e40','#56748a','#c0d9cf'),
'return':('#1b1724','#48293b','#b09055'),
'office':('#1d1524','#572c39','#cea05a')
}
def mix(a,b,f):
 a=tuple(int(a[i:i+2],16) for i in (1,3,5)); b=tuple(int(b[i:i+2],16) for i in (1,3,5))
 return tuple(int(x*(1-f)+y*f) for x,y in zip(a,b))
def poly(d,pts,fill,outline=ink,width=4):
 d.polygon(pts,fill); d.line(pts+[pts[0]],fill=outline,width=width,joint='curve')
def oval(d,box,fill,outline=ink,width=4):
 d.ellipse(box,fill,outline,width)
def rect(d,box,fill,outline=ink,width=3):
 d.rectangle(box,fill,outline,width)
def light(img,x,y,r,col):
 arr=np.zeros((img.height,img.width,4),dtype=np.uint8)
 yy,xx=np.ogrid[:img.height,:img.width]; alpha=np.maximum(0,1-np.sqrt((xx-x)**2+(yy-y)**2)/r)**2
 arr[:,:,:3]=col;arr[:,:,3]=(alpha*125).astype(np.uint8)
 img.alpha_composite(Image.fromarray(arr,'RGBA'))
def grain(img,seed,amount=5):
 rand=np.random.default_rng(seed); a=np.asarray(img).copy()
 noise=rand.normal(0,amount,a.shape[:2]).astype(np.int16)
 a[:,:,:3]=np.clip(a[:,:,:3].astype(np.int16)+noise[:,:,None],0,255).astype(np.uint8)
 return Image.fromarray(a)
def bg(theme):
 base,wall,accent=pal[theme]; rng=random.Random(theme)
 im=Image.new('RGBA',(1280,720));d=ImageDraw.Draw(im)
 for y in range(720):
  v=(math.sin(y/720*math.pi)*.45+.08)
  d.line((0,y,1280,y),fill=mix(base,wall,v))
 for x in range(-180,1450,235):
  rect(d,(x+9,34,x+220,540),mix(base,wall,.23),mix(base,accent,.31),3)
  d.arc((x+19,18,x+210,250),180,360,fill=accent,width=3)
  d.line((x+19,134,x+19,530),fill=accent,width=2)
  d.line((x+210,134,x+210,530),fill=accent,width=2)
  for y in range(150,500,62):
   for xx in range(x+40,x+200,52):
    d.polygon([(xx,y-9),(xx+7,y),(xx,y+9),(xx-7,y)],outline=mix(wall,accent,.45))
  rect(d,(x,0,x+19,575),base,mix(wall,accent,.6),2)
  rect(d,(x+4,0,x+15,575),mix(base,wall,.5))
  rect(d,(x-12,525,x+34,570),wall,accent,3)
  rect(d,(x-12,0,x+34,35),wall,accent,3)
 if theme in ('warehouse','attic','workshop'):
  for i in range(18):
   x=rng.randrange(1280);y=rng.randrange(385,535);w=rng.randrange(45,155);h=rng.randrange(38,95)
   rect(d,(x,y,x+w,y+h),mix(base,wall,.7),ink,4)
   d.line((x+8,y+9,x+w-9,y+h-8),fill=mix(wall,accent,.5),width=4); d.line((x+w-7,y+5,x+7,y+h-5),fill=mix(wall,accent,.35),width=3)
  for x in range(90,1280,240):
   rect(d,(x,105,x+163,355),base,ink,4)
   for y in (175,250,327):
    d.line((x,y,x+165,y),fill=accent,width=6)
    for b in range(5):
     xx=x+8+b*29;hh=rng.randrange(20,55)
     rect(d,(xx,y-hh,xx+20,y-3),mix(wall,accent,rng.random()*.55),ink,2)
 if theme in ('opera','office','lobby','return'):
  for x in range(85,1280,330):
   rect(d,(x,157,x+205,321),base,accent,4)
   d.arc((x-8,116,x+213,290),180,360,fill=accent,width=4)
   for i in range(9):d.line((x+i*23,170,x+i*23,318),fill=mix(base,accent,.32),width=3)
   d.polygon([(x-15,328),(x+220,328),(x+200,364),(x+5,364)],fill=wall,outline=accent,width=4)
   d.line((x,338,x+198,338),fill=accent,width=4)
 if theme=='opera':
  for x in range(500,810,25):
   h=150+abs(650-x)//2
   rect(d,(x,445-h,x+13,445),mix(wall,accent,.6),ink,2)
  rect(d,(475,445,825,527),wall,accent,4)
 if theme=='circus':
  for x in range(-200,1500,220):
   poly(d,[(640,0),(x,570),(x+120,570)],mix(base,wall,.55),mix(wall,accent,.4),2)
  for x in range(30,1280,64):
   y=108+int(38*math.sin(x/170));oval(d,(x,y,x+10,y+14),accent,ink,1)
  oval(d,(850,270,1120,545),None,accent,13)
  for x in [90,390,760,1100]: rect(d,(x,510,x+130,569),wall,accent,4)
 if theme=='ice':
  for x in range(70,1280,260):
   for k in range(5):
    yy=160+k*48
    poly(d,[(x+85,yy-45),(x+110,yy),(x+85,yy+45),(x+60,yy)],mix(base,accent,.38),accent,2)
   poly(d,[(x,570),(x+35,388),(x+68,570)],mix(wall,accent,.6),accent,3)
 if theme=='attic':
  for x in range(0,1280,160):
   d.line((x,0,640,290),fill='#49414a',width=12)
  for x in (80,370,970,1230):
   for a in range(0,180,18):
    r=145;d.line((x,30,x+math.cos(math.radians(a))*r,30+math.sin(math.radians(a))*r),fill='#716b79',width=1)
   for r in (35,75,115):d.arc((x-r,30-r,x+r,30+r),0,180,fill='#716b79',width=1)
 if theme=='office':
  for x in range(130,1220,210):
   rect(d,(x,170,x+120,267),wall,accent,5);rect(d,(x+12,182,x+108,255),'#aa9273',accent,2)
   for k in range(5):d.line((x+23,196+k*10,x+97,196+k*10),fill='#584a42',width=2)
  for x in (200,440,690,950):
   d.line((x,0,x,292),fill=accent,width=2);oval(d,(x-18,241,x+18,281),ivory,ink,3)
   poly(d,[(x-12,283),(x-27,366),(x+25,366),(x+14,283)],ink)
 for x in (160,640,1120):
  light(im,x,190,230,(230,181,97) if theme!='ice' else (145,205,232))
  d=ImageDraw.Draw(im)
  d.line((x,0,x,121),fill=accent,width=3)
  d.arc((x-52,112,x+52,166),0,180,fill=accent,width=5)
  for xx in (x-42,x,x+42):
   d.line((xx,135,xx,166),fill=accent,width=4);oval(d,(xx-5,117,xx+5,138),'#f4dca0',accent,1)
 rect(d,(0,548,1280,720),base,ink,4)
 for k in range(-15,27):
  d.line((640+k*28,552,640+k*140,720),fill=mix(base,accent,.23),width=2)
 for y in (558,574,602,643,700):d.line((0,y,1280,y),fill=mix(base,accent,.3),width=2)
 d.rectangle((0,0,1280,720),outline=ink,width=10)
 return grain(im,11,3)
for theme in pal:bg(theme).save(out/(theme+'.png'))
im=Image.new('RGBA',(1280,720),'#161725');d=ImageDraw.Draw(im)
for y in range(720):d.line((0,y,1280,y),fill=mix('#111522','#3b384a',y/720))
oval(d,(929,37,1089,197),'#b6b5bf','#8a8796',2)
for i in range(14):
 x=440+i*60; h=120+(i*63%180)
 rect(d,(x,470-h,x+70,595),'#14141e','#272432',2)
for i in range(5):
 x=570+i*135
 poly(d,[(x,268),(x+76,160),(x+152,268),(x+144,582),(x,582)],'#302832','#15111a',5)
 for yy in (295,399):
  d.rounded_rectangle((x+27,yy,x+110,yy+81),radius=35,fill='#14131d',outline='#867050',width=4)
  d.line((x+68,yy,x+68,yy+81),fill='#695440',width=3)
  d.line((x+28,yy+44,x+110,yy+44),fill='#695440',width=3)
poly(d,[(565,263),(916,111),(1268,263)],'#45313a','#ba9154',7)
rect(d,(600,265,1230,329),'#421f30','#c29a53',5)
font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSerif-Bold.ttf',35)
d.text((914,297),'PUPPETEER',font=font,fill='#d8b575',anchor='mm')
for x in (600,1200):
 light(im,x,458,180,(255,206,112));d=ImageDraw.Draw(im)
 rect(d,(x-3,445,x+3,607),'#1a1720',gold,1)
 poly(d,[(x-18,443),(x-12,410),(x+12,410),(x+18,443)],'#d8bb79',gold,2)
rect(d,(560,582,1279,720),'#201d28','#161420',3)
for x in range(550,1400,95):d.line((x,585,x-75,720),fill='#3f3743',width=3)
for y in (602,640,690):d.line((560,y,1280,y),fill='#3f3743',width=2)
grain(im,17,4).save(out/'menu.png')
def sprite():
 return Image.new('RGBA',(384,512),(0,0,0,0))
def limb(d,a,b,c,color,width=34):
 d.line([a,b,c],fill=ink,width=width+8,joint='curve')
 d.line([a,b,c],fill=color,width=width,joint='curve')
 for x,y in (a,b):oval(d,(x-width*.36,y-width*.36,x+width*.36,y+width*.36),color,ink,3)
def head(d,x,y,w,h,color=ivory,eyes='#e6c25d',crack=False):
 oval(d,(x-w/2,y-h/2,x+w/2,y+h/2),color,ink,8)
 oval(d,(x-w*.34,y-h*.13,x-w*.08,y+h*.13),ink,ink,1)
 oval(d,(x+w*.08,y-h*.13,x+w*.34,y+h*.13),ink,ink,1)
 for xx in (x-w*.21,x+w*.21):oval(d,(xx-6,y-7,xx+6,y+7),eyes,eyes,1)
 d.arc((x-w*.18,y+h*.13,x+w*.18,y+h*.32),15,165,fill='#4e3c3c',width=3)
 if crack:d.line([(x+5,y-h*.48),(x+16,y-h*.18),(x+1,y+4),(x+23,y+h*.2),(x+18,y+h*.42)],fill='#f3bc4b',width=5)
def hat(d,x,y,w,color):
 rect(d,(x-w*.25,y-57,x+w*.25,y+6),color,ink,6)
 d.line((x-w*.24,y-5,x+w*.24,y-5),fill=gold,width=7)
 oval(d,(x-w*.43,y-6,x+w*.43,y+15),color,ink,5)
def hero(frame):
 im=sprite();d=ImageDraw.Draw(im); x=185;y=120
 stride=[0,28,43,10,0,30][frame]
 poly(d,[(157,212),(91,385),(136,458),(267,469),(302,377),(234,201)],'#20202a',ink,8)
 limb(d,(170,335),(143-stride,405),(139-stride,477),'#362c36',27)
 limb(d,(212,335),(231+stride,410),(232+stride,477),'#362c36',27)
 oval(d,(105-stride,466,162-stride,497),'#15131b',ink,5);oval(d,(203+stride,466,264+stride,497),'#15131b',ink,5)
 poly(d,[(142,204),(229,204),(265,345),(214,393),(163,370),(117,331)],'#262633',ink,8)
 poly(d,[(161,209),(192,248),(220,209),(209,323),(180,323)],'#8f6e55',ink,3)
 poly(d,[(136,195),(192,235),(245,195),(264,259),(208,335),(126,272)],'#17161e',ink,6)
 d.line([(135,207),(192,235),(246,207)],fill=gold,width=5)
 head(d,x,y,143,170,'#e8e2d2','#ffd151',True)
 d.arc((124,49,248,195),95,265,fill='#b8ac9a',width=4)
 arm=(295,242) if frame==3 else (269,145) if frame==4 else (263,320)
 limb(d,(213,242),(250,267),arm,'#292631',26);oval(d,(arm[0]-13,arm[1]-13,arm[0]+13,arm[1]+13),ivory,ink,3)
 if frame==3:
  d.line((arm[0],arm[1],382,211),fill='#f7df97',width=9);d.line((arm[0]-11,arm[1]-20,arm[0]+8,arm[1]+21),fill=gold,width=8)
 elif frame==4:oval(d,(arm[0]-10,arm[1]-10,arm[0]+10,arm[1]+10),'#ffc63d',gold,2)
 else:d.line((arm[0],arm[1],331,429),fill='#d5cbb0',width=6)
 limb(d,(150,240),(116,277),(103,320),'#1e1b25',31);rect(d,(91,309,112,370),'#423b42',ink,4)
 return im
for f in range(6):hero(f).save(out/f'hero{f}.png')
def foe(kind,frame,boss=False):
 im=sprite();d=ImageDraw.Draw(im)
 colors=['#6d4c59','#3f425b','#a66065','#302630','#9a674e','#8ba5b7','#938995','#302435','#4b3d4c']
 col=colors[kind%9]; eye='#d84343' if boss else '#c9a45b'
 if boss and kind in (3,4):
  for i in range(4):
   yy=240+i*30
   for sign in (-1,1):
    limb(d,(192,yy),(192+sign*(92+frame*5),yy-56+i*5),(192+sign*(157-i*4),440+i%2*20),col,20)
  oval(d,(95,220,288,455),col,ink,8)
  for i in range(5):d.arc((115+i*9,250+i*14,270-i*7,420-i*5),160,330,fill='#79636a',width=3)
  head(d,192,173,120,105,'#3b333c',eye)
  if kind==4:
   hat(d,192,100,140,ink)
   for xx in (165,220):oval(d,(xx-23,151,xx+23,198),ink,gold,4)
  else:
   for xx in range(140,250,25):oval(d,(xx,155,xx+12,170),eye,ink,2)
  return im
 clown=boss and kind==2
 giant=boss and kind in (1,6,7)
 ballerina=boss and kind==5 or not boss and kind==6
 bodywidth=130 if clown else 64 if ballerina else 90
 center=192
 for sign in (-1,1):
  xx=center+sign*bodywidth*.35
  limb(d,(xx,337),(xx+sign*(30+frame*8),410),(xx+sign*44,478),col,30 if clown else 20)
  oval(d,(xx+sign*44-31,464,xx+sign*44+31,502),'#312a32',ink,5)
 if clown:oval(d,(45,210,339,438),col,ink,8)
 else:poly(d,[(center-bodywidth,208),(center+bodywidth,208),(center+bodywidth+10,365),(center,410),(center-bodywidth-10,365)],col,ink,8)
 if ballerina:
  poly(d,[(191,277),(112,387),(41,369),(102,301),(190,259),(282,301),(343,369),(272,387)],'#bdd1dc',ink,5)
  for x in range(92,300,39):d.line((191,277,x,365),fill='#e0e5da',width=4)
 else:
  poly(d,[(150,211),(191,273),(229,211),(210,330),(175,330)],'#dac9ae',ink,4)
  poly(d,[(183,236),(199,236),(208,307),(191,330),(174,307)],'#4a2939',ink,3)
 for i in range(3):oval(d,(188,337+i*17,197,346+i*17),gold,ink,2)
 for sign in (-1,1):
  xx=center+sign*bodywidth*.72
  bend=(xx+sign*(60 if giant else 40),245 if frame==1 else 320)
  end=(center+sign*(160 if giant else 137),180 if frame==1 else 378 if frame==0 else 285)
  limb(d,(xx,235),bend,end,col,38 if clown else 29)
  oval(d,(end[0]-24,end[1]-22,end[0]+24,end[1]+22),ivory if kind!=7 else '#2e2630',ink,5)
  if giant:
   for j in range(4):d.line((end[0]-20+j*12,end[1],end[0]-36+j*13,end[1]+55),fill=ivory if kind==6 else '#45353a',width=8)
 if clown:
  for sign in (-1,1):
   for i in range(5):oval(d,(192+sign*72-27,65+i*19,192+sign*72+27,119+i*19),['#b66861','#c7a768','#6f8980'][i%3],ink,3)
 facecol='#272331' if boss and kind in (1,7) else '#e3d6c0'
 head(d,192,129,129 if clown else 109,144,facecol,eye if kind!=7 else '#ffe168',kind==7)
 if clown:oval(d,(174,126,210,162),'#bf333d',ink,4);d.arc((145,139,239,206),5,175,fill='#a83549',width=8)
 if boss and kind==0:
  poly(d,[(145,86),(139,59),(164,42),(220,53),(246,85),(218,74),(202,92)],'#cbb591',ink,4)
  for xx in (154,231):d.line((xx,0,xx,212),fill='#a89372',width=3)
 elif ballerina:
  oval(d,(144,52,240,85),'#79564d',ink,3)
  poly(d,[(154,82),(154,55),(179,72),(192,40),(207,72),(232,55),(232,82)],gold,ink,4)
 else:hat(d,192,60,160 if giant else 115,col)
 if boss and kind==1:oval(d,(200,111,242,151),None,gold,5);d.line((240,151,245,225),fill=gold,width=3)
 if boss and kind==6:
  for y in (267,288,311,335):d.line((139,y,243,y),fill=ivory,width=8)
  rect(d,(180,303,207,333),gold,ink,3);oval(d,(185,292,204,311),None,gold,4)
 if boss and kind==7:
  poly(d,[(115,209),(63,455),(321,455),(267,209),(225,271),(159,271)],'#19151f',ink,7)
  d.arc((163,130,222,177),0,180,fill='#ffcc43',width=7)
 return im
for i in range(8):
 for f in range(3):foe(i,f,True).save(out/f'boss{i}_{f}.png')
for i in range(9):
 for f in range(3):foe(i,f).save(out/f'enemy{i}_{f}.png')
im=Image.new('RGBA',(160,190));d=ImageDraw.Draw(im);head(d,80,94,135,165,ivory,'#ffd151',True);im.save(out/'mask.png')
im=Image.new('RGBA',(240,420));d=ImageDraw.Draw(im);d.rounded_rectangle((12,8,228,413),radius=34,fill='#422d38',outline=gold,width=8);rect(d,(28,62,212,295),'#201c28',gold,5);head(d,120,145,83,101,ivory);oval(d,(79,207,161,289),'#8bafa9',gold,5);oval(d,(103,219,131,245),'#eff1c4',None,1);rect(d,(28,318,212,396),'#745440',gold,5);oval(d,(101,342,139,380),gold,ink,3);im.save(out/'oracle.png')
im=Image.new('RGBA',(240,390));d=ImageDraw.Draw(im);d.rounded_rectangle((8,5,232,385),radius=89,fill='#29212d',outline=gold,width=9);d.rounded_rectangle((25,22,215,379),radius=68,fill='#4d303b',outline='#ae8148',width=5);d.line((120,31,120,375),fill=gold,width=3);oval(d,(99,192,116,213),gold,ink,3);oval(d,(125,192,142,213),gold,ink,3);im.save(out/'door.png')
im=Image.new('RGBA',(200,300));d=ImageDraw.Draw(im);poly(d,[(40,284),(160,284),(142,255),(131,163),(69,163),(58,255)],'#675344',gold,5);oval(d,(38,37,162,171),'#29232c',gold,5);poly(d,[(100,54),(144,104),(100,155),(56,104)],'#b68c4d',ink,3);im.save(out/'monument.png')
rng=np.random.default_rng(4);a=np.zeros((360,640,4),np.uint8);n=rng.integers(0,255,(360,640),dtype=np.uint8);a[:,:,:3]=n[:,:,None];a[:,:,3]=rng.integers(0,80,(360,640),dtype=np.uint8);Image.fromarray(a,'RGBA').save(out/'grain.png')
