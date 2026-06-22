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
using NecrobinderCardPack.Models;

namespace NecrobinderCardPack.Powers
{
    public class EphemeralChainsPower : TemporaryStrengthPower, ICustomPower
    {
        public override AbstractModel OriginModel => ModelDb.Card<EphemeralChains>();
        public string CustomPackedIconPath => "res://NecrobinderCardPack/images/powers/ephemeralChainsPower.png";
        public string CustomBigIconPath => "res://NecrobinderCardPack/images/powers/ephemeralChainsPower.png";
        public string CustomBigBetaIconPath => "res://NecrobinderCardPack/images/powers/ephemeralChainsPower.png";

        protected override bool IsPositive => false;
    }
}