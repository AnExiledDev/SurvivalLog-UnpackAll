using UnpackAll.Core;
using Xunit;

namespace UnpackAll.Tests;

public class PickUpMessageTests
{
    [Fact]
    public void A_refused_pick_up_gives_the_reason_in_the_players_language()
    {
        var refused = new PickUpOutcome.Refused(Texts.NotAtHome);

        Assert.Equal("Can't pick up this package: you are not at home.", PickUpMessage.Describe(refused, isChinese: false));
        Assert.Equal("无法拿起这个包裹：你不在家。", PickUpMessage.Describe(refused, isChinese: true));
    }

    [Fact]
    public void A_bought_package_also_says_it_can_no_longer_be_returned()
    {
        var bought = new PickUpOutcome.PickedUp(PickUpPlace.Bag, WasBought: true);

        Assert.Equal("Package put back in your bag. It can no longer be returned to the shop.", PickUpMessage.Describe(bought, isChinese: false));
        Assert.Equal("包裹已放回背包。它已无法再退货。", PickUpMessage.Describe(bought, isChinese: true));
        Assert.Equal("Package put back in your bag.", PickUpMessage.Describe(new PickUpOutcome.PickedUp(PickUpPlace.Bag, WasBought: false), isChinese: false));
    }
}
