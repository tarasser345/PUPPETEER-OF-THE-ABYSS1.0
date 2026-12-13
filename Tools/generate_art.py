from PIL import Image, ImageDraw
from pathlib import Path
import numpy as np

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Art'
out.mkdir(parents=True,exist_ok=True)
ink='#141018'
ivory='#e8d9bc'
gold='#c29a53'
def poly(d,pts,fill,outline=ink,width=4):
 d.polygon(pts,fill); d.line(pts+[pts[0]],fill=outline,width=width,joint='curve')
def oval(d,box,fill,outline=ink,width=4):
 d.ellipse(box,fill,outline,width)
def rect(d,box,fill,outline=ink,width=3):
 d.rectangle(box,fill,outline,width)
def head(d,x,y,w,h,color=ivory,eyes='#e6c25d',crack=False):
 oval(d,(x-w/2,y-h/2,x+w/2,y+h/2),color,ink,8)
 oval(d,(x-w*.34,y-h*.13,x-w*.08,y+h*.13),ink,ink,1)
 oval(d,(x+w*.08,y-h*.13,x+w*.34,y+h*.13),ink,ink,1)
 for xx in (x-w*.21,x+w*.21):oval(d,(xx-6,y-7,xx+6,y+7),eyes,eyes,1)
 d.arc((x-w*.18,y+h*.13,x+w*.18,y+h*.32),15,165,fill='#4e3c3c',width=3)
 if crack:d.line([(x+5,y-h*.48),(x+16,y-h*.18),(x+1,y+4),(x+23,y+h*.2),(x+18,y+h*.42)],fill='#f3bc4b',width=5)
from character_art import generate
generate()
im=Image.new('RGBA',(240,420));d=ImageDraw.Draw(im);d.rounded_rectangle((12,8,228,413),radius=34,fill='#422d38',outline=gold,width=8);rect(d,(28,62,212,295),'#201c28',gold,5);head(d,120,145,83,101,ivory);oval(d,(79,207,161,289),'#8bafa9',gold,5);oval(d,(103,219,131,245),'#eff1c4',None,1);rect(d,(28,318,212,396),'#745440',gold,5);oval(d,(101,342,139,380),gold,ink,3);im.save(out/'oracle.png')
im=Image.new('RGBA',(240,390));d=ImageDraw.Draw(im);d.rounded_rectangle((8,5,232,385),radius=89,fill='#29212d',outline=gold,width=9);d.rounded_rectangle((25,22,215,379),radius=68,fill='#4d303b',outline='#ae8148',width=5);d.line((120,31,120,375),fill=gold,width=3);oval(d,(99,192,116,213),gold,ink,3);oval(d,(125,192,142,213),gold,ink,3);im.save(out/'door.png')
im=Image.new('RGBA',(200,300));d=ImageDraw.Draw(im);poly(d,[(40,284),(160,284),(142,255),(131,163),(69,163),(58,255)],'#675344',gold,5);oval(d,(38,37,162,171),'#29232c',gold,5);poly(d,[(100,54),(144,104),(100,155),(56,104)],'#b68c4d',ink,3);im.save(out/'monument.png')
rng=np.random.default_rng(4);a=np.zeros((360,640,4),np.uint8);n=rng.integers(0,255,(360,640),dtype=np.uint8);a[:,:,:3]=n[:,:,None];a[:,:,3]=rng.integers(0,80,(360,640),dtype=np.uint8);Image.fromarray(a,'RGBA').save(out/'grain.png')
