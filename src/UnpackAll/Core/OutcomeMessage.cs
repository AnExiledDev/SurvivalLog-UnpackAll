using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ExiledToolkit.Kit;

namespace UnpackAll.Core;

/// <summary>
/// The toast a press ends with: what started, then each reason something was left and how many it left, so a
/// package that did not unpack is never a mystery. The lines are in <see cref="Texts"/>.
/// </summary>
public static class OutcomeMessage
{
    /// <summary>Western and full-width (Chinese) full stop, exclamation and question marks, then whitespace.</summary>
    private static readonly char[] ClosingPunctuation = { '.', '!', '?', '。', '！', '？', ' ', '\t', '\r', '\n' };

    /// <summary>Unity rich-text tags such as &lt;color=#f55&gt;, &lt;/b&gt; or &lt;#ff0000&gt;, which the game's UI renders but a toast would print.</summary>
    private static readonly Regex RichTextTag = new("</?[A-Za-z][^<>]*>|<#[0-9A-Fa-f]{3,8}>", RegexOptions.CultureInvariant);

    /// <summary>The toast for a press, or null when the press should pass without a word.</summary>
    public static string? Describe(UnpackOutcome outcome, bool isChinese = false) => outcome switch
    {
        UnpackOutcome.NoGame => null,
        UnpackOutcome.NotReady notReady => Texts.CantUnpackNow.Say(isChinese, Reason(notReady.Reason, isChinese)),
        UnpackOutcome.AlreadyUnpacking busy => Texts.AlreadyUnpacking.Say(isChinese, busy.Queued),
        UnpackOutcome.NothingToUnpack nothing => (nothing.HasLookedInStorages ? Texts.NothingAnywhere : Texts.NothingInBagOrOnFloor).Pick(isChinese),
        UnpackOutcome.QueueBusy => Texts.QueueBusy.Pick(isChinese),
        UnpackOutcome.StartFailed failed => StartFailedMessage(failed.PickedUp, failed.FromStorage, isChinese),
        UnpackOutcome.Done done => Describe(done.Tally, isChinese),
        _ => throw new InvalidOperationException("unknown unpack outcome " + outcome),
    };

    private static string Describe(UnpackTally tally, bool isChinese)
    {
        var lines = new List<string> { tally.Queued > 0 ? Texts.Unpacking.Say(isChinese, tally.Queued) : Texts.NothingUnpacked.Pick(isChinese) };

        if (tally.Dropped > 0) lines.Add(Texts.Dropped.Say(isChinese, tally.Dropped));
        if (tally.PickedUp + tally.FromStorage > 0) lines.Add(BroughtLine(tally.PickedUp, tally.FromStorage, tally.WaitingInBag, isChinese));
        if (tally.NoSpot > 0) lines.Add(Texts.NoSpot.Say(isChinese, tally.NoSpot));
        if (tally.FloorRefused > 0) lines.Add(Texts.FloorRefused.Say(isChinese, tally.FloorRefused));
        if (tally.StorageRefused > 0) lines.Add(Texts.StorageRefused.Say(isChinese, tally.StorageRefused));
        if (tally.FloorAway > 0) lines.Add(Texts.FloorAway.Say(isChinese, tally.FloorAway));
        if (tally.StorageAway > 0) lines.Add(Texts.StorageAway.Say(isChinese, tally.StorageAway));
        if (tally.StorageBehindPanel > 0) lines.Add(Texts.StorageBehindPanel.Say(isChinese, tally.StorageBehindPanel));
        if (tally.StorageUnchecked > 0) lines.Add(Texts.StorageUnchecked.Say(isChinese, tally.StorageUnchecked));
        if (tally.StorageTooBig > 0) lines.Add(Texts.StorageTooBig.Say(isChinese, tally.StorageTooBig));
        if (tally.Unusable > 0) lines.Add(UnusableLine(tally.Unusable, tally.UnusableReason, isChinese));

        return JoinTexts.Sentences(isChinese, lines);
    }

    /// <summary>The toast once the unpacks a press started have all left the queue, or null when each one used its package.</summary>
    public static string? Describe(WatchStep.Finished finished, bool isChinese = false)
    {
        var unused = finished.Started - finished.Consumed;

        if (unused <= 0) return null;

        return unused == finished.Started ? Texts.AllUnused.Say(isChinese, unused) : Texts.SomeUnused.Say(isChinese, unused, finished.Started);
    }

    /// <summary>Nothing started, so every package brought into the bag before the failure is still in it.</summary>
    private static string StartFailedMessage(int pickedUp, int fromStorage, bool isChinese)
    {
        var failed = Texts.CouldNotStart.Pick(isChinese);

        if (pickedUp + fromStorage == 0) return failed;

        return JoinTexts.Sentences(isChinese, new[] { failed, BroughtLine(pickedUp, fromStorage, waitingInBag: pickedUp + fromStorage, isChinese) });
    }

    /// <summary>Where the packages brought into the bag came from, and how many of them are still in it.</summary>
    private static string BroughtLine(int pickedUp, int fromStorage, int waitingInBag, bool isChinese)
    {
        var brought = (pickedUp, fromStorage) switch
        {
            (> 0, > 0) => Texts.BroughtFromBoth,
            (> 0, _) => Texts.BroughtFromFloor,
            _ => Texts.BroughtFromStorages,
        };
        var line = brought.Say(isChinese, pickedUp, fromStorage);

        return waitingInBag > 0 ? Texts.BroughtWaiting.Say(isChinese, waitingInBag, line) : Texts.BroughtAll.Say(isChinese, line);
    }

    private static string UnusableLine(int count, Phrase? reason, bool isChinese)
    {
        var trimmed = reason is { } given ? Reason(given, isChinese) : "";

        return trimmed.Length == 0 ? Texts.Unusable.Say(isChinese, count) : Texts.UnusableBecause.Say(isChinese, count, trimmed);
    }

    /// <summary>
    /// The reason in the player's language. The game's reasons are whole sentences, sometimes coloured with rich-text
    /// tags; the tags would print as text, and their own closing mark would double ours.
    /// </summary>
    private static string Reason(Phrase reason, bool isChinese) => RichTextTag.Replace(reason.Pick(isChinese), "").Trim().TrimEnd(ClosingPunctuation);
}
