using System;
using UnityEngine;
using RodentDefense.Core;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "New Tower", menuName = "RodentDefense/Tower Definition")]
    public class TowerDef : ScriptableObject
    {
        [Header("Identity")]
        public string TowerId;
        public string DisplayName;
        [TextArea] public string Description;
        public TowerElement Element;
        public Sprite Icon;
        public Color PrimaryColor = Color.white;

        [Header("Base Stats")]
        public float Range = 100f;
        public float FireRate = 1f;
        public float BaseDamage = 10f;
        public DamageType DamageType = DamageType.Physical;

        [Header("Projectile")]
        public ProjectileBehavior ProjectileBehavior = ProjectileBehavior.Homing;
        public float ProjectileSpeed = 500f;
        public float SplashRadius;
        public int PierceCount;
        public int ChainCount;

        [Header("Special")]
        public float SlowMultiplier; // passive slow aura (ice_vole=0.72, gravity_mole=0.6)
        public OnHitEffect[] OnHitEffects;

        [Header("Upgrades")]
        public TowerUpgradePathDef UpgradePaths;

        /// <summary>Base cost by element + power factor.</summary>
        public int GetBaseCost()
        {
            int elementCost = Element switch
            {
                TowerElement.Physical => Constants.COST_PHYSICAL,
                TowerElement.Energy => Constants.COST_ENERGY,
                TowerElement.Cryo => Constants.COST_CRYO,
                TowerElement.Bio => Constants.COST_BIO,
                TowerElement.Temporal => Constants.COST_TEMPORAL,
                _ => 100
            };
            float powerFactor = 1f + (BaseDamage / 50f) + (Range / 300f);
            return Mathf.RoundToInt(elementCost * powerFactor * 0.5f);
        }
    }
}
