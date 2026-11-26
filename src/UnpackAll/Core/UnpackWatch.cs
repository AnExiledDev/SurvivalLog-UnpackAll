using System;
using System.Collections.Generic;

namespace UnpackAll.Core;

/// <summary>
/// Follows the unpacks a press started until none is left with the character, and tells apart an unpack that used its
/// package from one that left the queue with the package still in the bag. The game drops an unpack it cannot carry
/// out without a word, so this is the only way such a press is found out. Used packages are read off the bag: an
/// unpack takes its package out of the bag when it runs. The bag is counted per stack, by item id, so a package of the
/// same kind that arrives while the watch runs (a craft, a pickup) is not taken for one that was never opened. Each
/// stack's lowest count is kept, so a package that joins a stack after one of it was opened does not hide that one.
/// </summary>
public sealed class UnpackWatch
{
    /// <summary>How long the queue must stay empty before the verdict, so a package used up a moment after its unpack left the queue still counts.</summary>
    public const double SettleSeconds = 2;

    /// <summary>Made once: most looks find nothing changed, and the watcher looks twice a second.</summary>
    private static readonly WatchStep Quiet = new WatchStep.Quiet();

    private readonly int _started;
    private readonly Dictionary<long, int> _bagBefore;
    private readonly Dictionary<long, int> _lowest;
    private int _lastPending;
    private int _lastConsumed;
    private double? _emptySince;

    /// <param name="started">The unpacks seen in the character's queue right after the press started them.</param>
    /// <param name="bag">The units in each stack of those packages' kinds in the bag at that moment, by item id.</param>
    public UnpackWatch(int started, IReadOnlyDictionary<long, int> bag)
    {
        _started = Math.Max(0, started);
        _bagBefore = new Dictionary<long, int>(bag);
        _lowest = new Dictionary<long, int>(bag);
        _lastPending = _started;
    }

    public bool IsFinished { get; private set; }

    /// <param name="pending">The uses of the started packages' kinds still with the character, waiting or running.</param>
    /// <param name="bag">The units in each stack of those kinds in the bag now, by item id.</param>
    /// <param name="now">Seconds on any clock that only moves forward.</param>
    public WatchStep Observe(int pending, IReadOnlyDictionary<long, int> bag, double now)
    {
        if (IsFinished) return Quiet;

        var consumed = Math.Clamp(UnitsGone(bag), 0, _started);
        var isChanged = pending != _lastPending || consumed != _lastConsumed;
        _lastPending = pending;
        _lastConsumed = consumed;

        if (pending > 0) _emptySince = null;
        else _emptySince ??= now;

        if (_emptySince is { } emptySince && now - emptySince >= SettleSeconds)
        {
            IsFinished = true;

            return new WatchStep.Finished(_started, consumed);
        }

        return isChanged ? new WatchStep.Changed(pending, consumed) : Quiet;
    }

    /// <summary>
    /// What left the stacks that were there at the start, from the lowest each one has been. New stacks, and units added
    /// to an old one, count for nothing.
    /// </summary>
    private int UnitsGone(IReadOnlyDictionary<long, int> bag)
    {
        var gone = 0;

        foreach (var (item, before) in _bagBefore)
        {
            var now = bag.TryGetValue(item, out var units) ? units : 0;
            var lowest = Math.Min(_lowest[item], now);

            _lowest[item] = lowest;
            gone += Math.Max(0, before - lowest);
        }

        return gone;
    }
}

/// <summary>What one look at the started unpacks found.</summary>
public abstract record WatchStep
{
    private WatchStep()
    {
    }

    public sealed record Quiet : WatchStep;

    /// <summary>Pending uses are still with the character; Consumed packages have left the bag since the start.</summary>
    public sealed record Changed(int Pending, int Consumed) : WatchStep;

    /// <summary>The queue has held none of the started unpacks for a while: Consumed of the Started used their package.</summary>
    public sealed record Finished(int Started, int Consumed) : WatchStep;
}
