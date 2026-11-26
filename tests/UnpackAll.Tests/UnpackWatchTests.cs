using System.Collections.Generic;
using UnpackAll.Core;
using Xunit;

namespace UnpackAll.Tests;

public class UnpackWatchTests
{
    private const long First = 101;
    private const long Second = 102;
    private const long Arrived = 900;

    [Fact]
    public void Nothing_is_said_while_the_started_unpacks_wait_untouched_in_the_queue()
    {
        var watch = new UnpackWatch(started: 2, Bag((First, 2)));

        Assert.Equal(new WatchStep.Quiet(), watch.Observe(pending: 2, Bag((First, 2)), now: 1));
        Assert.Equal(new WatchStep.Quiet(), watch.Observe(pending: 2, Bag((First, 2)), now: 5));
    }

    [Fact]
    public void Each_unpack_that_leaves_the_queue_is_reported_with_the_packages_used_so_far()
    {
        var watch = new UnpackWatch(started: 2, Bag((First, 2)));

        Assert.Equal(new WatchStep.Changed(Pending: 1, Consumed: 1), watch.Observe(pending: 1, Bag((First, 1)), now: 1));
    }

    [Fact]
    public void An_unpack_that_left_the_queue_and_used_its_package_finishes_clean()
    {
        var watch = new UnpackWatch(started: 1, Bag((First, 1)));

        watch.Observe(pending: 0, Bag(), now: 1);

        Assert.Equal(new WatchStep.Finished(Started: 1, Consumed: 1), watch.Observe(pending: 0, Bag(), now: 1 + UnpackWatch.SettleSeconds));
        Assert.True(watch.IsFinished);
    }

    [Fact]
    public void An_unpack_that_left_the_queue_with_its_package_still_in_the_bag_finishes_as_unused()
    {
        var watch = new UnpackWatch(started: 1, Bag((First, 1)));

        Assert.Equal(new WatchStep.Changed(Pending: 0, Consumed: 0), watch.Observe(pending: 0, Bag((First, 1)), now: 1));
        Assert.Equal(new WatchStep.Finished(Started: 1, Consumed: 0), watch.Observe(pending: 0, Bag((First, 1)), now: 1 + UnpackWatch.SettleSeconds));
    }

    [Fact]
    public void A_package_used_up_just_after_its_unpack_left_the_queue_still_counts_as_used()
    {
        var watch = new UnpackWatch(started: 1, Bag((First, 1)));

        watch.Observe(pending: 0, Bag((First, 1)), now: 1);

        Assert.Equal(new WatchStep.Quiet(), watch.Observe(pending: 0, Bag((First, 1)), now: 1 + (UnpackWatch.SettleSeconds / 2)));
        Assert.Equal(new WatchStep.Changed(Pending: 0, Consumed: 1), watch.Observe(pending: 0, Bag(), now: 1 + (UnpackWatch.SettleSeconds * 0.75)));
        Assert.Equal(new WatchStep.Finished(Started: 1, Consumed: 1), watch.Observe(pending: 0, Bag(), now: 1 + UnpackWatch.SettleSeconds));
    }

    [Fact]
    public void A_use_that_comes_back_into_the_queue_holds_off_the_finish()
    {
        var watch = new UnpackWatch(started: 1, Bag((First, 1)));

        watch.Observe(pending: 0, Bag((First, 1)), now: 1);
        watch.Observe(pending: 1, Bag((First, 1)), now: 2);

        Assert.Equal(new WatchStep.Quiet(), watch.Observe(pending: 1, Bag((First, 1)), now: 1 + (UnpackWatch.SettleSeconds * 3)));
        Assert.False(watch.IsFinished);
    }

    [Fact]
    public void A_package_of_the_same_kind_that_arrives_during_the_watch_does_not_hide_one_that_was_opened()
    {
        // A craft finishing into the bag, or a pickup, while the press's packages are opened. Counting the kind's total
        // would see 2 before and 2 after, and say the opened package was never used.
        var watch = new UnpackWatch(started: 2, Bag((First, 1), (Second, 1)));

        watch.Observe(pending: 0, Bag((Arrived, 2)), now: 1);

        Assert.Equal(new WatchStep.Finished(Started: 2, Consumed: 2), watch.Observe(pending: 0, Bag((Arrived, 2)), now: 1 + UnpackWatch.SettleSeconds));
    }

    [Fact]
    public void Units_added_to_a_stack_that_was_not_opened_do_not_cancel_one_that_was()
    {
        var watch = new UnpackWatch(started: 1, Bag((First, 1), (Second, 1)));

        watch.Observe(pending: 0, Bag((Second, 3)), now: 1);

        Assert.Equal(new WatchStep.Finished(Started: 1, Consumed: 1), watch.Observe(pending: 0, Bag((Second, 3)), now: 1 + UnpackWatch.SettleSeconds));
    }

    [Fact]
    public void Packages_added_to_the_bag_while_watching_never_count_as_used()
    {
        var watch = new UnpackWatch(started: 1, Bag((First, 1)));

        watch.Observe(pending: 0, Bag((First, 3), (Arrived, 1)), now: 1);

        Assert.Equal(new WatchStep.Finished(Started: 1, Consumed: 0), watch.Observe(pending: 0, Bag((First, 3), (Arrived, 1)), now: 1 + UnpackWatch.SettleSeconds));
    }

    [Fact]
    public void A_finished_watch_stays_quiet()
    {
        var watch = new UnpackWatch(started: 1, Bag((First, 1)));

        watch.Observe(pending: 0, Bag(), now: 1);
        watch.Observe(pending: 0, Bag(), now: 1 + UnpackWatch.SettleSeconds);

        Assert.Equal(new WatchStep.Quiet(), watch.Observe(pending: 0, Bag(), now: 10));
    }

    [Fact]
    public void A_look_that_finds_nothing_changed_makes_no_new_step()
    {
        // The watcher looks twice a second for as long as unpacks run; a quiet look should cost no allocation.
        var watch = new UnpackWatch(started: 2, Bag((First, 2)));

        var first = watch.Observe(pending: 2, Bag((First, 2)), now: 1);

        Assert.Same(first, watch.Observe(pending: 2, Bag((First, 2)), now: 1.5));
    }

    [Fact]
    public void A_package_that_joins_the_stack_after_one_was_opened_does_not_hide_that_one()
    {
        // Two in the stack, one opened, then a pickup of the same kind lands on the same stack.
        var watch = new UnpackWatch(started: 2, Bag((First, 2)));

        watch.Observe(pending: 1, Bag((First, 1)), now: 1);
        watch.Observe(pending: 1, Bag((First, 2)), now: 1.5);
        watch.Observe(pending: 0, Bag((First, 2)), now: 2);

        Assert.Equal(new WatchStep.Finished(Started: 2, Consumed: 1), watch.Observe(pending: 0, Bag((First, 2)), now: 2 + UnpackWatch.SettleSeconds));
    }

    [Fact]
    public void The_bag_the_watch_started_from_is_its_own_copy()
    {
        // The watcher fills one dictionary on every look, so the watch must not keep reading the caller's.
        var bag = Bag((First, 1));
        var watch = new UnpackWatch(started: 1, bag);

        bag.Clear();
        watch.Observe(pending: 0, Bag(), now: 1);

        Assert.Equal(new WatchStep.Finished(Started: 1, Consumed: 1), watch.Observe(pending: 0, Bag(), now: 1 + UnpackWatch.SettleSeconds));
    }

    private static Dictionary<long, int> Bag(params (long Item, int Units)[] stacks)
    {
        var bag = new Dictionary<long, int>();

        foreach (var (item, units) in stacks) bag[item] = units;

        return bag;
    }
}
