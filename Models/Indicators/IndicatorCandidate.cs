using System;

namespace AccessibilityIndicators.Models.Indicators;

internal readonly struct IndicatorCandidate(int index, float priority) : IComparable<IndicatorCandidate>
{
    public readonly int Index = index;
    private readonly float _priority = priority;

    public int CompareTo(IndicatorCandidate other)
    {
        var byPriority = other._priority.CompareTo(_priority);
        return byPriority == 0 ? Index.CompareTo(other.Index) : byPriority;
    }
}
