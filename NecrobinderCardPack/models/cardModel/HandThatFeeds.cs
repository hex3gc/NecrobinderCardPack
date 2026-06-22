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
using MegaCrit.Sts2.Core.HoverTips;
using NecrobinderCardPack.Config;

namespace NecrobinderCardPack.Models
{
    [Pool(typeof(NecrobinderCardPool))]
    public class HandThatFeeds() : CustomCardModel(NecrobinderCardPackConfig.HandThatFeedsEnergy, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        public override string? CustomPortraitPath => "res://NecrobinderCardPack/images/card_portraits/handThatFeeds.png";
        public override string? PortraitPath => "res://NecrobinderCardPack/images/card_portraits/handThatFeeds.png";
        public override string? BetaPortraitPath => "res://NecrobinderCardPack/images/card_portraits/handThatFeedsBeta.png";
        protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(NecrobinderCardPackConfig.HandThatFeedsExhaust), new SummonVar(NecrobinderCardPackConfig.HandThatFeedsSummon)];
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.SummonDynamic, base.DynamicVars.Summon)];

        protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
        {
            await CreatureCmd.TriggerAnim(base.Owner.Creature, Necrobinder.GetSummonAnimIfApplicable(base.Owner.Character), Necrobinder.GetSummonDelayIfApplicable(base.Owner.Character));
            await PowerCmd.Apply<HandThatFeedsPower>(choiceContext, new List<Creature>(){ this.Owner.Creature }, DynamicVars.Summon.IntValue, this.Owner.Creature, this, false);

            CardModel cardModel = (await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, DynamicVars.Cards.IntValue), context: choiceContext, player: base.Owner, filter: null, source: this)).FirstOrDefault();
            if (cardModel != null)
            {
                await CardCmd.Exhaust(choiceContext, cardModel);
            }
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Cards.UpgradeValueBy(NecrobinderCardPackConfig.HandThatFeedsExhaustUpgrade);
        }
    }
}