namespace RodentDefense.Core
{
    public static class Constants
    {
        public const int GAME_SCHEMA_VERSION = 3;
        public const float DESIGN_WIDTH = 800f;
        public const float DESIGN_HEIGHT = 520f;
        public const int BASE_SLOT_COUNT = 10;
        public const int BENCH_MAX_BASE = 10;
        public const int MAX_LEAKS = 15;
        public const int BASE_HP_START = 120;
        public const int MAX_TIER = 5;
        public const float LEAK_BASE_DAMAGE = 9f;
        public const float SELL_REFUND_RATE = 0.6f;
        public const int ENTROPY_SELL_BASE = 5;
        public const int ENTROPY_SELL_PER_TIER = 4;
        public const int ENTROPY_BIAS_COST = 22;
        public const float ENTROPY_BIAS_BONUS = 0.14f;
        public const float SUMMON_RARE_DECAY = 0.03f;
        public const float INITIAL_GOLD = 150f;
        public const float INITIAL_ENTROPY = 35f;
        public const float AUTO_SAVE_INTERVAL = 2.5f;
        public const float FIXED_TICK_STEP = 1f / 60f;

        // Placement validation
        public const float PLACEMENT_MARGIN = 20f;
        public const float PLACEMENT_PATH_MIN_DIST = 22f;
        public const float PLACEMENT_MARKER_MIN_DIST = 25f;
        public const float PLACEMENT_TOWER_MIN_DIST = 32f;

        // Combat
        public const float FLYING_SPEED_BONUS = 1.3f;
        public const float FROZEN_DAMAGE_BONUS = 1.25f;
        public const float WEAKNESS_MULTIPLIER = 1.5f;
        public const float RESISTANCE_MULTIPLIER = 0.5f;
        public const float PIKA_BEACON_BOOST = 0.15f;

        // Tier scaling
        public const float TIER_DAMAGE_BASE = 1.42f;
        public const float TIER_RANGE_PER_LEVEL = 0.08f;
        public const float TIER_FIRE_RATE_PER_LEVEL = 0.05f;

        // Summon weights
        public static readonly int[] TIER_WEIGHTS = { 40, 28, 18, 10, 4 };
        public static readonly int[] ELEMENT_WEIGHTS = { 25, 25, 20, 18, 12 };

        // Tower element base costs
        public const int COST_PHYSICAL = 80;
        public const int COST_ENERGY = 100;
        public const int COST_CRYO = 90;
        public const int COST_BIO = 85;
        public const int COST_TEMPORAL = 120;
    }
}
