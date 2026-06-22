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
    public sealed class HandThatFeedsPower : CustomPowerModel
    {
        public override string? CustomPackedIconPath => "res://NecrobinderCardPack/images/powers/handThatFeedsPower.png";
        public override string? CustomBigIconPath => "res://NecrobinderCardPack/images/powers/handThatFeedsPower.png";
        public override string? CustomBigBetaIconPath => "res://NecrobinderCardPack/images/powers/handThatFeedsPower.png";
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Counter;
        public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool _)
        {
            if (card.Owner.Creature == base.Owner)
            {
                await OstyCmd.Summon(choiceContext, Owner.Player, this.Amount, null);
            }
        }
        public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
        {
            if (participants.Contains(base.Owner) && this is HandThatFeedsPower)
            {
                Flash();
                await PowerCmd.Remove(this);
            }
        }
    }
}