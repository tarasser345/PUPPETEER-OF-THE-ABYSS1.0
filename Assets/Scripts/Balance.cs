using UnityEngine;

namespace Abyss
{
    [CreateAssetMenu(menuName = "Puppeteer/Balance")]
    public sealed class Balance : ScriptableObject
    {
        public int health = 5, ammo = 3, heals = 3, damage = 10, strongHealth = 70, weakHealth = 30;
        public float speed = 285, gravity = 1560, jump = 660, stamina = 100, dashCost = 30, dashDuration = .23f, dashSpeed = 850, staminaRegen = 35, shootCast = .38f, healCast = .8f, meleeCooldown = .31f, comboWindow = .75f, iFrames = .7f, wallLimit = 2, bossStagger = 75;
        public int[] bossHealth = { 145, 300, 340, 275, 370, 420, 450, 560 };
        public int[] upgradePrices = { 45, 55, 60, 65, 75, 55, 55, 90 };
    }
}
