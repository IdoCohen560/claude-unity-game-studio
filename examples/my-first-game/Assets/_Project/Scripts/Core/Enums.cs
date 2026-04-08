namespace RodentDefense.Core
{
    public enum DamageType
    {
        Physical,
        Energy,
        Cryo,
        Bio,
        Temporal,
        True
    }

    public enum TowerElement
    {
        Physical,
        Energy,
        Cryo,
        Bio,
        Temporal
    }

    public enum TargetMode
    {
        Nearest,
        Furthest,
        Weakest,
        Strongest,
        Fastest
    }

    public enum StatusType
    {
        Slow,
        Burn,
        Poison,
        Stun,
        Freeze,
        ArmorShred,
        Vulnerability,
        Regen,
        ShieldBreak,
        PhaseLock,
        Phasing,
        SpeedBurst
    }

    public enum ProjectileBehavior
    {
        Homing,
        Piercing,
        Chain,
        Mortar,
        Beam
    }

    public enum GamePhase
    {
        ModifierChoice,
        Prep,
        Fighting,
        Ended
    }

    public enum DifficultyMode
    {
        Normal,
        Hard,
        Nightmare
    }

    public enum EnemyAbility
    {
        None,
        HealAura,
        SplitOnDeath,
        Regen,
        ShieldRegen,
        PhaseShift,
        SpeedBurst,
        Summon,
        Enrage
    }

    public enum ModifierCategory
    {
        Offense,
        Defense,
        Economy,
        Utility,
        Curse
    }
}
