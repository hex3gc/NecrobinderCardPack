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
using MegaCrit.Sts2.Core.HoverTips;
using NecrobinderCardPack.Config;

namespace NecrobinderCardPack.Models
{
    [Pool(typeof(NecrobinderCardPool))]
    public class Resolve() : CustomCardModel(NecrobinderCardPackConfig.ResolveEnergy, CardType.Power, CardRarity.Rare, TargetType.None)
    {
        public override string? CustomPortraitPath => "res://NecrobinderCardPack/images/card_portraits/resolve.png";
        public override string? PortraitPath => "res://NecrobinderCardPack/images/card_portraits/resolve.png";
        public override string? BetaPortraitPath => "res://NecrobinderCardPack/images/card_portraits/resolveBeta.png";
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Ethereal)];

        protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
        {
            await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
            await PowerCmd.Apply<ResolvePower>(choiceContext, new List<Creature>() { this.Owner.Creature }, 1, this.Owner.Creature, this, false);
        }

        protected override void OnUpgrade()
        {
            this.EnergyCost.UpgradeBy(-NecrobinderCardPackConfig.ResolveEnergyUpgrade);
        }
    }
}