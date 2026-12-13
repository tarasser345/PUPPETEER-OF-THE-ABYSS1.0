from pathlib import Path
from math import hypot
from tempfile import TemporaryDirectory
import subprocess

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "Assets/Resources/Art"
INK = "#19141c"
GOLD = "#d5ab62"
EDGE = "#f3d9a2"
CREAM = "url(#porcelain)"
DARK = "url(#velvet)"
BRASS = "url(#brass)"
WOOD = "url(#walnut)"
PALE = "#f6e8ce"


def gradient(name, colors, radial=False):
    tag = "radialGradient" if radial else "linearGradient"
    axes = 'cx="34%" cy="24%" r="80%"' if radial else 'x1="0%" y1="0%" x2="95%" y2="68%"'
    stops = "".join(f'<stop offset="{position}%" stop-color="{color}"/>' for position, color in colors)
    return f'<{tag} id="{name}" {axes}>{stops}</{tag}>'


def path(shape, fill, stroke=INK, width=2):
    return f'<path d="{shape}" fill="{fill}" stroke="{stroke}" stroke-width="{width}" stroke-linecap="round" stroke-linejoin="round"/>'


def line(shape, color, width=1.5):
    return path(shape, "none", color, width)


def oval(x, y, rx, ry, fill, stroke=INK, width=1.5):
    return f'<ellipse cx="{x}" cy="{y}" rx="{rx}" ry="{ry}" fill="{fill}" stroke="{stroke}" stroke-width="{width}"/>'


def group(items, transform=""):
    return '<g transform="' + transform + '">' + "".join(items) + '</g>'


def screw(x, y, r=4):
    return oval(x,y,r,r,BRASS,INK,1) + line(f'M{x-r*.45} {y+r*.4}l{r*.9} {-r*.8}',"#66453d",1)


def segment(a, b, wa, wb, fill):
    x,y=a; u,v=b; length=max(1,hypot(u-x,v-y)); nx=(y-v)/length; ny=(u-x)/length
    def mark(k,w):
        return f'{x+(u-x)*k+nx*w:.2f} {y+(v-y)*k+ny*w:.2f}'
    shape=f'M{mark(0,wa*.58)} Q{mark(.14,wa*1.25)} {mark(.33,wa)} L{mark(.89,wb)} Q{mark(1.09,0)} {mark(.94,-wb)} L{mark(.22,-wa)} Q{mark(-.06,-wa*.68)} {mark(0,wa*.58)}Z'
    return path(shape,fill)+line(f'M{mark(.14,wa*.73)} Q{mark(.34,wa*.8)} {mark(.83,wb*.44)}',"#c29b80",.95)


def limb(a,b,c,upper,lower,width):
    return ''.join([segment(a,b,width,width*.67,upper),screw(*b,width*.69),
                    segment(b,c,width*.69,width*.42,lower),screw(*c,width*.45)])


def glove(x,y,angle=0,fill=CREAM):
    return group([path("M-7 -4 Q-4 -9 1 -7 L6 -5 Q9 -4 9 0 L6 9 Q5 12 3 10 L3 6 Q1 13 -1 10 L0 5 Q-3 11 -5 8 L-3 2 Q-9 5 -10 1Z",fill),
                  line("M-3 -4 Q0 -2 5 -3 M1 -2 L-1 2","#ac8c7c",1)],f'translate({x} {y}) rotate({angle})')


def shoe(x,y,flip=False,pointe=False):
    shape="M-5 -13 Q2 -17 6 -11 L8 0 Q7 9 3 12 Q-2 12 -5 3Z" if pointe else "M-8 -15 Q-2 -18 6 -13 L7 -4 Q14 1 17 2 Q20 6 16 8 L-10 8 Q-14 3 -9 -6Z"
    return group([path(shape,"url(#leather)"),line("M-6 -5 Q0 -7 5 -5",GOLD,1.3)],f'translate({x} {y}) scale({-1 if flip else 1} 1)')


def mask(hero=False, mime=False, shadow=False, eyes="#ffe38c"):
    shapes=[path("M-25 -23 Q-21 -38 -3 -38 Q17 -39 26 -20 Q28 -12 23 0 Q20 10 16 19 Q10 27 3 32 Q-4 30 -14 22 Q-28 9 -30 -5 Q-30 -17 -25 -23Z",DARK if shadow else CREAM,INK,2.7),
            line("M-23 -17 Q-19 -31 -7 -32", "#746374" if shadow else "#fff6e2",2.3),
            line("M-24 0 Q-21 17 -8 23", "#554452" if shadow else "#b78f7c",1.3)]
    for x,s in [(-14,1),(12,-1)]:
        shapes.append(group([path("M-10 -4 Q-4 -9 8 -5 Q8 3 1 6 Q-5 8 -10 -4Z","#211c26",INK,1),
                             oval(0,0,3.8,4.7,eyes,"none"),oval(-.9,-1.7,1.25,1.5,"#fff8cd","none")],f'translate({x} -5) scale({s} 1)'))
    shapes.extend([line("M1 -3 L-2 7 Q0 9 4 7","#af8872" if not shadow else "#73534c",1.35),
                   path("M-5 14 Q1 16 8 12 Q4 20 -3 17Z",eyes if shadow else "#76515a","none")])
    if hero:shapes.append(line("M13 -34 l-6 10 7 6 -5 10 7 9 -5 7 3 8", "#f7b947",2.2))
    if mime:shapes.extend([path("M-15 4l-3 9 5 -4Z","#352735","none"),line("M-16 11 Q-1 28 16 8","#8d3448",2)])
    return group(shapes)


def top_hat(x,y,scale=1,tilt=-8):
    return group([path("M-24 -44 Q-4 -50 20 -46 L15 -11 L-17 -10Z",DARK),path("M-19 -18 Q-2 -14 16 -18 L16 -10 Q-2 -7 -18 -11Z","url(#wine)",INK,1),
                  path("M-32 -11 Q-20 -9 -2 -12 Q25 -16 29 -12 Q27 -6 15 -4 Q-15 2 -32 -7Z",DARK),
                  line("M-18 -42 Q-8 -46 7 -44","#887683",1.7),line("M-25 -8 Q-6 -4 19 -10",GOLD,1)],f'translate({x} {y}) rotate({tilt}) scale({scale})')


def embroidery(x,y,s=1):
    return group([line("M0 0 C-11 -7 -13 -14 -7 -17 Q-3 -19 -3 -13 Q-1 -18 3 -17 Q10 -16 5 -10 Q0 -4 0 0 M-1 -2 Q-13 -2 -15 -10 M0 -2 Q8 -5 9 -12",GOLD,1.3),oval(-1,-22,1.4,1.4,EDGE,"none")],f'translate({x} {y}) scale({s})')


def make_hero(frame):
    stride=[-3,13,22,10,0,22][frame]
    sway=[0,3,-7,7,-4,12][frame]
    back=[(108,210),(99-stride,246),(102-stride,286)]
    front=[(119,208),(127+stride,246),(135+stride,284)]
    if frame==2:back=[(108,210),(86,227),(77,247)];front=[(123,202),(157,222),(145,252)]
    if frame==5:back=[(103,210),(75,235),(52,255)];front=[(120,209),(154,221),(175,250)]
    fig=[limb(*back,WOOD,WOOD,8),shoe(*back[-1],True),limb(*front,WOOD,WOOD,9),shoe(*front[-1])]
    body=[path("M90 140 Q83 164 69 189 Q53 215 26 229 Q48 236 70 219 Q53 239 41 244 Q65 245 89 226 L114 238 L140 210 L144 159Z","url(#plum)"),
          path("M96 143 Q118 137 136 153 Q143 167 140 189 L153 222 L130 219 L121 239 L104 216 L76 228 Q94 186 91 169Z",DARK),
          path("M105 142 L124 142 L132 160 L117 190 L98 163Z",CREAM),
          path("M99 142 L111 160 L118 183 L96 170 L101 163 L91 155Z","url(#plum)"),
          path("M130 143 L121 161 L117 183 L138 160 L131 158 L137 151Z","url(#plum)"),
          line("M90 190 Q99 197 119 193",GOLD,2.1),
          path("M114 144 Q105 150 113 155 L119 158 L126 149 L119 144Z","url(#wine)"),
          path("M116 154 L123 155 L124 174 L118 180 L114 174Z","url(#wine)"),
          line("M87 215 Q65 231 53 234 M103 210 L107 219","#a88b85",1.35),
          embroidery(90,208,.72),screw(123,184,2),screw(121,198,2)]
    armend=(157,177) if frame!=3 else (169,164)
    if frame==4:armend=(143,121)
    if frame==5:armend=(163,187)
    body.extend([limb((128,151),(141,170),armend,DARK,WOOD,8),glove(*armend,-28)])
    ax,ay=armend
    if frame!=4:
        point=(232,140) if frame==3 else (193,232) if frame!=5 else (216,206)
        body.extend([path(f'M{ax+3} {ay-2} L{point[0]} {point[1]} L{ax+6} {ay+2}Z',"#e6d9cd","#5c5356",.95),
                     line(f'M{ax-5} {ay-8} Q{ax+18} {ay-3} {ax+9} {ay+8}',BRASS,3.2)])
    body.extend([limb((93,152),(78,175),(84,197),DARK,DARK,10),
                 group([path("M-8 -8 L8 -8 L8 16 L-7 16Z","url(#steel)"),path("M-8 9 L8 9 L8 14 L-8 14Z",BRASS,INK,1)],"translate(84 199) rotate(13)"),
                 path("M84 135 Q67 126 80 96 Q79 77 103 66 Q121 55 146 68 Q139 70 146 75 Q157 85 156 99 Q152 118 139 133 L115 148Z",DARK),
                 group([mask(True)],"translate(119 105) rotate(7) scale(1.03 1)"),
                 path("M77 128 Q92 140 106 139 L125 151 L110 157 L99 149 L75 150Z","url(#plum)"),
                 line("M78 131 Q89 142 106 143 L117 150",GOLD,1.7)])
    fig.append(group(body,f'rotate({sway} 110 206)'))
    if frame==5:return group(fig,"translate(3 35) rotate(14 105 205)")
    return group(fig)


def headpiece(kind):
    if kind in ("richter","master","mime","puppeteer","opera"):return top_hat(-1,-28,.91 if kind!="puppeteer" else 1.15)
    if kind in ("christian","lobby","warehouse","return"):
        return group([path("M-29 -19 Q-32 -39 -16 -43 L19 -40 Q28 -36 28 -28 L18 -22Z","url(#cloth)"),
                      path("M-29 -22 Q-11 -35 22 -28 L31 -25 Q13 -18 -6 -20 L-25 -15Z",DARK),
                      line("M-26 -24 Q-6 -34 22 -28",GOLD,2),screw(2,-32,3)])
    if kind in ("marie","ice"):
        return group([oval(-17,-34,14,12,"url(#walnut)"),path("M-26 -19 Q-30 -40 -5 -44 Q12 -45 24 -30 Q9 -34 3 -29 Q-10 -18 -26 -19Z",WOOD),
                      path("M-18 -32 L-23 -46 L-11 -40 L-6 -54 L2 -39 L14 -49 L12 -33 Q-3 -28 -18 -32Z",BRASS),
                      oval(-5,-41,2.8,4,"#9de2db",INK,.8)])
    if kind in ("bonnie","circus"):
        return group([path("M-38 -5 Q-54 -3 -49 -16 Q-56 -28 -44 -33 Q-45 -45 -32 -43 Q-21 -41 -23 -25Z","url(#wine)"),
                      path("M19 -21 Q23 -41 34 -35 Q45 -36 45 -25 Q56 -18 45 -9 Q48 3 30 4Z","url(#cloth)"),
                      top_hat(0,-29,.5,16)])
    if kind=="workshop":return group([path("M-27 -12 Q-42 -47 -15 -34 Q0 -43 14 -33 Q41 -48 27 -12 L13 -22 L-11 -22Z","url(#cloth)")])
    if kind in ("attic","office"):return group([path("M-30 -18 Q-31 -39 -9 -44 Q11 -46 26 -31 L39 -23 L17 -25 L6 -19 L-7 -29 L-20 -17Z",DARK)])
    return ""


def jacket(kind):
    cloak=kind in ("richter","puppeteer","mime","office","opera","return")
    if kind=="puppeteer":
        return group([path("M-24 -23 Q-39 -21 -40 4 Q-43 41 -60 86 Q-39 79 -26 70 L-33 86 L-9 73 L1 85 L13 70 L37 86 L32 68 L52 75 Q35 38 32 2 Q32 -17 19 -23Z",DARK),
                      path("M-12 -20 L13 -21 L12 -2 L-2 17 L-15 -1Z",CREAM),
                      path("M-34 -21 Q-23 -29 -16 -22 Q-15 -5 0 15 Q-10 13 -24 7 L-19 -1Z","url(#trim)"),
                      path("M29 -22 Q19 -27 13 -22 Q12 -3 -1 16 L21 1 L16 -3Z","url(#trim)"),
                      line("M-32 -19 L-20 -2 L-25 6 L-2 15 M27 -20 L18 -3 L21 1 L2 14",GOLD,1.3),
                      line("M-28 15 Q-34 51 -48 75 M16 17 Q18 43 29 66","#7c6373",1.3),
                      embroidery(-32,65,.93),embroidery(25,65,.7),screw(-1,15,3.2)])
    if kind=="mime":
        bands=[path(f"M-22 {y} Q-2 {y+5} 22 {y-1} L21 {y+4} Q0 {y+10} -22 {y+6}Z",DARK,"none") for y in (-7,4,15,26)]
        return group([path("M-24 -16 Q-6 -22 22 -16 Q28 -2 22 17 L19 35 L-19 35 Q-21 7 -24 -16Z",CREAM),*bands,
                      path("M-20 33 Q0 39 20 33 L23 65 L7 73 L1 51 L-10 72 L-24 64Z",DARK),
                      path("M-21 30 Q1 35 21 29 L20 37 Q0 42 -20 36Z","url(#wine)"),screw(0,36,3.1)])
    if kind in ("bonnie","circus"):
        return group([path("M-25 -14 Q-45 -8 -47 24 Q-52 57 -25 70 Q-1 83 29 66 Q50 52 43 23 Q35 -7 19 -12Z","url(#cloth)"),
                      path("M-26 -9 Q-32 31 -21 65 L-12 69 Q-25 34 -16 -12Z","url(#wine)"),
                      path("M17 -13 Q38 25 19 69 L29 65 Q45 29 25 -10Z","url(#wine)"),
                      path("M-31 -10 L-22 -21 L-10 -13 L-2 -22 L8 -13 L19 -19 L30 -8 L25 0 L13 -3 L6 5 L-3 0 L-14 5 L-19 -2 L-30 0Z",CREAM),
                      oval(0,19,4,4,BRASS),oval(2,36,5,5,BRASS),oval(0,52,5,5,BRASS),embroidery(-29,50,.6)])
    if kind in ("marie","ice"):
        petals=[path(f'M0 37 Q{p*.6} 43 {p} {71-abs(p)*.18} Q{p*.83} 79 {p*.6} 68Z',"url(#silk)","#465764",1) for p in [-48,-35,-22,-9,10,23,37,48]]
        return group([path("M-24 -15 Q-16 -23 -9 -9 Q-1 2 6 -7 Q14 -20 23 -15 Q27 -5 15 13 Q7 25 14 39 L-13 39 Q-9 24 -18 12Z","url(#silk)"),
                      path("M-13 31 Q0 38 14 31 L18 40 L-17 42Z",BRASS),*petals,embroidery(0,25,.75)])
    coat=path("M-22 -17 Q-34 -14 -31 4 L-23 27 Q-26 46 -43 79 Q-23 77 -7 62 L-1 71 L8 60 L29 78 L25 56 L40 68 Q28 35 23 21 L29 2 Q30 -12 19 -17Z","url(#cloth)")
    shapes=[coat,path("M-11 -18 L10 -18 L15 -4 L1 24 L-12 0Z",CREAM),
            path("M-23 -13 L-11 -18 L1 23 L-17 7 L-14 2 L-22 0Z","url(#trim)"),
            path("M17 -15 L25 -10 L14 3 L17 7 L1 24 L9 -10Z","url(#trim)"),
            line("M-23 -12 L-12 2 L-15 6 L-1 20 M24 -10 L12 4 L16 7 L4 19",GOLD,1.1),
            path("M-7 -13 Q-12 -20 -6 -19 L0 -15 L9 -19 Q14 -16 8 -9 L1 -12 L-5 -9Z","url(#wine)"),
            line("M0 23 Q-5 45 -9 59",INK,1.6),embroidery(-22,57,.58)]
    for y in [27,38,49]:shapes.extend([screw(-5,y,1.9),screw(5,y+1,1.7)])
    if cloak:shapes.extend([path("M-21 -18 Q-36 -14 -39 11 Q-43 43 -56 64 Q-38 62 -22 44 Q-16 17 -12 -10Z","url(#trim)"),
                            line("M-50 58 Q-35 47 -26 26",GOLD,1)])
    return group(shapes)


def face_for(kind):
    shadow=kind in ("richter","puppeteer","office")
    eyes="#ef726d" if kind=="richter" else "#93c3d7" if kind=="christian" else "#ffd57d"
    if kind=="bonnie" or kind=="circus":
        return group([mask(),path("M-20 1 Q-9 22 17 6 Q11 22 -1 25 Q-16 21 -20 1Z","#762e45",INK,1.4),
                      line("M-14 8 Q1 17 12 9","#fff0ce",3.3),oval(-6,1,7,5.5,"url(#ruby)"),oval(-8,-1,2.2,1.3,"#ffc5a4","none")])
    shapes=[mask(mime=kind=="mime",shadow=shadow,eyes=eyes)]
    if kind in ("richter","opera"):
        shapes.extend([oval(-14,-5,11,11,"none",BRASS,2.4),line("M-25 -5 Q-41 19 -24 47",GOLD,1),line("M-20 -10 L-17 -13",EDGE,1)])
    if kind=="puppeteer":shapes.append(path("M-19 6 Q-3 18 18 3 Q7 24 -6 20 Q-14 18 -19 6Z","#e3aa42",INK,1))
    if kind in ("warehouse","attic","workshop"):shapes.append(line("M-21 -23 l7 8 -6 6 4 5 M16 7 l-2 6 3 4","#856965",1.2))
    if kind in ("marie","ice"):shapes.extend([line("M-23 -8 Q-17 -2 -8 -6 M4 -7 Q12 0 19 -7","#3c3144",2.7),line("M-22 7 l5 2 M14 8 l5 -2","#c08886",1.4)])
    return group(shapes)


def spider(kind, frame):
    master=kind=="master"; parts=[]
    for side in (-1,1):
        for i in range(4):
            ax=120+side*(17+i*4);ay=166+i*9
            bx=120+side*(48+i*12);by=119+i*13-(frame==1)*13+(frame==2)*12
            cx=120+side*(75+i*7);cy=237+i*13-(frame==2)*14
            parts.extend([limb((ax,ay),(bx,by),(cx,cy),DARK,"url(#cloth)",6.5-i*.45),path(f'M{cx-2} {cy-2}l{side*4} 21 {side*3} -21Z',BRASS)])
    parts.extend([oval(124,186,45,46,"url(#cloth)",INK,3),path("M86 169 Q110 123 143 147 Q167 162 169 183 Q157 160 145 161 Q120 170 99 197Z","url(#trim)"),
                  embroidery(132,208,1.5)])
    if master:
        parts.append(group([face_for("lobby"),oval(-14,-5,12,10,DARK,BRASS,2),oval(12,-5,11,10,DARK,BRASS,2),line("M-1 -7 Q1 -10 3 -6",GOLD,2),top_hat(-3,-29,.98)],'translate(113 113) rotate(-8)'))
        parts.append(path("M55 169 L66 139 L72 137 L66 170Z","url(#steel)"))
    else:
        parts.append(oval(112,145,35,28,DARK))
        for x,y,r in [(88,141,4),(99,138,6),(113,137,6),(126,140,4),(92,129,2),(121,128,2)]:
            parts.extend([oval(x,y,r,r,"url(#ruby)","#301a25",1),oval(x-1,y-1,r*.28,r*.28,"#ffca91","none")])
        parts.extend([path("M93 158 Q86 181 100 185 Q96 172 105 160Z",CREAM),path("M118 160 Q131 168 126 183 Q139 166 130 154Z",CREAM)])
    return group(parts)


def actor(kind,frame):
    if kind in ("spider","master"):return spider(kind,frame)
    tall=kind in ("richter","puppeteer","mime")
    dancer=kind in ("marie","ice");clown=kind in ("bonnie","circus")
    cx=120;cy=161 if not tall else 148
    spread=13 if clown else 0
    legs=[((108,cy+47),(99-spread,cy+81),(87-spread,292)),((129,cy+47),(143+spread,cy+85),(150+spread,292))]
    if dancer:legs=[((113,cy+42),(108,cy+86),(110,292)),((127,cy+40),(154,cy+52),(139,cy+81))]
    if frame==2:legs[0]=((107,cy+45),(91,cy+70),(67-spread,286))
    back=CREAM if dancer else DARK
    parts=[]
    for a,b,c in legs:parts.extend([limb(a,b,c,back,CREAM if dancer else "url(#leather)",7.5 if dancer else 11),shoe(*c,flip=c[0]<120,pointe=dancer)])
    shoulder=cy-8
    arms=[((98,shoulder),(76,cy+25),(61,cy+44)),((140,shoulder),(162,cy+22),(172,cy+42))]
    if frame==1:arms=[((97,shoulder),(66,cy-2),(62,cy-40)),((140,shoulder),(168,cy-8),(158,cy-46))]
    if frame==2:arms=[((98,shoulder),(68,cy+2),(36,cy+10)),((140,shoulder),(158,cy+15),(151,cy+35))]
    if dancer and frame==0:arms=[((99,shoulder),(64,cy-15),(54,cy-40)),((140,shoulder),(158,cy-34),(136,cy-51))]
    if tall:arms=[(a,(b[0]+(-7 if b[0]<120 else 7),b[1]),(c[0]+(-12 if c[0]<120 else 12),c[1]+13)) for a,b,c in arms]
    for a,b,c in arms:
        parts.extend([limb(a,b,c,"url(#cloth)",CREAM if dancer else "url(#trim)",13 if clown else 8),glove(*c,12 if c[0]<120 else -25)])
        if kind in ("richter","mime","puppeteer"):
            for j in range(3):parts.append(path(f'M{c[0]-6+j*4} {c[1]+5}q-2 10 -7 {17-j}q8 -3 10 -15Z',"url(#steel)",INK,.8))
    parts.append(group([jacket(kind)],f'translate({cx} {cy})'))
    neck=(cx-4,cy-45)
    parts.append(group([face_for(kind),headpiece(kind)],f'translate({neck[0]} {neck[1]}) rotate({[-6,-15,7][frame]})'))
    if kind=="mime":parts.extend([line("M104 146 Q104 166 125 170 Q140 161 139 146",GOLD,1.3),screw(125,170,3),line("M125 173l0 10 4 0",GOLD,2.6)])
    return group(parts)


THEMES=["warehouse","lobby","opera","circus","attic","workshop","ice","return","office"]
BOSSES=["christian","richter","bonnie","spider","master","marie","mime","puppeteer"]
PALETTES={
"warehouse":("#967259","#57423f"),"lobby":("#ad6266","#5f3045"),"christian":("#b14c62","#53283e"),
"opera":("#626879","#2b253d"),"richter":("#82637e","#34243e"),"circus":("#ab9472","#766250"),
"bonnie":("#a1b0a1","#4f6c6d"),"attic":("#6a7081","#38313e"),"spider":("#5c4d5e","#2e2635"),
"workshop":("#bca26e","#705040"),"master":("#796779","#353040"),"ice":("#cbdde4","#7799ad"),
"marie":("#d7e8e4","#8ba9c0"),"return":("#8e756e","#493a45"),"mime":("#9b9693","#403e4d"),
"office":("#80716c","#3e313d"),"puppeteer":("#635365","#261c2d"),"hero":("#837583","#382c40")}


def render_character(folder,name,kind,content):
    a,b=PALETTES[kind]
    gradients={"cloth":[(0,a),(38,b),(76,a),(100,b)],"trim":[(0,b),(42,a),(100,b)],
               "plum":[(0,"#897386"),(34,"#524251"),(80,"#312c3b"),(100,"#68535e")],
               "velvet":[(0,"#625565"),(35,"#36303e"),(72,"#201e2b"),(100,"#443b4b")],
               "porcelain":[(0,"#fff6dc"),(45,"#ebd9b8"),(78,"#cfb397"),(100,"#9d8077")],
               "brass":[(0,"#835c43"),(27,"#ddba79"),(43,"#f7d99a"),(75,"#aa7953"),(100,"#74503f")],
               "wine":[(0,"#bf7374"),(43,"#873e50"),(100,"#4c263d")],
               "walnut":[(0,"#b39471"),(42,"#755344"),(100,"#482f31")],
               "ruby":[(0,"#f8ae82"),(36,"#d35259"),(100,"#83283e")],
               "leather":[(0,"#776164"),(45,"#3d333c"),(100,"#262430")],
               "steel":[(0,"#d7c9b5"),(36,"#7f848e"),(70,"#c9bdae"),(100,"#686275")],
               "silk":[(0,"#f0ebdc"),(38,"#b8d4d7"),(73,"#88a4bb"),(100,"#dabfc2")]}
    defs="".join(gradient(n,stops,n in ("porcelain","ruby")) for n,stops in gradients.items())
    viewport="15 47 222 253" if kind=="hero" else "10 17 220 290"
    if name=="mask":viewport="18 38 210 253"
    if kind=="spider":viewport="10 103 220 184"
    if kind=="master":viewport="10 22 220 265"
    width,height = (160,190) if name=="mask" else (384,512)
    svg=f'<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" viewBox="{viewport}" preserveAspectRatio="none"><defs>{defs}</defs>{content}</svg>'
    source=folder/(name+".svg")
    source.write_text(svg)
    return (source,OUT/(name+".png"))


def generate():
    with TemporaryDirectory() as work:
        folder=Path(work);jobs=[]
        for frame in range(6):jobs.append(render_character(folder,f"hero{frame}","hero",make_hero(frame)))
        for prefix,kinds in [("boss",BOSSES),("enemy",THEMES)]:
            for index,kind in enumerate(kinds):
                for frame in range(3):
                    jobs.append(render_character(folder,f"{prefix}{index}_{frame}",kind,actor(kind,frame)))
        jobs.append(render_character(folder,"mask","hero",group([mask(True)],"translate(124 175) scale(3.35 3.45)")))
        actions = []
        for source,target in jobs:
            actions.extend([f"file-open:{source}", f"export-filename:{target}", "export-do", "file-close"])
        subprocess.run(["inkscape","--batch-process","--actions="+";".join(actions)],check=True,stdout=subprocess.DEVNULL)


if __name__=="__main__":
    generate()
