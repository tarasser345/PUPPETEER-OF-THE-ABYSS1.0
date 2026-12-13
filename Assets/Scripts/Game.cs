using System;
using System.Collections.Generic;
using UnityEngine;

namespace Abyss
{
    public enum ScreenMode { Menu, Play, Pause, Settings, Map, Shop, Journal, Dead, Ending }
    public sealed partial class Game : MonoBehaviour
    {
        Balance balance;
        Progress progress;
        ScreenMode mode = ScreenMode.Menu, settingsReturn = ScreenMode.Menu;
        readonly List<Enemy> enemies = new List<Enemy>();
        readonly List<Shot> shots = new List<Shot>();
        readonly List<Spark> sparks = new List<Spark>();
        readonly List<Drop> drops = new List<Drop>();
        readonly List<Rect> platforms = new List<Rect>();
        Room room;
        int roomId, trialReturn = -1, trialType = -1, puzzle;
        float px, py, vx, vy, cameraX, face = 1, time, hp, stamina, invuln, dodge, melee, comboTimer, shoot, healing, web, cage, coyote, buffer, alert, cinema, deathTime, lastWillGlow;
        float chargeTime, hitStop, shake, maskBreak, saveFlash, messageTimer, restTimer, attackPulse;
        int ammo, heals, combo, ammoHits, airJumps, wallJumps, damageMask;
        bool grounded, charging, chargedShot, willUsed, trialReward, bossStarted, cinematicOutro;
        string message = "", cinematicText = "";
        float volume = .65f;
        bool screenShake = true, showHints = true;
        int MaxHealth => balance.health + progress.installed;
        int MaxAmmo => balance.ammo + progress.upgrades[4];
        int MaxHeals => balance.heals + progress.upgrades[7] + progress.healsExtra;
        float MaxStamina => balance.stamina + progress.upgrades[6] * 18;
        float Damage => balance.damage + progress.upgrades[0] * 3;
        Enemy Boss => enemies.Find(e => e.boss >= 0 && e.Alive);
        bool Combat => Boss != null && bossStarted || enemies.Exists(e => e.Alive && Mathf.Abs(e.x - px) < 370 && e.state != EnemyState.Idle);
        bool Locked => Boss != null || trialType >= 0 && !trialReward;
        bool IsHub => roomId == 3 && progress.defeated[0] && trialType < 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindObjectOfType<Game>() == null) new GameObject("Puppeteer of the Abyss").AddComponent<Game>();
        }

        void Awake()
        {
            balance = Resources.Load<Balance>("Balance");
            if (balance == null) balance = ScriptableObject.CreateInstance<Balance>();
            Application.targetFrameRate = 60;
            if (Camera.main == null)
            {
                GameObject cameraObject = new GameObject("Theatre Camera");
                cameraObject.tag = "MainCamera";
                Camera camera = cameraObject.AddComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.black;
                camera.orthographic = true;
                cameraObject.transform.position = new Vector3(0, 0, -10);
            }
            Screen.fullScreenMode = FullScreenMode.Windowed;
            volume = PlayerPrefs.GetFloat("volume", .65f);
            screenShake = PlayerPrefs.GetInt("shake", 1) != 0;
            showHints = PlayerPrefs.GetInt("hints", 1) != 0;
            SetupAudio();
            PrepareArt();
        }

        void Begin(bool resume)
        {
            Progress p = resume ? SaveStore.Read() : new Progress();
            if (p == null) { Say(SaveStore.Error); return; }
            progress = p;
            trialReturn = -1; trialType = -1;
            mode = ScreenMode.Play;
            Refill();
            Enter(p.checkpoint);
            if (!resume)
            {
                cinematicText = "Под дождём и лунным светом среди сломанных кукол вспыхивает жёлтая трещина. Бездушный открывает глаза.";
                cinema = 5;
                Save();
            }
            else if (progress.finished) mode = ScreenMode.Ending;
        }

        void Refill()
        {
            hp = MaxHealth; ammo = MaxAmmo; heals = MaxHeals; stamina = MaxStamina;
            willUsed = false; lastWillGlow = 0; ammoHits = 0; invuln = 0; web = 0; cage = 0; dodge = 0; healing = 0; shoot = 0; charging = false;
        }

        void Enter(int id)
        {
            roomId = id; room = TheatreData.Rooms[id]; trialType = -1;
            enemies.Clear(); shots.Clear(); drops.Clear(); sparks.Clear(); platforms.Clear();
            px = 125; py = 570; vx = vy = 0; face = 1; cameraX = 0; grounded = true;
            melee = comboTimer = attackPulse = chargeTime = 0; combo = 0; charging = false; shoot = healing = dodge = web = cage = 0;
            airJumps = wallJumps = 0; bossStarted = false; cinema = 0; cinematicOutro = false; trialReward = false; restTimer = 0;
            progress.visited[id] = true;
            if (room.width > 1280 && room.mobs > 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = 365 + i * (room.width - 680) / 3f;
                    platforms.Add(new Rect(x, 464 - (i % 3) * 78, 155, 18));
                }
                for (int i = 0; i < room.mobs; i++)
                    enemies.Add(new Enemy(550 + i * (room.width - 740) / Mathf.Max(1, room.mobs - 1), -1, id != 0 && i % 3 == 2, ThemeIndex(room.theme), balance));
            }
            if (id == 22)
            {
                platforms.Add(new Rect(275, 493, 155, 18)); platforms.Add(new Rect(480, 410, 140, 18)); platforms.Add(new Rect(688, 330, 490, 32));
            }
            if (room.boss >= 0 && progress.defeated[room.boss])
            {
                int relic = room.boss == 1 ? 0 : room.boss == 2 ? 1 : room.boss == 4 ? 2 : room.boss == 5 ? 3 : -1;
                if (relic >= 0 && !progress.relics[relic]) drops.Add(new Drop { x = 1000, y = 555, relic = relic });
            }
            if (room.boss >= 0 && !progress.defeated[room.boss])
            {
                Enemy e = new Enemy(1000, room.boss, true, ThemeIndex(room.theme), balance);
                if (room.boss == 7) e.y = 330;
                enemies.Add(e);
            }
            Say(room.name, 2.5f);
        }

        void Say(string s, float seconds = 3) { message = s; messageTimer = seconds; }
        void Save() { if (SaveStore.Write(progress)) saveFlash = 2; else Say("Не удалось сохранить игру: " + SaveStore.Error, 5); }
        void Rest()
        {
            if (Combat || trialType >= 0) { Say("Нельзя отдыхать во время боя."); return; }
            progress.checkpoint = roomId; progress.rested[roomId] = true;
            Refill(); Enter(roomId); progress.rested[roomId] = true; restTimer = 1.1f; Save(); Tone(5);
            Say("Нити успокоились. Силы восстановлены.");
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .035f);
            time += dt;
            messageTimer = Mathf.Max(0, messageTimer - dt);
            saveFlash = Mathf.Max(0, saveFlash - dt);
            UpdateAudio(dt);
            if (mode == ScreenMode.Menu || mode == ScreenMode.Ending) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (mode == ScreenMode.Settings) mode = settingsReturn;
                else if (mode == ScreenMode.Play) mode = ScreenMode.Pause;
                else if (mode != ScreenMode.Dead) mode = ScreenMode.Play;
                return;
            }
            if (mode == ScreenMode.Dead)
            {
                deathTime += dt;
                if (deathTime > 1.3f && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))) Respawn();
                return;
            }
            if (mode != ScreenMode.Play) return;
            if (cinema > 0)
            {
                cinema -= dt;
                if (Input.GetKeyDown(KeyCode.Return)) cinema = 0;
                if (cinema <= 0 && cinematicOutro && roomId == 22) { progress.finished = true; Save(); mode = ScreenMode.Ending; }
                return;
            }
            if (Input.GetKeyDown(KeyCode.M) || Input.GetKeyDown(KeyCode.Tab)) { mode = ScreenMode.Map; return; }
            if (Input.GetKeyDown(KeyCode.J)) { mode = ScreenMode.Journal; return; }
            if (hitStop > 0) { hitStop -= dt; return; }
            shake = Mathf.MoveTowards(shake, 0, dt * 30); maskBreak = Mathf.Max(0, maskBreak - dt);
            restTimer = Mathf.Max(0, restTimer - dt);
            TickPlayer(dt);
            if (mode != ScreenMode.Play) return;
            TickEnemies(dt);
            TickShots(dt);
            TickDrops(dt);
            TickSparks(dt);
            TickTrial();
            cameraX = Mathf.Lerp(cameraX, Mathf.Clamp(px - 470, 0, trialType >= 0 ? 0 : room.width - 1280), 1 - Mathf.Exp(-dt * 8));
            if (Input.GetKeyDown(KeyCode.E)) Interact();
        }

        void TickPlayer(float dt)
        {
            invuln -= dt; lastWillGlow -= dt; dodge -= dt; melee -= dt; comboTimer -= dt; web -= dt; cage -= dt; coyote -= dt; buffer -= dt; attackPulse -= dt;
            if (dodge <= 0) stamina = Mathf.Min(MaxStamina, stamina + balance.staminaRegen * dt);
            if (grounded) coyote = .1f;
            bool jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
            if (jumpPressed) buffer = .13f;
            float move = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
            if (move != 0 && dodge <= 0) face = move;
            if ((Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)) && stamina >= balance.dashCost && dodge <= 0 && web <= 0)
            {
                stamina -= balance.dashCost; dodge = balance.dashDuration + progress.upgrades[5] * .025f; invuln = Mathf.Max(invuln, dodge); healing = shoot = 0; charging = false; Tone(2);
            }
            if (buffer > 0 && dodge <= 0 && web <= 0)
            {
                if (grounded || coyote > 0 || progress.skills[1] && airJumps < 1 || !grounded && (px <= 30 || px >= room.width - 30) && wallJumps < balance.wallLimit)
                {
                    if (!grounded && coyote <= 0)
                    {
                        if (px <= 30 || px >= room.width - 30) { wallJumps++; face = px < 40 ? 1 : -1; vx = face * balance.speed; px += face * 12; }
                        else airJumps++;
                    }
                    vy = -balance.jump; grounded = false; coyote = 0; buffer = 0; Tone(1);
                }
            }
            if ((Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.UpArrow)) && vy < -210) vy = -210;
            float speed = web > 0 ? 0 : healing > 0 || shoot > 0 ? balance.speed * .35f : balance.speed;
            vx = dodge > 0 ? face * balance.dashSpeed : Mathf.MoveTowards(vx, move * speed, dt * 2000);
            float oldY = py;
            px = Mathf.Clamp(px + vx * dt, 26, (trialType >= 0 ? 1280 : room.width) - 26);
            if (cage > 0) px = Mathf.Clamp(px, 285, 845);
            if (dodge > 0) vy = 0; else vy += balance.gravity * dt;
            py += vy * dt; grounded = false;
            if (vy >= 0)
            {
                float surface = 570;
                foreach (Rect p in platforms)
                    if (px + 18 > p.x && px - 18 < p.xMax && oldY <= p.y + 3 && py >= p.y) surface = Mathf.Min(surface, p.y);
                if (py >= surface) { py = surface; vy = 0; grounded = true; airJumps = wallJumps = 0; }
            }
            if (healing > 0)
            {
                healing -= dt;
                if (healing <= 0) { hp = Mathf.Min(MaxHealth, hp + 1); Burst(px, py - 62, new Color(1, .8f, .28f), 22); Tone(5); }
            }
            if (shoot > 0)
            {
                shoot -= dt;
                if (shoot <= 0) FirePlayer();
            }
            if (charging)
            {
                chargeTime += dt;
                if (Input.GetMouseButtonUp(1) || Input.GetKeyUp(KeyCode.K) || chargeTime > 1.3f)
                {
                    chargedShot = chargeTime > .55f; charging = false; shoot = Mathf.Max(.14f, balance.shootCast - .035f * progress.upgrades[3]);
                }
            }
            if (cage > 0 || dodge > 0 || healing > 0 || shoot > 0 || charging) return;
            if ((Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.F)) && heals > 0 && hp < MaxHealth)
            {
                heals--; healing = balance.healCast; Tone(5); return;
            }
            if ((Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.K)) && ammo > 0)
            {
                ammo--; chargedShot = false;
                if (progress.skills[2]) { charging = true; chargeTime = 0; }
                else shoot = Mathf.Max(.14f, balance.shootCast - .035f * progress.upgrades[3]);
                return;
            }
            if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton0) || Input.GetKeyDown(KeyCode.L)) && melee <= 0)
            {
                combo = comboTimer > 0 ? combo % (progress.skills[0] ? 5 : 3) + 1 : 1;
                comboTimer = balance.comboWindow; melee = Mathf.Max(.13f, balance.meleeCooldown - .025f * progress.upgrades[1]); attackPulse = .19f;
                Tone(0);
                foreach (Enemy e in enemies.ToArray())
                {
                    if (!e.Alive || e.boss >= 0 && !bossStarted) continue;
                    float range = combo == 5 ? 150 : 108;
                    if ((e.x - px) * face >= -32 - e.width / 2 && Mathf.Abs(e.x - px) <= range + e.width / 2 && py > e.y - e.height && py - 84 < e.y + 14)
                    {
                        DamageEnemy(e, Damage * (combo == 5 ? 1.85f : 1 + .1f * (combo - 1)), combo == 5 ? 32 : 14, true, combo == 5);
                        if (++ammoHits >= 3) { ammoHits = 0; ammo = Mathf.Min(MaxAmmo, ammo + 1); }
                    }
                }
            }
        }

        void FirePlayer()
        {
            Tone(3);
            shots.Add(new Shot { x = px + face * 34, y = py - 54, vx = face * 1050, life = 1.55f, radius = chargedShot ? 16 : 8, friendly = true, damage = Damage * (4 + progress.upgrades[2] * .6f) * (chargedShot ? 1.65f : 1), pierce = chargedShot ? 3 : 1 });
            Burst(px + face * 35, py - 54, Color.yellow, 9);
        }

        void Hurt(int amount, bool unavoidable = false)
        {
            if (mode != ScreenMode.Play || invuln > 0 && !unavoidable) return;
            if (willUsed && lastWillGlow > 0) return;
            damageMask = Mathf.CeilToInt(hp) - 1; hp -= amount; healing = shoot = 0; charging = false;
            invuln = balance.iFrames; maskBreak = .6f; shake = 12; Tone(4); Burst(px, py - 45, new Color(.9f, .32f, .22f), 19);
            if (hp <= 0 && progress.skills[3] && !willUsed)
            {
                hp = 1; willUsed = true; lastWillGlow = invuln = 3.2f; Say("Последняя воля!", 3); return;
            }
            if (hp <= 0) { hp = 0; mode = ScreenMode.Dead; deathTime = 0; Tone(6); }
        }

        void Respawn()
        {
            int id = progress.checkpoint; trialReturn = -1; trialType = -1;
            Refill(); Enter(id); mode = ScreenMode.Play;
        }

        void DamageEnemy(Enemy e, float amount, float poise, bool meleeHit, bool heavy = false)
        {
            if (!e.Alive) return;
            e.hp -= amount; e.balance += poise; e.balanceTimer = 3;
            hitStop = .035f; shake = 4; Burst(e.x, e.y - e.height * .64f, new Color(1, .78f, .37f), 9);
            if (e.boss >= 0)
            {
                if (e.balance >= balance.bossStagger) { e.balance = 0; e.state = EnemyState.Stagger; e.timer = 2.6f; e.repeats = 0; }
            }
            else if (!e.strong || heavy) { e.state = EnemyState.Stagger; e.timer = .37f; e.repeats = 0; }
            if (e.hp > 0) return;
            e.hp = 0; Tone(6);
            drops.Add(new Drop { x = e.x, y = e.y - 10, value = e.boss >= 0 ? 110 + e.boss * 22 : e.strong ? 24 : 10 });
            if (e.boss < 0) return;
            if (trialType >= 0) return;
            progress.defeated[e.boss] = true; if (e.boss == 7) progress.finished = true; foreach (Enemy other in enemies) if (other != e && other.boss < 0) other.hp = 0;
            shots.Clear();
            if (e.boss == 1 || e.boss == 2 || e.boss == 4 || e.boss == 5)
            {
                int relic = e.boss == 1 ? 0 : e.boss == 2 ? 1 : e.boss == 4 ? 2 : 3;
                drops.Add(new Drop { x = e.x, y = e.y - 15, relic = relic });
            }
            if (e.boss == 3) { progress.lostSouls++; progress.healsExtra++; heals = Mathf.Min(MaxHeals, heals + 1); }
            if (e.boss == 6) progress.key = true;
            if (e.boss == 0) { progress.checkpoint = roomId; progress.rested[roomId] = true; Refill(); }
            cinematicText = TheatreData.Outro[e.boss]; cinema = e.boss == 7 ? 7 : 4.5f; cinematicOutro = true; bossStarted = false;
            Save();
        }

        AttackKind Pick(Enemy e)
        {
            int n = e.sequence++;
            if (e.boss < 0)
            {
                if (e.style == 6 && e.strong && n % 3 == 1) return AttackKind.Tool;
                if (e.strong) return n % 3 == 2 ? AttackKind.Combo : AttackKind.Slam;
                return e.style > 1 && n % 2 == 1 ? AttackKind.Combo : AttackKind.Strike;
            }
            AttackKind[][] patterns = {
                new[] { AttackKind.Strike, AttackKind.Strike, AttackKind.Slam },
                new[] { AttackKind.Strike, AttackKind.Combo, AttackKind.Slam },
                new[] { AttackKind.Slam, AttackKind.Balloon, AttackKind.Fake, AttackKind.Strike },
                new[] { AttackKind.Combo, AttackKind.Web, AttackKind.Strike, AttackKind.Sweep },
                new[] { AttackKind.Combo, AttackKind.Tool, AttackKind.Summon, AttackKind.Strike },
                new[] { AttackKind.Strike, AttackKind.Gale, AttackKind.Strike, AttackKind.Dance },
                new[] { AttackKind.Strike, AttackKind.Cage, AttackKind.Combo, AttackKind.Reflect },
                new[] { AttackKind.Thread, AttackKind.Combo, AttackKind.Summon, AttackKind.Palm, AttackKind.Thread }
            };
            return patterns[e.boss][n % patterns[e.boss].Length];
        }

        float Cast(Enemy e)
        {
            switch (e.attack)
            {
                case AttackKind.Sweep: return 1.65f;
                case AttackKind.Palm: return .8f;
                case AttackKind.Thread: return 1.15f;
                case AttackKind.Dance: return .9f;
                case AttackKind.Fake: return .85f;
                case AttackKind.Slam: return .78f;
                case AttackKind.Combo: return e.boss == 5 ? .32f : .6f;
                case AttackKind.Reflect: return .3f;
                default: return e.boss == 5 ? .26f : e.boss < 0 && roomId == 0 ? .85f : .48f;
            }
        }

        void TickEnemies(float dt)
        {
            foreach (Enemy e in enemies.ToArray())
            {
                if (!e.Alive) continue;
                if (e.boss >= 0 && !bossStarted)
                {
                    if (px > (e.boss == 7 ? 690 : 330) && (e.boss != 7 || py < 380) || trialType >= 0)
                    {
                        bossStarted = true;
                        cinematicText = trialType >= 0 ? "Испытание: марионетка-хранитель." : TheatreData.Intro[e.boss]; cinema = 4.2f; cinematicOutro = false; Tone(6);
                    }
                    continue;
                }
                float dx = px - e.x, distance = Mathf.Abs(dx);
                if (e.state != EnemyState.Windup) e.face = dx < 0 ? -1 : 1;
                e.balanceTimer -= dt;
                if (e.balanceTimer <= 0) e.balance = Mathf.Max(0, e.balance - 30 * dt);
                e.timer -= dt;
                switch (e.state)
                {
                    case EnemyState.Idle:
                        if (distance < 390 || e.boss >= 0) e.state = EnemyState.Chase;
                        break;
                    case EnemyState.Chase:
                        if (e.boss < 0 && distance >= 550) { e.state = EnemyState.Idle; break; }
                        float reach = e.boss >= 0 ? (e.boss == 7 ? 650 : e.boss == 1 || e.boss == 2 || e.boss == 6 ? 320 : 210) : e.strong ? 107 : 80;
                        if (distance <= reach || e.boss == 7 || e.boss >= 0 && e.timer < -2)
                        {
                            e.attack = Pick(e); e.target = px; e.state = EnemyState.Windup; e.timer = Cast(e); e.repeats = 0;
                        }
                        else e.x = Mathf.Clamp(e.x + e.face * dt * (e.boss >= 0 ? 125 : e.strong ? 94 : 120), 55, room.width - 70);
                        break;
                    case EnemyState.Windup:
                        if (e.timer <= 0) ExecuteAttack(e);
                        break;
                    case EnemyState.Recover:
                    case EnemyState.Stagger:
                        if (e.timer <= 0)
                        {
                            if (e.repeats > 0 && e.state == EnemyState.Recover) { e.target = px; e.state = EnemyState.Windup; e.timer = e.comboDelay; }
                            else { e.repeats = 0; e.state = EnemyState.Chase; e.timer = .4f; }
                        }
                        break;
                }
            }
        }

        void ExecuteAttack(Enemy e)
        {
            float dx = Mathf.Abs(px - e.target);
            float reach = e.width * .5f + (e.boss >= 0 ? 112 : 65);
            int damage = e.strong && e.boss < 0 ? 2 : 1;
            bool sameHeight = py > e.y - e.height - 35 && py - 80 < e.y + 65;
            bool contact = Mathf.Abs(px - e.x) < reach && sameHeight;
            e.state = EnemyState.Recover;
            e.timer = e.boss >= 0 ? .85f : .7f;
            Tone(0);
            switch (e.attack)
            {
                case AttackKind.Strike:
                    if (contact || e.boss >= 0 && dx < 65 && sameHeight) Hurt(damage);
                    break;
                case AttackKind.Combo:
                    if (e.boss != 7 && Mathf.Abs(px - e.x) > reach * .7f) e.x = Mathf.Clamp(e.x + e.face * 85, 65, room.width - 65);
                    if (contact || Mathf.Abs(px - e.x) < reach && sameHeight) Hurt(damage);
                    if (e.repeats == 0) e.repeats = e.boss == 0 ? 0 : e.boss == 3 || e.boss == 4 ? 3 : 2;
                    else e.repeats--;
                    e.comboDelay = e.boss == 5 ? .2f : .3f; e.timer = .16f;
                    if (e.repeats == 0) e.timer = 1.1f;
                    break;
                case AttackKind.Slam:
                    if (dx < (e.boss >= 0 ? 135 : 100) && sameHeight) Hurt(damage);
                    e.timer = e.boss >= 0 ? 2.1f : 1.1f;
                    Burst(e.target, e.y - 10, new Color(1, .55f, .25f), 20);
                    break;
                case AttackKind.Fake:
                    e.x = Mathf.Clamp(e.target + 20, 80, room.width - 80); if (Mathf.Abs(px - e.x) < 130 && sameHeight) Hurt(1); e.timer = 1.8f; break;
                case AttackKind.Balloon:
                    for (int i = 0; i < 3; i++) EnemyShot(e, 160 + i * 55, e.y - 36 - i * 45, 1, false, true);
                    break;
                case AttackKind.Tool: EnemyShot(e, 450, e.y - 54, 1); break;
                case AttackKind.Summon:
                    if (enemies.FindAll(a => a.Alive && a.boss < 0).Count < 3)
                        enemies.Add(new Enemy(Mathf.Clamp(px + (px < 650 ? 300 : -300), 90, room.width - 90), -1, e.boss == 7, ThemeIndex(room.theme), balance));
                    e.timer = 2.8f; break;
                case AttackKind.Gale:
                    EnemyShot(e, 580, e.y - 52, 1); EnemyShot(e, 430, e.y - 135, 1); break;
                case AttackKind.Dance:
                    for (int i = 0; i < 4; i++) EnemyShot(e, 360 + i * 100, e.y - 35 - i % 2 * 100, 1);
                    e.timer = 1.35f; break;
                case AttackKind.Cage:
                    cage = 5.4f; px = Mathf.Clamp(px, 285, 845);
                    for (int i = 0; i < 3; i++) EnemyShot(e, 340 + i * 110, e.y - 35 - i * 60, 1);
                    e.timer = 2.0f; break;
                case AttackKind.Reflect:
                    e.timer = 2.5f; break;
                case AttackKind.Thread:
                    for (int i = 0; i < 6; i++) if (Mathf.Abs(px - (110 + i * 205)) < 55) { Hurt(1); break; }
                    e.timer = 1.25f; break;
                case AttackKind.Palm:
                    if (dx < 120 && sameHeight) Hurt(3);
                    e.timer = 1.7f; break;
                case AttackKind.Web:
                    EnemyShot(e, 340, e.y - 48, 0, true); break;
                case AttackKind.Sweep:
                    if (py > 505) Hurt(MaxHealth, true);
                    e.timer = 2.5f; break;
            }
        }

        void EnemyShot(Enemy e, float speed, float y, int damage, bool webShot = false, bool balloon = false)
        {
            shots.Add(new Shot { x = e.x, y = y, vx = e.face * speed, damage = damage, life = balloon ? 2.5f : 3.2f, radius = balloon ? 22 : webShot ? 14 : 9, friendly = false, pierce = 1, web = webShot, balloon = balloon });
        }

        void TickShots(float dt)
        {
            for (int i = shots.Count - 1; i >= 0; i--)
            {
                Shot s = shots[i]; s.x += s.vx * dt; s.y += s.vy * dt; s.life -= dt;
                bool remove = s.life <= 0 || s.x < 0 || s.x > room.width || platforms.Exists(p => p.Contains(new Vector2(s.x, s.y)));
                if (s.balloon && s.life <= .05f)
                {
                    Burst(s.x, s.y, new Color(1, .4f, .22f), 25);
                    if (Mathf.Abs(s.x - px) < 90 && Mathf.Abs(s.y - (py - 45)) < 90) Hurt(1);
                }
                if (s.friendly)
                {
                    foreach (Enemy e in enemies.ToArray())
                    {
                        if (!e.Alive || s.hit.Contains(e) || e.boss >= 0 && !bossStarted || Mathf.Abs(e.x - s.x) > e.width / 2 + s.radius || s.y < e.y - e.height || s.y > e.y) continue;
                        if (e.boss == 6 && e.attack == AttackKind.Reflect && (e.state == EnemyState.Recover || e.state == EnemyState.Windup))
                        {
                            Hurt(2, true); remove = true; break;
                        }
                        s.hit.Add(e); DamageEnemy(e, s.damage, 22, false);
                        if (--s.pierce <= 0) { remove = true; break; }
                    }
                }
                else if (Mathf.Abs(px - s.x) < 22 + s.radius && s.y > py - 85 - s.radius && s.y < py + s.radius)
                {
                    if (s.web) { if (invuln <= 0) { web = 2; Say("Паутина сковывает движение!"); } }
                    else if (!s.balloon) Hurt(Mathf.CeilToInt(s.damage));
                    if (!s.balloon) remove = true;
                }
                if (i < shots.Count && shots[i] == s && remove) shots.RemoveAt(i);
                if (shots.Count == 0 || mode == ScreenMode.Dead) break;
            }
        }

        void TickDrops(float dt)
        {
            for (int i = drops.Count - 1; i >= 0; i--)
            {
                Drop d = drops[i]; d.phase += dt;
                if (Mathf.Abs(px - d.x) < 90)
                {
                    if (d.relic >= 0) { progress.relics[d.relic] = true; Say("Реликвия: " + TheatreData.Relics[d.relic]); }
                    else progress.souls += d.value;
                    drops.RemoveAt(i); Tone(5); Save();
                }
            }
        }

        void Burst(float x, float y, Color c, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float a = UnityEngine.Random.Range(0, Mathf.PI * 2), speed = UnityEngine.Random.Range(70, 320), l = UnityEngine.Random.Range(.2f, .65f);
                sparks.Add(new Spark { x = x, y = y, vx = Mathf.Cos(a) * speed, vy = Mathf.Sin(a) * speed, life = l, max = l, color = c });
            }
        }

        void TickSparks(float dt)
        {
            for (int i = sparks.Count - 1; i >= 0; i--)
            {
                Spark s = sparks[i]; s.life -= dt; s.x += s.vx * dt; s.y += s.vy * dt; s.vy += 220 * dt;
                if (s.life <= 0) sparks.RemoveAt(i);
            }
        }

        void StartTrial()
        {
            trialReturn = roomId; trialType = room.trial; trialReward = false; puzzle = 0;
            enemies.Clear(); shots.Clear(); drops.Clear(); platforms.Clear(); px = 110; py = 570; cameraX = 0; vx = vy = 0; bossStarted = false;
            if (trialType == 0 || trialType == 4)
                for (int i = 0; i < 6; i++) enemies.Add(new Enemy(310 + i * 135, -1, i == 4, ThemeIndex(room.theme), balance));
            if (trialType == 1) enemies.Add(new Enemy(850, 0, true, 2, balance));
            if (trialType == 3)
                for (int i = 0; i < 5; i++) platforms.Add(new Rect(260 + i * 170, 510 - i * 58, 125, 18));
            Say(trialType == 2 ? "Головоломка: активируй знаки в порядке II, I, III." : trialType == 3 ? "Паркур: достигни золотого знака наверху." : "Испытание: победи всех кукол.", 5);
        }

        void TickTrial()
        {
            if (trialType < 0 || trialReward) return;
            if (trialType == 2 && puzzle < 3) return;
            if (trialType == 3 && !(px > 925 && px < 1075 && py < 310)) return;
            if (enemies.Exists(e => e.Alive)) return;
            trialReward = true; progress.trials[trialReturn] = true;
            if (trialType == 1 || trialType == 3) { progress.healsExtra++; heals++; Say("Испытание пройдено: вместимость лечения +1!"); }
            else { progress.lostSouls++; Say("Испытание пройдено: потерянная душа!"); }
            Tone(5); Save();
        }

        void Interact()
        {
            if (trialType >= 0)
            {
                if (trialType == 2 && !trialReward)
                {
                    int[] order = { 1, 0, 2 };
                    for (int i = 0; i < 3; i++) if (Mathf.Abs(px - (350 + i * 260)) < 70)
                    {
                        if (order[puzzle] == i) { puzzle++; Tone(5); Say("Знак принят: " + puzzle + "/3"); }
                        else { puzzle = 0; Say("Неверная последовательность. Попробуй снова."); }
                        return;
                    }
                }
                if (trialReward && px > 1000) { int id = trialReturn; trialReturn = -1; Enter(id); }
                return;
            }
            if (room.note != "" && !progress.lore[roomId] && Mathf.Abs(px - 290) < 85)
            {
                progress.lore[roomId] = true; Say(room.note, 9); Tone(5); Save(); return;
            }
            if (IsHub)
            {
                if (Mathf.Abs(px - 210) < 75) { mode = ScreenMode.Shop; return; }
                if (Mathf.Abs(px - 430) < 70) { InstallRelic(); return; }
                if (Mathf.Abs(px - 590) < 55) { if (progress.installed >= 2) Enter(11); else Say("Заперто. Ключ у Кристиана."); return; }
                int[] gateX = { 105, 330, 690, 875, 1110 };
                int[] target = { 4, 8, 14, 17, 20 };
                for (int i = 0; i < 5; i++) if (Mathf.Abs(px - gateX[i]) < 54)
                {
                    if (i == 2 && !progress.defeated[4]) Say("Дверь заела. Кристиан: путь над головами, за складами.");
                    else if (progress.installed >= i) Enter(target[i]);
                    else Say("Сначала установи реликвию на монумент.");
                    return;
                }
            }
            float restX = IsHub ? 511 : 125;
            if (room.rest && Mathf.Abs(px - restX) < 65) { Rest(); return; }
            if (room.trial >= 0 && !progress.trials[roomId] && Mathf.Abs(px - (room.width - 380)) < 80)
            {
                if (Combat) Say("Сначала избавься от преследователей."); else StartTrial();
                return;
            }
            if (room.next >= 0 && px > room.width - 135)
            {
                if (Locked) { Say("Проход закрыт, пока босс не повержен."); return; }
                if (roomId == 21 && !progress.key) { Say("Нужен ключ от Кабинета."); return; }
                if (room.boss >= 0) CollectArena();
                Enter(room.next); return;
            }
            if (px < 80 && room.boss < 0 && roomId != 0 && !IsHub && !Combat)
            {
                int previous = Array.FindIndex(TheatreData.Rooms, r => r.next == roomId);
                if (previous >= 0 && previous != roomId) Enter(previous);
                else Say("Путь назад отмечен на карте.");
            }
        }

        void CollectArena()
        {
            foreach (Drop d in drops)
            {
                if (d.relic >= 0) progress.relics[d.relic] = true;
                else progress.souls += d.value;
            }
            drops.Clear(); Save();
        }

        void InstallRelic()
        {
            if (progress.installed >= 4) { Say("Все реликвии установлены. Центральная дверь открыта."); return; }
            int i = progress.installed;
            if (!progress.relics[i]) { Say("Монумент ждёт: " + TheatreData.Relics[i]); return; }
            progress.installed++; hp = Mathf.Min(MaxHealth, hp + 1); Tone(5); Save();
            Say(i == 1 ? "Дверь заклинило. Кристиан отдаёт ключ от подсобных помещений." : "Реликвия установлена. Здоровье +1. Новый путь открыт.", 5);
        }

        void Buy(int index)
        {
            if (progress.upgrades[index] >= 5) { Say("Достигнут предел улучшения."); return; }
            int cost = balance.upgradePrices[index] * (progress.upgrades[index] + 1);
            if (progress.souls < cost) { Say("Недостаточно душ."); return; }
            progress.souls -= cost; progress.upgrades[index]++;
            if (index == 4) ammo++; if (index == 7) heals++; if (index == 6) stamina = MaxStamina;
            Tone(5); Save(); Say("Улучшение приобретено.");
        }

        void BuySkill(int index)
        {
            if (progress.skills[index]) { Say("Навык уже изучен."); return; }
            if (progress.lostSouls < 1) { Say("Нужна потерянная душа."); return; }
            progress.lostSouls--; progress.skills[index] = true; Tone(5); Save(); Say("Навык изучен.");
        }
    }
}
