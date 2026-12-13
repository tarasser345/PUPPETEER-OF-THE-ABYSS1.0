using System;
using System.Collections.Generic;
using UnityEngine;

namespace Abyss
{
    public sealed partial class Game
    {
        readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
        GUIStyle titleStyle, smallStyle, bodyStyle, centerStyle, buttonStyle, bigStyle;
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
            foreach (string key in new[] { "menu", "warehouse", "lobby", "opera", "circus", "attic", "workshop", "ice", "return", "office", "mask", "oracle", "door", "monument", "grain" })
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
            titleStyle = Style(37, ivory, TextAnchor.MiddleCenter, true); bigStyle = Style(58, ivory, TextAnchor.MiddleLeft, true);
            smallStyle = Style(16, muted, TextAnchor.MiddleLeft); bodyStyle = Style(20, ivory, TextAnchor.MiddleLeft);
            centerStyle = Style(20, ivory, TextAnchor.MiddleCenter);
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 19, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            if (theatreFont != null) buttonStyle.font = theatreFont; buttonStyle.normal.textColor = ivory; buttonStyle.hover.textColor = gold; buttonStyle.active.textColor = gold;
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
        void DrawMenu()
        {
            Picture("menu",0,0,1280,720);
            Box(0,0,515,720,new Color(.04f,.025f,.04f,.66f));
            for (int i = 0; i < 100; i++)
            {
                float x = (i*127.13f + time*36) % 1300, y = (i*93.7f + time*(440+i%6*40)) % 740;
                Line(x,y,x-15,y+31,1,new Color(.56f,.64f,.76f,.21f));
            }
            if (Mathf.Repeat(time,12) < .15f) Box(0,0,1280,720,new Color(.6f,.7f,.9f,.18f));
            Label("Т Е А Т Р   З А Б Ы Т Ы Х   К У К О Л",65,52,440,32,smallStyle);
            Label("PUPPETEER\nOF THE ABYSS",60,109,510,146,bigStyle);
            Box(65,273,380,2,gold); Label("КУКЛОВОД БЕЗДНЫ",65,282,430,44,bodyStyle);
            if (mode == ScreenMode.Menu)
            {
                if (Button("НОВАЯ ИГРА",65,348,335,53)) { if (SaveStore.Exists && !confirmNew) { confirmNew=true; Say("Нажмите ещё раз для начала новой игры.",5); } else { confirmNew=false; Begin(false); } }
                if (Button("ПРОДОЛЖИТЬ",65,413,335,53,SaveStore.Exists)) Begin(true);
                if (Button("НАСТРОЙКИ",65,478,335,53)) { mode=ScreenMode.Settings; settingsReturn=ScreenMode.Menu; }
                if (Button("ВЫХОД",65,543,335,53)) Application.Quit();
            }
            Label("А К Т   I   •   Б Е З Д У Ш Н Ы Й",65,661,430,26,smallStyle);
        }
        bool confirmNew;
        void DrawWorld()
        {
            offset = cameraX + (screenShake && shake > 0 ? Mathf.Sin(time*82)*shake : 0);
            string theme = room.theme;
            Picture(theme,0,0,1280,720);
            Box(0,0,1280,570,new Color(.015f,.01f,.035f,.14f));
            for (int i=0;i<12;i++)
            {
                float a = i*225 - cameraX*.32f%225;
                Box(a,0,9,570,new Color(.02f,.015f,.025f,.19f));
                Box(a+10,0,2,570,new Color(.73f,.49f,.24f,.13f));
            }
            Box(0,570,1280,150,new Color(.09f,.065f,.075f));
            Box(0,566,1280,5,gold*.68f);
            for(int i=0;i<23;i++)
            {
                float xx=i*86-cameraX%86;
                Line(xx,573,xx-50,720,2,new Color(.26f,.16f,.14f));
            }
            Box(0,595,1280,5,new Color(.37f,.12f,.15f)); Box(0,608,1280,2,gold*.6f);
            foreach(Rect p in platforms)
            {
                Box(X(p.x),p.y,p.width,p.height,new Color(.25f,.17f,.16f)); Box(X(p.x),p.y,p.width,3,gold); Box(X(p.x+5),p.y+7,p.width-10,2,new Color(.12f,.08f,.08f));
            }
            if (trialType >= 0)
            {
                Label("ТАЙНАЯ КОМНАТА · ИСПЫТАНИЕ",0,80,1280,55,titleStyle);
                if(trialType==2) for(int i=0;i<3;i++) DrawGate(350+i*260, i==0?"I":i==1?"II":"III",false);
                if(trialType==3) { Box(995,259,18,18,gold); Label("✦",966,212,80,40,centerStyle); }
                if(trialReward) DrawGate(1180,"ВЫХОД  [E]",true);
            }
            else
            {
                if (room.rest) DrawOracle(IsHub?511:125);
                if (room.note!=""&&!progress.lore[roomId]) { Box(X(277),526,26,21,ivory); Line(X(280),533,X(299),533,2,ink); Line(X(280),540,X(296),540,2,ink); Label("E · записка",X(225),484,130,34,centerStyle); }
                if (room.trial>=0&&!progress.trials[roomId]) DrawGate(room.width-380,"Тайный проход",true);
                if (IsHub)
                {
                    int[] gx={105,330,690,875,1110}; string[] names={"Опера","Цирк","Мастерская","Дворец","Кукловод"};
                    for(int i=0;i<5;i++) DrawGate(gx[i],names[i],progress.installed>=i&&(i!=2||progress.defeated[4]));
                    Picture("boss0_0",X(170),440,82,132,new Color(.82f,1,1)); Label("Кристиан · E",X(147),397,135,32,centerStyle);
                    Picture("monument",X(390),449,80,121); Label("Реликвии · E",X(363),413,135,32,centerStyle);
                    DrawGate(590,"Подсобные",progress.installed>=2);
                }
                else if(room.next>=0) DrawGate(room.width-70,"Далее · E",!Locked);
            }
            foreach(Drop d in drops)
            {
                float y=d.y-18+Mathf.Sin(d.phase*4)*6;
                Box(X(d.x)-7,y-7,14,14,d.relic>=0?gold:new Color(.63f,.88f,.95f));
                Label(d.relic>=0?"◆":"✦",X(d.x)-22,y-25,44,42,centerStyle);
            }
            if (Boss != null && bossStarted && Boss.state==EnemyState.Windup) DrawWarning(Boss);
            foreach(Enemy e in enemies) if(e.Alive || cinematicOutro&&e.boss>=0&&cinema>0) DrawEnemy(e);
            foreach(Shot s in shots)
            {
                Color c=s.friendly?gold:s.web?ivory:s.balloon?new Color(.8f,.3f,.45f):new Color(.9f,.35f,.26f);
                if(s.balloon) { Box(X(s.x)-s.radius,s.y-s.radius,s.radius*2,s.radius*2,c); Line(X(s.x),s.y+10,X(s.x)+7,s.y+45,2,ivory); }
                else { Box(X(s.x)-s.radius*2,s.y-s.radius*.4f,s.radius*4,s.radius*.8f,c); Box(X(s.x)-s.radius*.5f,s.y-s.radius*.25f,s.radius,4,ivory); }
            }
            DrawHero();
            foreach(Spark s in sparks) { Color c=s.color; c.a=s.life/s.max; Box(X(s.x),s.y,3+s.life*5,3+s.life*5,c); }
            if(cage>0) { Box(X(285),205,560,365,new Color(.9f,.95f,1,.07f)); Line(X(285),205,X(845),205,3,ivory); Line(X(285),205,X(285),570,3,ivory); Line(X(845),205,X(845),570,3,ivory); Label("Невидимая клетка — только уклонение",X(285),168,560,36,centerStyle); }
            if(theme=="attic") { Box(0,0,1280,570,new Color(0,0,.035f,.35f)); for(int i=0;i<7;i++) Line(i*225-cameraX*.19f,0,X(px),py-78,1,new Color(.8f,.8f,.76f,.07f)); }
            Picture("grain",0,0,1280,720,new Color(1,1,1,.13f));
            Box(0,0,1280,12,new Color(0,0,0,.5f)); Box(0,708,1280,12,new Color(0,0,0,.5f));
        }
        void DrawGate(float x,string name,bool unlocked)
        {
            Picture("door",X(x)-51,402,102,168,unlocked?Color.white:new Color(.42f,.36f,.37f));
            Label(name,X(x)-95,368,190,36,centerStyle);
            if(Mathf.Abs(px-x)<72) Label(unlocked?"[E]":"ЗАПЕРТО",X(x)-54,533,108,30,centerStyle);
        }
        void DrawOracle(float x)
        {
            Picture("oracle",X(x)-53,410,106,160,restTimer>0?new Color(1,1,.65f):Color.white);
            Label("Автомат · E",X(x)-90,375,180,35,centerStyle);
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
            Picture(key,X(e.x)-w*.5f,feetY-h+sway,w,h,c,e.face>0);
            if (e.boss == 7)
            {
                Box(X(688),330,490,24,new Color(.22f,.13f,.13f));
                Box(X(688),330,490,3,gold);
                Box(X(699),354,468,216,new Color(.20f,.065f,.10f));
                Box(X(711),362,444,2,gold*.72f);
                for (int fold=0;fold<7;fold++)
                {
                    float seam=X(718+fold*65);
                    Line(seam,365,seam+10,566,3,new Color(.32f,.11f,.15f));
                }
            }
            if(e.boss<0 && e.hp<e.maxHp) { Box(X(e.x)-28,e.y-e.height-12,56,4,ink); Box(X(e.x)-28,e.y-e.height-12,56*e.hp/e.maxHp,4,red); }
        }
        void DrawWarning(Enemy e)
        {
            Color c=new Color(1,.68f,.16f,.22f+Mathf.Sin(time*24)*.07f);
            if(e.attack==AttackKind.Thread) for(int i=0;i<6;i++) { Box(X(110+i*205)-55,120,110,450,c); Line(X(110+i*205),110,X(110+i*205),570,2,gold); }
            else if(e.attack==AttackKind.Sweep) { Box(0,510,1280,60,c); Label("ПРЫЖОК!",0,470,1280,34,centerStyle); }
            else if(e.attack==AttackKind.Reflect) { Box(X(e.x)-e.width, e.y-e.height, e.width*2,e.height,new Color(.8f,.9f,1,.2f)); Label("ОТРАЖЕНИЕ",X(e.x)-110,e.y-e.height-36,220,30,centerStyle); }
            else if(e.attack==AttackKind.Palm||e.attack==AttackKind.Slam||e.attack==AttackKind.Fake) Box(X(e.target)-120, e.y-22,240,22,c);
            else Box(X(e.target)-65,e.y-10,130,10,c);
            Label(e.attack==AttackKind.Thread?"НАТЯЖЕНИЕ НИТЕЙ":e.attack==AttackKind.Palm?"ЛАДОНЬ":e.attack==AttackKind.Sweep?"ЗАХВАТ":e.attack==AttackKind.Dance?"ТАНЕЦ ВЕТРА":e.attack==AttackKind.Reflect?"ЗЕРКАЛО":"ЗАМАХ",0,121,1280,35,centerStyle);
        }
        void DrawHero()
        {
            float heroY=py;
            if(mode==ScreenMode.Dead) { heroY-=Mathf.Min(230,Mathf.Max(0,deathTime-.45f)*180); Line(X(px)-15,0,X(px)-15,heroY-70,1,ivory); Line(X(px)+15,0,X(px)+15,heroY-60,1,ivory); }
            int f=attackPulse>0?3:healing>0?4:dodge>0?5:!grounded?2:Mathf.Abs(vx)>20?(int)(time*10)%2:0;
            Color c=lastWillGlow>0?new Color(1,.5f,.5f):invuln>0&&Mathf.Repeat(time,.16f)<.07f?new Color(1,1,1,.5f):Color.white;
            if(shoot>0||charging) Box(X(px+face*34)-8,heroY-60,16,16,gold);
            if(dodge>0) for(int i=1;i<4;i++) Picture("hero5",X(px-face*i*22)-46,heroY-100,92,100,new Color(.7f,.6f,.7f,.17f/i),face<0);
            Picture("hero"+f,X(px)-52,heroY-104,104,104,c,face<0);
            if(attackPulse>0) { float a=attackPulse/.19f; Line(X(px+face*15),heroY-64,X(px+face*119),heroY-70+30*a,3,new Color(1,.9f,.62f,a)); }
            if(healing>0) Box(X(px)-5,heroY-78,10,10,new Color(1,.8f,.2f,.9f));
            if(web>0) for(int i=0;i<5;i++) Line(X(px)-25,heroY-i*17,X(px)+25,heroY-70+i*15,2,ivory);
        }
        void DrawHud()
        {
            Box(18,17,350,141,new Color(.045f,.037f,.055f,.86f)); Box(18,17,350,2,gold);
            for(int i=0;i<MaxHealth;i++)
            {
                Color c=i<hp?Color.white:new Color(.19f,.17f,.21f,.9f);
                Picture("mask",30+i*34,29,30,37,c);
                if(i==damageMask&&maskBreak>0) { Line(45+i*34,32,38+i*34,58,2,new Color(1,.75f,.2f,maskBreak)); }
            }
            for(int i=0;i<MaxAmmo;i++) { Box(33+i*23,73,12,21,i<ammo?gold:new Color(.26f,.23f,.24f)); Box(35+i*23,70,8,5,i<ammo?ivory:muted); }
            Label("Перезарядка: "+ammoHits+"/3",33,91,235,24,smallStyle);
            Box(32,119,230,9,new Color(.2f,.17f,.2f)); Box(32,119,230*stamina/MaxStamina,9,new Color(.54f,.74f,.58f)); Label("Лечение [Q]  "+heals+"/"+MaxHeals,33,132,260,23,smallStyle);
            Label(room.name,382,16,530,38,centerStyle);
            Box(1030,17,231,82,new Color(.045f,.037f,.055f,.86f));
            Label("Души  "+progress.souls+"  ✦",1052,22,190,31,bodyStyle);
            Label("Потерянные  "+progress.lostSouls,1052,55,190,29,smallStyle);
            if(saveFlash>0) Label("Сохранено",1070,103,175,25,smallStyle);
            Enemy boss=Boss;
            if(boss!=null&&bossStarted)
            {
                Box(234,628,812,73,new Color(.04f,.035f,.045f,.91f)); Label(TheatreData.Bosses[boss.boss],244,627,792,32,centerStyle);
                Box(257,663,766,19,new Color(.24f,.15f,.17f)); Box(257,663,766*Mathf.Clamp01(boss.hp/boss.maxHp),19,red);
                Box(257,687,766,5,new Color(.26f,.24f,.22f)); Box(257,687,766*Mathf.Clamp01(boss.balance/balance.bossStagger),5,gold);
            }
            else if(showHints) Label("A/D — движение    W/Пробел — прыжок    Shift — уклонение    ЛКМ/ПКМ — атаки    Q — лечение    E — действие    M — карта    J — журнал",18,676,1244,28,smallStyle);
            if(roomId==0 && showHints && !progress.defeated[0]) Label("Три ближних попадания возвращают один патрон. Уклонение даёт неуязвимость.",340,66,600,51,centerStyle);
            if(messageTimer>0 && cinema<=0) { Box(268,175,744,63,new Color(.04f,.035f,.055f,.89f)); Box(268,175,744,2,gold); Label(message,280,179,720,55,centerStyle); }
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
