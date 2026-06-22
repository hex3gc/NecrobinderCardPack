using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NecrobinderCardPack.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NecrobinderCardPack.Config;

namespace NecrobinderCardPack.Models
{
    [Pool(typeof(NecrobinderCardPool))]
    public class EphemeralChains() : CustomCardModel(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        public override string? CustomPortraitPath => "res://NecrobinderCardPack/images/card_portraits/ephemeralChains.png";
        public override string? PortraitPath => "res://NecrobinderCardPack/images/card_portraits/ephemeralChains.png";
        public override string? BetaPortraitPath => "res://NecrobinderCardPack/images/card_portraits/ephemeralChainsBeta.png";
        protected override bool HasEnergyCostX => true;
        protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(NecrobinderCardPackConfig.EphemeralChainsDamage, ValueProp.Move), new DynamicVar("StrengthLoss", (decimal)NecrobinderCardPackConfig.EphemeralChainsStrengthDebuff)];
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        {
            ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
                .WithHitCount(ResolveEnergyXValue())
                .FromCard(this)
                .Targeting(play.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }

        public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
        {
            if (dealer == Owner.Creature && cardSource == this)
            {
                await PowerCmd.Apply<EphemeralChainsPower>(choiceContext, [target], DynamicVars["StrengthLoss"].BaseValue, dealer, null);
            }
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Damage.UpgradeValueBy(NecrobinderCardPackConfig.EphemeralChainsDamageUpgrade);
        }
    }
}