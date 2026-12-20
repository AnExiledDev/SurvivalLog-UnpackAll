using System;
using ExiledToolkit.Kit;

namespace UnpackAll.Core;

/// <summary>The toast a Pick up press ends with. The lines are in <see cref="Texts"/>.</summary>
public static class PickUpMessage
{
    public static string Describe(PickUpOutcome outcome, bool isChinese = false) => outcome switch
    {
        PickUpOutcome.Gone => Texts.PickUpGone.Pick(isChinese),
        PickUpOutcome.Refused refused => Texts.CantPickUp.Say(isChinese, refused.Reason),
        PickUpOutcome.NoRoom => Texts.PickUpNoRoom.Pick(isChinese),
        PickUpOutcome.Failed { TookBack: true } => Texts.PickUpFailed.Pick(isChinese),
        PickUpOutcome.Failed => Texts.PickUpFailedKept.Pick(isChinese),
        PickUpOutcome.PickedUp picked => Picked(picked, isChinese),
        _ => throw new InvalidOperationException("unknown pick up outcome " + outcome),
    };

    private static string Picked(PickUpOutcome.PickedUp picked, bool isChinese)
    {
        var line = (picked.Place == PickUpPlace.Bag ? Texts.PickedIntoBag : Texts.PickedIntoShoppingBag).Pick(isChinese);

        return picked.WasBought ? JoinTexts.Sentences(isChinese, new[] { line, Texts.NoLongerRefundable.Pick(isChinese) }) : line;
    }
}
