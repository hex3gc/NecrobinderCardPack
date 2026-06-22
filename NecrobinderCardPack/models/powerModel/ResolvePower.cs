using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Entities.Cards;
using NecrobinderCardPack.Config;

namespace NecrobinderCardPack.Powers
{
    public sealed class ResolvePower : CustomPowerModel
    {
        public override string? CustomPackedIconPath => "res://NecrobinderCardPack/images/powers/resolvePower.png";
        public override string? CustomBigIconPath => "res://NecrobinderCardPack/images/powers/resolvePower.png";
        public override string? CustomBigBetaIconPath => "res://NecrobinderCardPack/images/powers/resolvePower.png";
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Single;
        public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
        {
            if (!(power is ResolvePower))
            {
                return Task.CompletedTask;
            }
            if (power.Owner != base.Owner)
            {
                return Task.CompletedTask;
            }
            IEnumerable<CardModel> enumerable = base.Owner.Player?.PlayerCombatState?.AllCards ?? Array.Empty<CardModel>();
            foreach (CardModel item in enumerable)
            {
                TryAddEthereal(item);
            }
            return Task.CompletedTask;
        }

        public override Task AfterCardEnteredCombat(CardModel card)
        {
            TryAddEthereal(card);
            return Task.CompletedTask;
        }

        private bool TryAddEthereal(CardModel card)
        {
            if (card.Owner != base.Owner.Player)
            {
                return false;
            }
            if (card.Type != CardType.Status && card.Type != CardType.Curse)
            {
                return false;
            }

            CardCmd.ApplyKeyword(card, CardKeyword.Ethereal);
            return true;
        }
    }
}