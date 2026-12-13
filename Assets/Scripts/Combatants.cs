using UnityEngine;

namespace Abyss
{
    public enum EnemyState { Idle, Chase, Windup, Recover, Stagger }
    public enum AttackKind { Strike, Combo, Slam, Balloon, Fake, Summon, Tool, Gale, Dance, Cage, Reflect, Thread, Palm, Web, Sweep }
    public sealed class Enemy
    {
        public float x, y = 570, hp, maxHp, timer, balance, balanceTimer, target, face = -1, width, height, comboDelay;
        public int boss, sequence, repeats, style;
        public bool strong;
        public EnemyState state;
        public AttackKind attack;
        public Enemy(float x, int boss, bool strong, int style, Balance b)
        {
            this.x = x; this.boss = boss; this.strong = strong; this.style = style;
            maxHp = hp = boss >= 0 ? b.bossHealth[boss] : strong ? b.strongHealth : b.weakHealth;
            height = boss < 0 ? (strong ? 116 : 91) : new float[] { 143, 405, 280, 200, 175, 158, 300, 420 }[boss];
            width = boss < 0 ? (strong ? 74 : 58) : new float[] { 80, 210, 225, 250, 190, 85, 160, 240 }[boss];
            state = EnemyState.Idle; timer = .8f;
        }
        public bool Alive => hp > 0;
    }
    public sealed class Shot
    {
        public float x, y, vx, vy, life, radius, damage;
        public bool friendly, web, balloon;
        public int pierce;
        public readonly System.Collections.Generic.HashSet<Enemy> hit = new System.Collections.Generic.HashSet<Enemy>();
    }
    public sealed class Spark
    {
        public float x, y, vx, vy, life, max;
        public Color color;
    }
    public sealed class Drop
    {
        public float x, y, phase;
        public int value, relic = -1;
    }
}
