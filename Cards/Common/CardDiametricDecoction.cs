using Nickel;
using System.Collections.Generic;
using System.Reflection;

namespace DragonOfTruth01.GizmoTheFoxCCMod.Cards;

internal sealed class CardDiametricDecoction : Card, IGizmoTheFoxCCModCard
{
    public static void Register(IModHelper helper)
    {
        var entry = helper.Content.Cards.RegisterCard("Diametric Decoction", new()
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = ModEntry.Instance.GizmoTheFoxCCMod_Character_Deck.Deck,
                rarity = Rarity.common,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "Diametric Decoction", "name"]).Localize
        });
    }

    public override CardData GetData(State state)
    {
        CardData data = new CardData()
        {
            art = upgrade == Upgrade.None ? (flipped ? ModEntry.Instance.GizmoTheFoxCCMod_CardDiametricDecoctionBGBottom.Sprite : ModEntry.Instance.GizmoTheFoxCCMod_CardDiametricDecoctionBGTop.Sprite)
                                          : (upgrade == Upgrade.B ? ModEntry.Instance.GizmoTheFoxCCMod_CardDiametricDecoctionBG.Sprite
                                                                  : (flipped ? ModEntry.Instance.GizmoTheFoxCCMod_CardDiametricDecoctionBGBottomSplit.Sprite : ModEntry.Instance.GizmoTheFoxCCMod_CardDiametricDecoctionBGTopSplit.Sprite)),
            cost = upgrade == Upgrade.B ? 0 : 1,
            exhaust = upgrade == Upgrade.B,
            recycle = upgrade != Upgrade.B,
            floppable = upgrade != Upgrade.B
        };
        return data;
    }
    public override List<CardAction> GetActions(State s, Combat c)
    {
        List<CardAction> actions = new();

        switch (upgrade)
        {
            case Upgrade.None:
                actions = new()
                {
                    new AAttune()
                    {
                        elementBitfieldModifier = AttunementManager.EarthBitMask,
                        disabled = flipped
                    },
                    new AAttune()
                    {
                        elementBitfieldModifier = AttunementManager.WindBitMask,
                        disabled = flipped
                    },
                    new ADummyAction(),
                    new AAttune()
                    {
                        elementBitfieldModifier = AttunementManager.FireBitMask,
                        disabled = !flipped
                    },
                    new AAttune()
                    {
                        elementBitfieldModifier = AttunementManager.WaterBitMask,
                        disabled = !flipped
                    }
                };
                break;

            case Upgrade.A:
                actions = new()
                {
                    new AAttune()
                    {
                        elementBitfieldModifier = AttunementManager.EarthBitMask,
                        disabled = flipped
                    },
                    new AAttune()
                    {
                        elementBitfieldModifier = AttunementManager.WindBitMask,
                        disabled = flipped
                    },
                    new AAttune()
                    {
                        elementBitfieldModifier = AttunementManager.FireBitMask,
                        disabled = !flipped
                    },
                    new AAttune()
                    {
                        elementBitfieldModifier = AttunementManager.WaterBitMask,
                        disabled = !flipped
                    },
                    new AStatus()
                    {
                        status = Status.drawNextTurn,
                        statusAmount = 1,
                        targetPlayer = true
                    }
                };
                break;

            case Upgrade.B:
                actions = new()
                {
                    new AAttuneRandomRepeater
                    {
                        execCount = 4
                    }
                };
                break;
        }
        return actions;
    }
}
