using UnityEngine;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "New Ability", menuName = "RodentDefense/Ability Definition")]
    public class AbilityDef : ScriptableObject
    {
        [Header("Identity")]
        public string AbilityId;
        public string DisplayName;
        [TextArea] public string Description;
        public string IconName;
        public Color AbilityColor = Color.white;
        public KeyCode DefaultKey = KeyCode.Alpha1;

        [Header("Behavior")]
        public float Cooldown = 60f;
        public int MaxUsesPerRun; // 0 = unlimited
        public bool RequiresTarget;
        public float TargetRadius;

        [Header("Effect")]
        public float BaseDamage;
        public float DamagePerWave; // added per wave index
        public float Duration;      // for timed effects (gold rush, cryo blast)
        public float HealAmount;    // for emergency repair
    }
}
