using System.Collections.Generic;
using UnityEngine;

namespace AccessibilityIndicators.Models.Grenades;

internal sealed class GrenadePinPulses
{
    private readonly Dictionary<string, GrenadePin> _pulses = new();
    private readonly List<string> _expired = [];

    public Dictionary<string, GrenadePin>.ValueCollection Active
    {
        get => _pulses.Values;
    }

    public void Start(string sourceId, Vector3 position, float now, GrenadeKind kind)
    {
        if (!_pulses.TryGetValue(sourceId, out var pulse) || !pulse.IsActive(now))
        {
            _pulses[sourceId] = new GrenadePin(position, now, kind);
        }
    }

        public void RemoveExpired(float now)
    {
        _expired.Clear();
        foreach (var entry in _pulses)
        {
            if (!entry.Value.IsActive(now))
            {
                _expired.Add(entry.Key);
            }
        }

        foreach (var sourceId in _expired)
        {
            _pulses.Remove(sourceId);
        }
    }

    public void Clear() => _pulses.Clear();
}
