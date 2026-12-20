using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace UnpackAll.Core;

/// <summary>
/// Every line the mod puts on screen, including its own reasons a package can't be unpacked and the toasts after a
/// press, which <see cref="OutcomeMessage"/> puts together.
/// </summary>
public static class Texts
{
    public static readonly Phrase MenuLabel = new("Unpack all", "全部拆封");

    public static readonly Phrase MenuTitle = new(
        "Unpack every package in your bag, then the ones on the floor at home, as many as you have free package spots for",
        "拆封背包里的所有包裹，再拆封家里地上的包裹，数量以空余的包裹位为限");

    /// <summary>Who a toast is from, on its first line.</summary>
    public static readonly Phrase Source = new("Unpack All", "一键拆封");

    public static readonly Phrase Failed = new("Unpack All ran into an error. See BepInEx/unpack-all.log.", "全部拆封出错了，详见 BepInEx/unpack-all.log。");

    public static readonly Phrase NoWorld = new("the game world is not loaded", "游戏世界尚未加载");

    public static readonly Phrase NoHome = new("your home is not loaded", "你的家尚未加载");

    public static readonly Phrase ReadFailed = new("the mod could not read the game, see BepInEx/unpack-all.log", "无法读取游戏数据，详见 BepInEx/unpack-all.log");

    public static readonly Phrase CheckFailed = new("the mod could not check if the package can be used, see BepInEx/unpack-all.log", "无法检查包裹能否使用，详见 BepInEx/unpack-all.log");

    public static readonly Phrase NoReasonGiven = new("the game would not allow it", "游戏不允许这样做");

    public static readonly Phrase QueueRefused = new("the game would not add it to the action queue", "游戏无法将它加入行动队列");

    /// <summary>Why Pick up is greyed out away from home.</summary>
    public static readonly Phrase NotAtHome = new("you are not at home", "你不在家");

    public static readonly Phrase SentOneToDoor = new(
        "1 crafted furniture package sent to the entryway. Remember to install it.",
        "1 件做好的家具包裹已送到玄关，记得去安装。");

    /// <summary>{0} is the number of packages sent.</summary>
    public static readonly Phrase SentToDoor = new(
        "{0} crafted furniture packages sent to the entryway. Remember to install them.",
        "{0} 件做好的家具包裹已送到玄关，记得去安装。");

    /// <summary>The entry in the game's click menu on a furniture package in the yard.</summary>
    public static readonly Phrase PickUpLabel = new("Pick up", "拿起");

    /// <summary>The entry's hover tip while it works; the tooltip does not wrap, so it stays short.</summary>
    public static readonly Phrase PickUpTip = new("Put it back in your bag. A bought package can't be returned to the shop after this.", "放回背包。买来的包裹之后无法再退货。");

    public static readonly Phrase NoBagForm = new("it can't go in a bag", "它无法放进背包");

    public static readonly Phrase BeingMoved = new("it is being moved or installed", "它正在搬动或安装");

    public static readonly Phrase PickUpGone = new("That package is no longer there.", "这个包裹已经不在了。");

    public static readonly Phrase PickUpNoRoom = new(
        "No room for the package: your bag can't carry it and the shopping bags are full. It stays in the yard.",
        "没有地方放这个包裹：背包装不下，购物袋也满了。包裹留在屋外空地上。");

    public static readonly Phrase PickUpFailed = new(
        "The package could not be taken from the yard, so it stays there. See BepInEx/unpack-all.log.",
        "无法从屋外空地拿走这个包裹，它留在原处。详见 BepInEx/unpack-all.log。");

    public static readonly Phrase PickUpFailedKept = new(
        "The package could not be taken from the yard, and the mod could not take back the one it put in your bag or shopping bag, so you may have it twice. See BepInEx/unpack-all.log.",
        "无法从屋外空地拿走这个包裹，已放进背包或购物袋的那一个也没能取回，所以你可能会有两个。详见 BepInEx/unpack-all.log。");

    public static readonly Phrase PickedIntoBag = new("Package put back in your bag.", "包裹已放回背包。");

    public static readonly Phrase PickedIntoShoppingBag = new(
        "Your bag can't carry the package, so it went into a shopping bag in the living room.",
        "背包装不下，包裹已放进客厅的购物袋。");

    public static readonly Phrase NoLongerRefundable = new("It can no longer be returned to the shop.", "它已无法再退货。");

    public static readonly Phrase PickUpError = new("Pick up ran into an error. See BepInEx/unpack-all.log.", "拿起时出错了，详见 BepInEx/unpack-all.log。");

    // The toasts after a press. {0} is a count of packages or unpacks.

    /// <summary>{0} is the game's reason, a sentence without its closing mark.</summary>
    public static readonly Phrase CantUnpackNow = new("Can't unpack right now: {0}.", "现在无法拆封：{0}。");

    public static readonly Counted AlreadyUnpacking = new(
        new("Already unpacking {0} package. Press again once it is done.", "正在拆封 {0} 个包裹，拆完后再按一次。"),
        new("Already unpacking {0} packages. Press again once they are done.", "正在拆封 {0} 个包裹，拆完后再按一次。"));

    public static readonly Phrase QueueBusy = new("Finish or cancel your queued actions first.", "请先完成或取消排队中的行动。");
    public static readonly Phrase NothingAnywhere = new("No packages in your bag, on the floor or in storages at home.", "背包、家里地上和储物家具中都没有包裹。");
    public static readonly Phrase NothingInBagOrOnFloor = new("No packages in your bag or on the floor at home.", "背包和家里地上都没有包裹。");
    public static readonly Phrase CouldNotStart = new("Could not start unpacking, see BepInEx/unpack-all.log.", "无法开始拆封，详见 BepInEx/unpack-all.log。");

    public static readonly Counted Unpacking = new(new("Unpacking {0} package.", "正在拆封 {0} 个包裹。"), new("Unpacking {0} packages.", "正在拆封 {0} 个包裹。"));
    public static readonly Phrase NothingUnpacked = new("Nothing unpacked.", "没有拆封任何包裹。");

    public static readonly Counted Dropped = new(
        new("The game took {0} unpack off the queue before it started, see BepInEx/unpack-all.log.", "{0} 个在开始前被游戏移出了队列，详见 BepInEx/unpack-all.log。"),
        new("The game took {0} unpacks off the queue before they started, see BepInEx/unpack-all.log.", "{0} 个在开始前被游戏移出了队列，详见 BepInEx/unpack-all.log。"));

    public static readonly Phrase NoSpot = new("{0} left because your home has no free package spots.", "{0} 个未拆：家里没有空余的包裹位。");

    public static readonly Counted FloorRefused = new(
        new("{0} left on the floor because your bag can't carry it.", "{0} 个留在地上：背包装不下。"),
        new("{0} left on the floor because your bag can't carry them.", "{0} 个留在地上：背包装不下。"));

    public static readonly Counted StorageRefused = new(
        new("{0} left in storages because your bag can't carry it.", "{0} 个留在储物家具中：背包装不下。"),
        new("{0} left in storages because your bag can't carry them.", "{0} 个留在储物家具中：背包装不下。"));

    public static readonly Counted FloorAway = new(
        new("{0} is on the floor at home. Go home to pick it up.", "{0} 个在家里地上：回家后才能捡起。"),
        new("{0} are on the floor at home. Go home to pick them up.", "{0} 个在家里地上：回家后才能捡起。"));

    public static readonly Counted StorageAway = new(
        new("{0} is in storages at home. Go home to unpack it.", "{0} 个在家里的储物家具中：回家后才能拆封。"),
        new("{0} are in storages at home. Go home to unpack them.", "{0} 个在家里的储物家具中：回家后才能拆封。"));

    public static readonly Phrase StorageBehindPanel = new("{0} left in storages because a window is open. Close it and press again.", "{0} 个留在储物家具中：请关闭打开的界面后再按一次。");
    public static readonly Phrase StorageUnchecked = new("{0} left in storages because the mod could not check for open windows, see BepInEx/unpack-all.log.", "{0} 个留在储物家具中：无法检查是否有打开的界面，详见 BepInEx/unpack-all.log。");
    public static readonly Phrase StorageTooBig = new("{0} left in storages because the stack is bigger than your free package spots.", "{0} 个留在储物家具中：一组包裹超过了空余的包裹位。");
    public static readonly Phrase Unusable = new("{0} can't be unpacked right now.", "{0} 个现在无法拆封。");

    /// <summary>{1} is the game's reason, a sentence without its closing mark.</summary>
    public static readonly Phrase UnusableBecause = new("{0} can't be unpacked right now: {1}.", "{0} 个现在无法拆封：{1}。");

    // Where the packages brought into the bag came from. {0} is from the floor, {1} from storages.
    public static readonly Phrase BroughtFromBoth = new("Picked up {0} from the floor and took {1} from storages", "从地上捡起 {0} 个，并从储物家具取出 {1} 个");
    public static readonly Phrase BroughtFromFloor = new("Picked up {0} from the floor", "从地上捡起 {0} 个");
    public static readonly Phrase BroughtFromStorages = new("Took {1} from storages", "从储物家具取出 {1} 个");

    /// <summary>{1} is one of the Brought lines; {0} is how many are still in the bag.</summary>
    public static readonly Counted BroughtWaiting = new(
        new("{1}. {0} is waiting in your bag.", "{1}，{0} 个在背包里等待拆封。"),
        new("{1}. {0} are waiting in your bag.", "{1}，{0} 个在背包里等待拆封。"));

    /// <summary>{0} is one of the Brought lines, when none of those packages is left in the bag.</summary>
    public static readonly Phrase BroughtAll = new("{0}.", "{0}。");

    // When the unpacks a press started have all left the queue, some without opening their package.
    public static readonly Counted AllUnused = new(
        new("{0} unpack ended without opening its package, see BepInEx/unpack-all.log.", "{0} 次拆封结束时没有打开包裹，详见 BepInEx/unpack-all.log。"),
        new("{0} unpacks ended without opening their packages, see BepInEx/unpack-all.log.", "{0} 次拆封结束时没有打开包裹，详见 BepInEx/unpack-all.log。"));

    /// <summary>{0} of the {1} unpacks did not open a package.</summary>
    public static readonly Counted SomeUnused = new(
        new("{0} of {1} unpacks ended without opening its package, see BepInEx/unpack-all.log.", "{1} 次拆封中有 {0} 次结束时没有打开包裹，详见 BepInEx/unpack-all.log。"),
        new("{0} of {1} unpacks ended without opening their packages, see BepInEx/unpack-all.log.", "{1} 次拆封中有 {0} 次结束时没有打开包裹，详见 BepInEx/unpack-all.log。"));

    /// <summary>{0} is the game's reason the package can't be picked up.</summary>
    public static readonly Phrase CantPickUp = new("Can't pick up this package: {0}.", "无法拿起这个包裹：{0}。");

    public static IReadOnlyList<Phrase> All { get; } = new[]
    {
        MenuLabel, MenuTitle, Failed, NoWorld, NoHome, ReadFailed, CheckFailed, NoReasonGiven, QueueRefused, NotAtHome, SentOneToDoor, SentToDoor,
        PickUpLabel, PickUpTip, NoBagForm, BeingMoved, PickUpGone, PickUpNoRoom, PickUpFailed, PickUpFailedKept, PickedIntoBag,
        PickedIntoShoppingBag, NoLongerRefundable, PickUpError,
    };
}
