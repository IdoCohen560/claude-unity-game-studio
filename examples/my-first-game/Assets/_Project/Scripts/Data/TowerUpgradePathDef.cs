using System;
using UnityEngine;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "New Upgrade Paths", menuName = "RodentDefense/Tower Upgrade Paths")]
    public class TowerUpgradePathDef : ScriptableObject
    {
        public UpgradePath[] Paths = new UpgradePath[3];
    }

    [Serializable]
    public struct UpgradePath
    {
        public string PathName;
        public UpgradeLevel[] Levels; // 5 levels
    }

    [Serializable]
    public struct UpgradeLevel
    {
        public string Name;
        [TextArea] public string Description;
        public int Cost;
        public float DamageMultiplier;    // 1.0 = no change
        public float FireRateMultiplier;  // 1.0 = no change
        public float RangeMultiplier;     // 1.0 = no change
        public float SplashMultiplier;    // 1.0 = no change
        public OnHitEffect AddOnHit;
        public string SpecialAbility;     // camo_detect, income_on_kill, etc.
    }
}
