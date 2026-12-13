using System;
using System.Collections.Generic;
using UnityEngine;

namespace Abyss
{
    public sealed partial class Game
    {
        readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
        GUIStyle titleStyle, smallStyle, bodyStyle, centerStyle, buttonStyle, areaStyle, captionStyle, menuStyle, bossStyle;
        Color ink = new Color(.055f,.046f,.06f), gold = new Color(.82f,.63f,.31f), ivory = new Color(.95f,.91f,.82f), muted = new Color(.64f,.59f,.54f), red = new Color(.69f,.17f,.21f);
        Texture2D pixel;
        Font theatreFont;
        float offset;
        string[] themes = { "warehouse", "lobby", "opera", "circus", "attic", "workshop", "ice", "return", "office" };
        int ThemeIndex(string theme) { int n = Array.IndexOf(themes, theme); return Mathf.Max(0,n); }
        void PrepareArt()
        {
            theatreFont = Resources.Load<Font>("Fonts/TheatreSerif");
            pixel = new Texture2D(1,1); pixel.SetPixel(0,0,Color.white); pixel.Apply();
            foreach (string key in new[] { "menu", "warehouse", "lobby", "opera", "circus", "attic", "workshop", "ice", "return", "office", "mask", "oracle", "door", "monument", "grain", "bloom", "shade", "menuShade", "masthead", "choice", "flourish", "bossFrame", "blood", "boards", "ledge", "sweep", "flare", "vial", "cartridge", "portal", "danger", "fortune", "ticket", "desk" })
                art[key] = Resources.Load<Texture2D>("Art/" + key);
            for (int i = 0; i < 6; i++) art["hero" + i] = Resources.Load<Texture2D>("Art/hero" + i);
            for (int i = 0; i < 8; i++) for (int f = 0; f < 3; f++) art["boss" + i + "_" + f] = Resources.Load<Texture2D>("Art/boss" + i + "_" + f);
            for (int i = 0; i < 9; i++) for (int f = 0; f < 3; f++) art["enemy" + i + "_" + f] = Resources.Load<Texture2D>("Art/enemy" + i + "_" + f);
        }
        GUIStyle Style(int size, Color c, TextAnchor alignment, bool bold = false)
        {
            GUIStyle s = new GUIStyle(GUI.skin.label) { fontSize = size, alignment = alignment, wordWrap = true, fontStyle = bold ? FontStyle.Bold : FontStyle.Normal };
            if (theatreFont != null && bold) s.font = theatreFont; s.normal.textColor = c; return s;
        }
        void Styles()
        {
            if (titleStyle != null) return;
            titleStyle = Style(37, ivory, TextAnchor.MiddleCenter, true);
            areaStyle = Style(22, ivory, TextAnchor.MiddleCenter);
            captionStyle = Style(16, new Color(.96f,.86f,.69f), TextAnchor.MiddleCenter);
            bossStyle = Style(23, ivory, TextAnchor.MiddleCenter);
            menuStyle = Style(22, ivory, TextAnchor.MiddleCenter);
            if (theatreFont != null) areaStyle.font = bossStyle.font = menuStyle.font = theatreFont;
            smallStyle = Style(16, muted, TextAnchor.MiddleLeft); bodyStyle = Style(20, ivory, TextAnchor.MiddleLeft);
            centerStyle = Style(20, ivory, TextAnchor.MiddleCenter);
            buttonStyle = new GUIStyle(menuStyle) { fontSize = 17 };
            buttonStyle.hover.textColor = gold;
            buttonStyle.active.textColor = gold;
        }
        void Box(float x,float y,float w,float h, Color c)
        {
            Color old = GUI.color; GUI.color = c; GUI.DrawTexture(new Rect(x,y,w,h),pixel); GUI.color = old;
        }
        void Line(float x1, float y1, float x2, float y2, float width, Color c)
        {
            Matrix4x4 before = GUI.matrix; Vector2 d = new Vector2(x2-x1,y2-y1);
            GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,new Vector2(x1,y1)); Box(x1,y1,d.magnitude,width,c); GUI.matrix = before;
        }
        void Picture(string key, float x,float y,float w,float h, Color? tint = null, bool flip = false)
        {
            if (!art.TryGetValue(key,out Texture2D t) || t == null) return;
            Color old = GUI.color; GUI.color = tint ?? Color.white;
            if (flip) GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),t,new Rect(1,0,-1,1));
            else GUI.DrawTexture(new Rect(x,y,w,h),t,ScaleMode.StretchToFill,true);
            GUI.color = old;
        }
        void Label(string s,float x,float y,float w,float h,GUIStyle style = null) { GUI.Label(new Rect(x,y,w,h),s,style ?? bodyStyle); }
        bool Button(string text,float x,float y,float w,float h,bool enabled=true)
        {
            bool old = GUI.enabled; GUI.enabled = enabled;
            Rect r = new Rect(x,y,w,h); bool hover = enabled && r.Contains(Event.current.mousePosition);
            Box(x,y,w,h,hover ? new Color(.32f,.16f,.17f) : new Color(.13f,.11f,.14f,.95f));
            Box(x,y,3,h,enabled ? gold : muted); Box(x,y+h-1,w,1,new Color(.45f,.32f,.23f));
            bool clicked = GUI.Button(r,text,buttonStyle); GUI.enabled = old; return clicked;
        }
        void Panel(float x,float y,float w,float h,string heading)
        {
            Box(x-2,y-2,w+4,h+4,gold); Box(x,y,w,h,new Color(.08f,.068f,.09f,.98f));
            Label(heading,x+12,y+9,w-24,58,titleStyle); Box(x+22,y+68,w-44,1,gold);
        }
        float X(float x) => x - offset;
        void OnGUI()
        {
            Styles();
            Matrix4x4 previous = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            if (scale <= 0) return;
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
            Box(0,0,1280,720,ink);
            if (mode == ScreenMode.Menu || (mode == ScreenMode.Settings && settingsReturn == ScreenMode.Menu)) DrawMenu();
            else if (mode == ScreenMode.Ending) DrawEnding();
            else if (room != null)
            {
                DrawWorld(); DrawHud();
                if (cinema > 0) DrawCinema();
                if (mode != ScreenMode.Play) Box(0,0,1280,720,new Color(0,0,0,.66f));
                if (mode == ScreenMode.Pause) DrawPause();
                else if (mode == ScreenMode.Map) DrawMap();
                else if (mode == ScreenMode.Shop) DrawShop();
                else if (mode == ScreenMode.Journal) DrawJournal();
                else if (mode == ScreenMode.Dead) DrawDeath();
            }
            if (mode == ScreenMode.Settings) DrawSettings();
            if (messageTimer > 0 && mode != ScreenMode.Play)
            {
                Box(310,650,660,48,new Color(.07f,.055f,.06f,.97f)); Label(message,320,650,640,48,centerStyle);
            }
            GUI.matrix = previous;
        }
        void Glow(float x, float y, float width, float height, Color color)
        {
            Picture("bloom", x-width*.5f, y-height*.5f, width, height, color);
        }

        void Shadow(float x, float y, float width)
        {
            Glow(x,y,width,24,new Color(.025f,.012f,.04f,.93f));
        }

        void Caption(string value, float x, float y, float width, GUIStyle style)
        {
            Color tint = GUI.color;
            GUI.color = Color.black;
            Label(value,x+1,y+2,width,34,style);
            GUI.color = tint;
            Label(value,x,y,width,34,style);
        }

        bool MenuItem(string value, float y, bool enabled = true)
        {
            Rect bounds = new Rect(97,y,354,54);
            bool hover = enabled && bounds.Contains(Event.current.mousePosition);
            if (hover) Picture("choice",bounds.x,bounds.y,bounds.width,bounds.height);
            Color tint = GUI.color;
            if (!enabled) GUI.color = new Color(1,1,1,.43f);
            Caption(value,97,y+10,354,menuStyle);
            GUI.color = tint;
            return enabled && GUI.Button(bounds,GUIContent.none,GUIStyle.none);
        }

        void DrawMenu()
        {
            Picture("menu",0,0,1280,720);
            for (int i=0;i<100;i++)
            {
                float x=Mathf.Repeat(i*127.13f-time*50,1300);
                float y=(i*93.7f+time*(440+i%6*40))%740;
                Line(x,y,x-5,y+21,1,new Color(.73f,.83f,1,.17f));
            }
            if (Mathf.Repeat(time,12)<.15f) Box(0,0,1280,720,new Color(.6f,.7f,.9f,.16f));
            Picture("menuShade",0,0,1280,720);
            Picture("masthead",24,72,500,225);
            if (mode!=ScreenMode.Menu) return;
            if (MenuItem(confirmNew ? "Начать заново?" : "Новая игра",338))
            {
                if (SaveStore.Exists && !confirmNew)
                {
                    confirmNew=true;
                    Say("Нажмите ещё раз для начала новой игры.",5);
                }
                else
                {
                    confirmNew=false;
                    Begin(false);
                }
            }
            if (MenuItem("Продолжить",396,SaveStore.Exists)) Begin(true);
            if (MenuItem("Настройки",454))
            {
                mode=ScreenMode.Settings;
                settingsReturn=ScreenMode.Menu;
            }
            if (MenuItem("Выход",512)) Application.Quit();
            Picture("flourish",155,587,238,26);
        }

        bool confirmNew;
        void DrawWorld()
        {
            offset = cameraX + (screenShake && shake > 0 ? Mathf.Sin(time*82)*shake : 0);
            string theme = room.theme;
            float span = Mathf.Max(0, room.width-1280);
            float drift = span > 0 && trialType < 0 ? 160*cameraX/span : 0;
            float depth = span > 0 && trialType < 0 ? 160 : 0;
            Picture(theme,-drift,0,1280+depth,680);
            Box(0,0,1280,570,new Color(.035f,.023f,.09f,theme=="ice" ? .21f : .10f));
            Picture("boards",0,564,1280,156,theme=="ice"?new Color(.72f,.87f,1,.63f):Color.white);
            Picture("shade",0,0,1280,720);
            for (int i=0;i<34;i++)
            {
                float x=Mathf.Repeat(107*i+Mathf.Sin(time*.33f+i)*18-cameraX*.52f,1280);
                float y=558-Mathf.Repeat(i*63.1f+time*(6+i%7),536);
                float size=3+i%5;
                float opacity=.42f+.34f*Mathf.Sin(time*1.6f+i);
                Picture("flare",x,y,size,size,new Color(1,.86f,.59f,opacity));
            }
            if (theme=="attic")
            {
                Box(0,0,1280,570,new Color(.016f,.013f,.05f,.24f));
                Glow(X(px),py-68,493,415,new Color(1,.74f,.38f,.37f));
            }
            foreach (Rect p in platforms)
                Picture("ledge",X(p.x)-2,p.y-2,p.width+4,32);

            if (trialType >= 0)
            {
                Label("ТАЙНАЯ КОМНАТА · ИСПЫТАНИЕ",0,80,1280,55,titleStyle);
                if(trialType==2) for(int i=0;i<3;i++) DrawGate(350+i*260, i==0?"I":i==1?"II":"III",false);
                if(trialType==3) { Box(995,259,18,18,gold); Label("✦",966,212,80,40,centerStyle); }
                if(trialReward) DrawGate(1180,"ВЫХОД  [E]",true);
            }
            else
            {
                if (room.rest && !bossStarted) DrawOracle(IsHub?511:125);
                if (room.note!="" && !progress.lore[roomId])
                {
                    Glow(X(290),538,70,78,new Color(1,.75f,.36f,.61f));
                    Picture("ticket",X(275),523,30,34);
                    if (Mathf.Abs(px-290)<85) Caption("Записка · E",X(226),480,128,captionStyle);
                }
                if (room.trial>=0&&!progress.trials[roomId]) DrawGate(room.width-380,"Тайный проход",true);
                if (IsHub)
                {
                    int[] gx={105,330,690,875,1110}; string[] names={"Опера","Цирк","Мастерская","Дворец","Кукловод"};
                    for(int i=0;i<5;i++) DrawGate(gx[i],names[i],progress.installed>=i&&(i!=2||progress.defeated[4]));
                    Picture("boss0_0",X(170),440,82,132,new Color(.82f,1,1)); if (Mathf.Abs(px-210)<75) Caption("Кристиан · E",X(135),392,150,captionStyle);
                    Picture("monument",X(390),449,80,121); if (Mathf.Abs(px-430)<70) Caption("Реликвии · E",X(355),404,150,captionStyle);
                    DrawGate(590,"Подсобные",progress.installed>=2);
                }
                else if(room.next>=0 && !bossStarted) DrawGate(room.width-70,"Далее · E",!Locked);
            }
            foreach(Drop d in drops)
            {
                float y=d.y-18+Mathf.Sin(d.phase*4)*6;
                Color light = d.relic>=0 ? gold : new Color(.48f,.9f,1);
                Glow(X(d.x),y,62,62,light);
                Picture("flare",X(d.x)-12,y-12,24,24,ivory);
            }
            if (Boss != null && bossStarted && Boss.state==EnemyState.Windup) DrawWarning(Boss);
            foreach(Enemy e in enemies) if(e.Alive || cinematicOutro&&e.boss>=0&&cinema>0) DrawEnemy(e);
            foreach(Shot s in shots)
            {
                Color c=s.friendly?gold:s.web?ivory:s.balloon?new Color(.8f,.3f,.45f):new Color(.9f,.35f,.26f);
                Glow(X(s.x),s.y,s.radius*7,s.radius*5,c);
                if(s.balloon) { Picture("bloom",X(s.x)-s.radius,s.y-s.radius,s.radius*2,s.radius*2,ivory); Line(X(s.x),s.y+10,X(s.x)+7,s.y+45,2,ivory); }
                else { Box(X(s.x)-s.radius*2,s.y-s.radius*.4f,s.radius*4,s.radius*.8f,c); Box(X(s.x)-s.radius*.5f,s.y-s.radius*.25f,s.radius,4,ivory); }
            }
            DrawHero();
            foreach(Spark s in sparks) { Color c=s.color; c.a=s.life/s.max; Picture("flare",X(s.x),s.y,6+s.life*12,6+s.life*12,c); }
            if(cage>0) { Box(X(285),205,560,365,new Color(.9f,.95f,1,.07f)); Line(X(285),205,X(845),205,3,ivory); Line(X(285),205,X(285),570,3,ivory); Line(X(845),205,X(845),570,3,ivory); Label("Невидимая клетка — только уклонение",X(285),168,560,36,centerStyle); }
            Picture("grain",0,0,1280,720,new Color(1,1,1,.13f));
            Box(0,0,1280,12,new Color(0,0,0,.5f)); Box(0,708,1280,12,new Color(0,0,0,.5f));
        }
        void DrawGate(float x,string name,bool unlocked)
        {
            float sx = X(x);
            float width = IsHub && x==590 ? 74 : 102;
            if (unlocked) Glow(sx,485,188,270,new Color(1,.68f,.27f,.43f));
            Picture("portal",sx-width*.5f,402,width,168,unlocked?Color.white:new Color(.62f,.60f,.66f));
            if (IsHub && x==590 && Mathf.Abs(px-x)>55) return;
            bool near = Mathf.Abs(px-x)<54;
            string prompt = near && !unlocked ? "Заперто" : name;
            if (near && unlocked && !name.Contains("E")) prompt += " · E";
            float labelX = Mathf.Clamp(sx,76,1204);
            if (sx>-45 && sx<1325) Caption(prompt,labelX-76,near?340:362,152,captionStyle);
        }

        void DrawOracle(float x)
        {
            float pulse=.23f+.08f*Mathf.Sin(time*3);
            Glow(X(x),501,155,205,new Color(.56f,1,.91f,pulse));
            Picture("fortune",X(x)-45,424,90,149,restTimer>0?new Color(1,1,.65f):Color.white);
            Glow(X(x),509,60,55,new Color(.4f,1,.93f,pulse+.15f));
            if (Mathf.Abs(px-x)<65) Caption("Автомат · E",X(x)-80,385,160,captionStyle);
        }
        void DrawEnemy(Enemy e)
        {
            if(e.boss<0 && e.state==EnemyState.Windup)
            {
                Box(X(e.x)-e.width/2-24,e.y-5,e.width+48,5,new Color(.95f,.65f,.25f,.85f));
                Label("!",X(e.x)-22,e.y-e.height-37,44,30,centerStyle);
            }
            int frame=e.state==EnemyState.Windup?1:e.state==EnemyState.Recover?2:0;
            string key=e.boss>=0?"boss"+e.boss+"_"+frame:"enemy"+e.style+"_"+frame;
            Color c=e.state==EnemyState.Stagger?new Color(1,.82f,.65f):Color.white;
            if(!e.Alive)c=new Color(.55f,.50f,.52f,.65f);
            float sway=e.state==EnemyState.Chase?Mathf.Sin(time*12+e.x)*3:Mathf.Sin(time*3+e.x)*2;
            float h=e.height+16,w=e.width*1.65f;
            float feetY = e.boss == 7 ? 570 : e.y;
            Shadow(X(e.x),feetY-3,w*.92f);
            Glow(X(e.x),feetY-h*.48f,w*1.32f,h*1.32f,new Color(.045f,.017f,.075f,.57f));
            if (e.boss>=0 && e.boss!=3 && e.boss!=7)
            {
                for (int i=-1;i<=1;i++)
                {
                    float anchor=X(e.x)+i*w*.22f;
                    Line(anchor+i*23,0,anchor,feetY-h*(i==0 ? .93f : .62f)+sway,1,new Color(1,.82f,.55f,.49f));
                }
            }
            float padding = 10;
            if (e.boss==3 || e.boss==4) padding = frame==2 ? 12 : 0;
            if (e.boss==5 || (e.boss<0 && e.style==6)) padding = frame==2 ? 14 : 3;
            float anchorY = feetY + h*padding/512;
            Picture(key,X(e.x)-w*.5f,anchorY-h+sway,w,h-sway,c,e.face>0);
            if (e.boss==7) Picture("desk",X(683),327,500,243);
            if(e.boss<0 && e.hp<e.maxHp) { Box(X(e.x)-28,e.y-e.height-12,56,4,ink); Box(X(e.x)-28,e.y-e.height-12,56*e.hp/e.maxHp,4,red); }
        }
        void DrawWarning(Enemy e)
        {
            Color c=new Color(1,.68f,.16f,.22f+Mathf.Sin(time*24)*.07f);
            if(e.attack==AttackKind.Thread) for(int i=0;i<6;i++) { Box(X(110+i*205)-55,120,110,450,c); Line(X(110+i*205),110,X(110+i*205),570,2,gold); }
            else if(e.attack==AttackKind.Sweep) { Box(0,510,1280,60,c); Label("ПРЫЖОК!",0,470,1280,34,centerStyle); }
            else if(e.attack==AttackKind.Reflect) { Box(X(e.x)-e.width, e.y-e.height, e.width*2,e.height,new Color(.8f,.9f,1,.2f)); Label("ОТРАЖЕНИЕ",X(e.x)-110,e.y-e.height-36,220,30,centerStyle); }
            else if(e.attack==AttackKind.Palm||e.attack==AttackKind.Slam||e.attack==AttackKind.Fake) Picture("danger",X(e.target)-120,e.y-35,240,35);
            else Picture("danger",X(e.target)-65,e.y-22,130,22);
            Glow(640,138,420,80,new Color(.05f,.015f,.04f,.93f));
            Caption(e.attack==AttackKind.Thread?"НАТЯЖЕНИЕ НИТЕЙ":e.attack==AttackKind.Palm?"ЛАДОНЬ":e.attack==AttackKind.Sweep?"ЗАХВАТ":e.attack==AttackKind.Dance?"ТАНЕЦ ВЕТРА":e.attack==AttackKind.Reflect?"ЗЕРКАЛО":"ЗАМАХ",0,121,1280,captionStyle);
        }
        void DrawHero()
        {
            float heroY=py;
            if(mode==ScreenMode.Dead) { heroY-=Mathf.Min(230,Mathf.Max(0,deathTime-.45f)*180); Line(X(px)-15,0,X(px)-15,heroY-70,1,ivory); Line(X(px)+15,0,X(px)+15,heroY-60,1,ivory); }
            int f=attackPulse>0?3:healing>0?4:dodge>0?5:!grounded?2:Mathf.Abs(vx)>20?(int)(time*10)%2:0;
            Color c=lastWillGlow>0?new Color(1,.5f,.5f):invuln>0&&Mathf.Repeat(time,.16f)<.07f?new Color(1,1,1,.5f):Color.white;

            if(dodge>0) for(int i=1;i<4;i++) Picture("hero5",X(px-face*i*22)-46,heroY-100,92,100,new Color(.7f,.6f,.7f,.17f/i),face<0);
            Shadow(X(px),heroY-2,99);
            Glow(X(px),heroY-57,152,156,new Color(.02f,.01f,.06f,.64f));
            Glow(X(px),heroY-76,116,112,new Color(1,.69f,.25f,.31f));
            Picture("hero"+f,X(px)-52,heroY-102,104,104,c,face<0);
            if (attackPulse>0)
            {
                float alpha=Mathf.Clamp01(attackPulse/.14f);
                Picture("sweep",X(px)+(face>0?9:-137),heroY-128,128,112,new Color(1,1,1,alpha),face<0);
            }
            if(healing>0 || shoot>0 || charging)
                Glow(X(px)+(healing>0?0:face*34),heroY-(healing>0?78:54),66,66,new Color(1,.78f,.21f,.85f));
            if(web>0) for(int i=0;i<5;i++) Line(X(px)-25,heroY-i*17,X(px)+25,heroY-70+i*15,2,ivory);
        }
        void DrawHud()
        {
            Glow(105,27,520,230,new Color(.01f,.015f,.04f,.89f));
            for (int i=0;i<MaxHealth;i++)
            {
                Color tint=i<hp ? Color.white : new Color(.52f,.45f,.48f,.65f);
                Picture("mask",24+i*31,18,30,36,tint);
                if (i==damageMask && maskBreak>0)
                    Picture("flare",13+i*31,8,54,54,new Color(1,.65f,.2f,maskBreak));
            }
            float length=Mathf.Max(155,MaxHealth*31);
            Box(26,60,length,5,ink);
            Box(26,61,length*Mathf.Clamp01(stamina/MaxStamina),3,new Color(.48f,.87f,.77f));
            for (int i=0;i<MaxAmmo;i++)
                Picture("cartridge",26+i*16,73,15,25,i<ammo ? Color.white : new Color(.47f,.4f,.42f));
            for (int i=0;i<3;i++)
                Picture("flare",29+i*12,99,9,9,i<ammoHits ? gold : new Color(.55f,.5f,.5f,.7f));
            float vialX=42+MaxAmmo*16;
            Picture("vial",vialX,69,26,30);
            Caption(heals+"/"+MaxHeals+"  Q",vialX+25,68,76,captionStyle);
            Glow(640,28,535,102,new Color(.015f,.01f,.03f,.71f));
            Caption(room.name,357,16,566,areaStyle);
            Picture("flourish",513,46,254,26);
            Glow(1202,23,386,183,new Color(.01f,.015f,.04f,.92f));
            Picture("flare",1071,22,22,22,gold);
            Caption("Души   "+progress.souls,1097,16,151,areaStyle);
            Caption("Потерянные   "+progress.lostSouls,1063,47,197,captionStyle);
            if (saveFlash>0) Caption("Сохранено",1063,83,197,captionStyle);
            Enemy boss=Boss;
            if (boss!=null && bossStarted)
            {
                Caption(TheatreData.Bosses[boss.boss],227,614,826,bossStyle);
                Picture("bossFrame",220,645,840,60);
                float life=Mathf.Clamp01(boss.hp/boss.maxHp);
                if (life>0) Picture("blood",273,666,734*life,14);
                Box(273,684,734*Mathf.Clamp01(boss.balance/balance.bossStagger),4,gold);
            }
            else if (showHints)
            {
                string hint = roomId==0 && !progress.defeated[0]
                    ? "A / D   Ходьба       Пробел   Прыжок       Shift   Уклонение       ЛКМ / ПКМ   Атаки       Q   Лечение       E   Действие"
                    : "E   Действие          M   Карта          J   Журнал          Esc   Пауза";
                Caption(hint,10,658,1260,captionStyle);
                if (roomId==0 && !progress.defeated[0])
                    Caption("Три попадания рапирой возвращают патрон. Во время уклонения вы неуязвимы.",10,622,1260,captionStyle);
            }
            if (messageTimer>0 && cinema<=0 && message!=room.name)
            {
                Glow(640,157,1130,176,new Color(.013f,.01f,.03f,.98f));
                Label(message,228,117,824,80,centerStyle);
            }
        }

        void DrawCinema()
        {
            Box(0,0,1280,96,Color.black); Box(0,568,1280,152,Color.black);
            string h=cinematicOutro?"З А Н А В Е С":room.boss>=0?TheatreData.Bosses[room.boss]:"П Р О Л О Г";
            Label(h,120,22,1040,56,titleStyle);
            Label(cinematicText,135,582,1010,93,centerStyle);
            Label("Enter — пропустить",1025,683,230,22,smallStyle);
        }
        void DrawPause()
        {
            Panel(415,155,450,420,"ПАУЗА");
            if(Button("ПРОДОЛЖИТЬ",465,240,350,54))mode=ScreenMode.Play;
            if(Button("КАРТА",465,306,350,54))mode=ScreenMode.Map;
            if(Button("НАСТРОЙКИ",465,372,350,54)){settingsReturn=ScreenMode.Pause;mode=ScreenMode.Settings;}
            if(Button("ГЛАВНОЕ МЕНЮ",465,438,350,54))mode=ScreenMode.Menu;
            Label("Прогресс сохраняется у автоматов и при важных событиях.",450,505,380,56,centerStyle);
        }
        void DrawSettings()
        {
            Box(0,0,1280,720,new Color(0,0,0,.65f)); Panel(380,146,520,445,"НАСТРОЙКИ");
            Label("Громкость  "+Mathf.RoundToInt(volume*100)+"%",420,230,440,34,bodyStyle);
            float newVolume=GUI.HorizontalSlider(new Rect(425,271,430,30),volume,0,1);
            if(newVolume!=volume){volume=newVolume;SettingsSave();}
            if(Button("Дрожание камеры: "+(screenShake?"ВКЛ":"ВЫКЛ"),425,310,430,54)){screenShake=!screenShake;SettingsSave();}
            if(Button("Подсказки: "+(showHints?"ВКЛ":"ВЫКЛ"),425,376,430,54)){showHints=!showHints;SettingsSave();}
            if(Button("Полный экран: "+(Screen.fullScreen?"ВКЛ":"ВЫКЛ"),425,442,430,54))Screen.fullScreen=!Screen.fullScreen;
            if(Button("НАЗАД",425,508,430,54))mode=settingsReturn;
        }
        void DrawMap()
        {
            Panel(180,52,920,612,"КАРТА ТЕАТРА");
            Label(Combat?"Телепортация недоступна во время боя.":"Выберите открытый автомат для телепортации.",205,124,870,38,centerStyle);
            for(int i=0;i<TheatreData.Rooms.Length;i++)
            {
                int col=i%3,row=i/3; float x=204+col*291,y=173+row*51;
                bool visible=progress.visited[i], available=progress.rested[i]&&!Combat&&trialType<0;
                string label=visible?(i==roomId?"◆ ":"")+TheatreData.Rooms[i].name:"???";
                if(Button(label,x,y,280,44,available))
                {
                    Refill(); Enter(i); progress.checkpoint=i; Save(); mode=ScreenMode.Play; return;
                }
            }
            if(Button("НАЗАД",505,603,270,43))mode=ScreenMode.Play;
        }
        void DrawShop()
        {
            Panel(130,44,1020,642,"КРИСТИАН · МАСТЕРСКАЯ");
            Label("«Здесь всё держится на нитях. Но твои — свободны.»    Души: "+progress.souls+"    Потерянные: "+progress.lostSouls,155,116,960,38,centerStyle);
            string[] names={"Урон рапиры","Скорость рапиры","Урон выстрела","Быстрый каст","Боезапас","Дальность уклонения","Выносливость","Вместимость лечения"};
            for(int i=0;i<8;i++)
            {
                float x=157+(i%2)*485,y=174+(i/2)*63;
                string value=progress.upgrades[i]>=5?"МАКС":(balance.upgradePrices[i]*(progress.upgrades[i]+1))+" душ";
                if(Button(names[i]+"  ·  "+progress.upgrades[i]+"/5  ·  "+value,x,y,465,52))Buy(i);
            }
            Label("ОСОБЫЕ НАВЫКИ · 1 потерянная душа",157,433,960,34,centerStyle);
            string[] skills={"Комбо из пяти ударов","Двойной прыжок","Заряженный выстрел","Последняя воля"};
            for(int i=0;i<4;i++) if(Button(skills[i]+(progress.skills[i]?"  ✓":"  ·  1 ✦"),157+i%2*485,473+i/2*56,465,48,!progress.skills[i]))BuySkill(i);
            if(Button("НАЗАД",510,604,260,50))mode=ScreenMode.Play;
        }
        Vector2 journalScroll;
        void DrawJournal()
        {
            Panel(205,65,870,590,"ЖУРНАЛ · ОБРЫВКИ ПАМЯТИ");
            int count=0;
            for(int i=0;i<progress.lore.Length;i++)if(progress.lore[i])count++;
            journalScroll=GUI.BeginScrollView(new Rect(230,150,820,422),journalScroll,new Rect(0,0,785,Mathf.Max(420,count*100)));
            int line=0;
            for(int i=0;i<progress.lore.Length;i++)if(progress.lore[i])
            {
                Label(TheatreData.Rooms[i].name,8,line*100,760,28,smallStyle);
                Label(TheatreData.Rooms[i].note,8,line*100+29,760,67,bodyStyle); line++;
            }
            if(count==0)Label("Пока нет найденных записок.",8,10,750,65,bodyStyle);
            GUI.EndScrollView();
            if(Button("НАЗАД",510,587,260,48))mode=ScreenMode.Play;
        }
        void DrawDeath()
        {
            Label("НИТИ ОБОРВАЛИСЬ",80,213,1120,86,titleStyle);
            Label("Но спектакль ещё не окончен.",170,305,940,45,centerStyle);
            if(deathTime>1.3f&&Button("ВОЗРОДИТЬСЯ  [Enter]",455,395,370,62))Respawn();
        }
        void DrawEnding()
        {
            Picture("office",0,0,1280,720,new Color(.22f,.20f,.25f)); Box(0,0,1280,720,new Color(0,0,0,.7f));
            Label("К О Н Е Ц   С П Е К Т А К Л Я",180,177,920,45,centerStyle);
            Label("Thanks for playing!",150,240,980,97,titleStyle);
            Label("Спасибо за игру. Нити больше не держат Бездушного.",230,350,820,65,centerStyle);
            if(Button("В ГЛАВНОЕ МЕНЮ",470,490,340,60))mode=ScreenMode.Menu;
        }
    }
}
