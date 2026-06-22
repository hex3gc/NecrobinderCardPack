using BaseLib.Config;

namespace NecrobinderCardPack.Config
{
    [ConfigHoverTipsByDefault]
    internal class NecrobinderCardPackConfig : SimpleModConfig
    {
        // COMMON
        [ConfigSection("EphemeralChainsSection")]
            // public static bool EphemeralChainsEnabled { get; set; } = true;
            [ConfigSlider(1, 12, 1)]
            public static int EphemeralChainsDamage { get; set; } = 4;
            [ConfigSlider(1, 12, 1)]
            public static int EphemeralChainsDamageUpgrade { get; set; } = 2;
            [ConfigSlider(1, 12, 1)]
            public static int EphemeralChainsStrengthDebuff { get; set; } = 2;

        // UNCOMMON
        [ConfigSection("HandThatFeedsSection")]
            // public static bool HandThatFeedsEnabled { get; set; } = true;
            [ConfigSlider(0, 6, 1)]
            public static int HandThatFeedsEnergy { get; set; } = 1;
            [ConfigSlider(1, 12, 1)]
            public static int HandThatFeedsSummon { get; set; } = 2;
            [ConfigSlider(1, 12, 1)]
            public static int HandThatFeedsExhaust { get; set; } = 1;
            [ConfigSlider(1, 12, 1)]
            public static int HandThatFeedsExhaustUpgrade { get; set; } = 1;

        // RARE
        [ConfigSection("ResolveSection")]
            // public static bool ResolveEnabled { get; set; } = true;
            [ConfigSlider(0, 6, 1)]
            public static int ResolveEnergy { get; set; } = 3;
            [ConfigSlider(0, 6, 1)]
            public static int ResolveEnergyUpgrade { get; set; } = 1;
    }
}
