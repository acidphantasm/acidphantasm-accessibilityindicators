using System.Collections.Generic;
using EFT;
using AccessibilityIndicators.Helpers;
using AccessibilityIndicators.Models.Indicators;
using AccessibilityIndicators.Models.Movement;
using UnityEngine;
using UnityEngine.UI;

namespace AccessibilityIndicators.IndicatorUI;

internal class RingGraphic : Graphic
{
    internal static readonly Vector2 ReferenceResolution = new(1920f, 1080f);
    internal const float MatchWidthOrHeight = 1f;

    internal const int VisibleIndicatorLimit = 25;
    private const int TrackedSourcesPerLane = 15;
    private const float VisiblePriorityBonus = 0.32f;
    private const int OutgoingIndicatorLimit = 3;
    private const float ArcAnimationRate = 45f;
    private static readonly List<UIVertex> RibbonVertices = new(129 * IndicatorRibbon.Columns);
    private const float RingHeightFraction = 0.28f;
    private const float LaneSpacingFraction = 0.0365f;
    private const float ViewportMargin = 54f;
    internal const string DistanceFontFamily = "Consolas";
    internal const int DistanceFontSize = 23;
    internal const float GrenadeLabelScale = 0.88f;
    internal const float GrenadeLabelOffset = 0.59f;
    internal const float DistanceHalfHeight = 6.5f;
    private const int MeterCornerSegments = 4;
    private static readonly Vector2[] VoiceOval = IconContour.Circle(32, 1.34f, 0.58f).Points;
    private static readonly Vector2[] MeterCorners = CreateMeterCorners();
    internal const float MeterTextBaseScale = 0.5f;
    private const float GunshotWaveScale = 0.95f;
    private const float ElevationHalfSize = 6f;
    private const float BadgeRadius = 10.5f;
    private const float DeathIconPeakScale = 1.3f;
    
    private static readonly Color Ember = new(1f, 0.77f, 0.42f);
    private static readonly Color Ink = new(0.045f, 0.05f, 0.075f);


    private readonly Dictionary<string, IndicatorSource> _sources = new();
    private readonly List<string> _expiredSources = [];
    private int _sourceFrame;
    private readonly List<IndicatorMarker> _markers = [];
    private readonly List<IndicatorPresentation> _selected = new(VisibleIndicatorLimit);
    private List<IndicatorPresentation> _presented = new(VisibleIndicatorLimit);
    private List<IndicatorPresentation> _nextPresented = new(VisibleIndicatorLimit);
    private readonly HashSet<(string, int)> _visibleSources = [];
    private readonly HashSet<(string, int, bool)> _outgoingKeys = new(VisibleIndicatorLimit);
    private readonly Dictionary<(string, int, bool), int> _markerSlots = new(3 * TrackedSourcesPerLane);
    private readonly Dictionary<(string, int, bool), int> _selectedSlots = new(VisibleIndicatorLimit);
    private readonly Dictionary<(string, int, bool), int> _armSlots = new(VisibleIndicatorLimit);
    private bool _markerSlotsValid;
    private readonly List<IndicatorCandidate> _candidates = new(3 * TrackedSourcesPerLane);
    private readonly IndicatorMarker[] _visible = new IndicatorMarker[VisibleIndicatorLimit];
    private readonly IndicatorLayout[] _visibleLayouts = new IndicatorLayout[VisibleIndicatorLimit];
    private readonly RingArcGraphic[] _arms = new RingArcGraphic[VisibleIndicatorLimit];
    private readonly RingArcGraphic[] _visibleArms = new RingArcGraphic[VisibleIndicatorLimit];
    private readonly RingDetailsGraphic[] _meterBackings = new RingDetailsGraphic[VisibleIndicatorLimit];
    private readonly RingDetailsGraphic[] _elevationBadges = new RingDetailsGraphic[VisibleIndicatorLimit];
    private readonly string[] _detailSources = new string[VisibleIndicatorLimit];
    private readonly int[] _detailSlots = new int[VisibleIndicatorLimit];
    private readonly Text[] _distanceLabels = new Text[VisibleIndicatorLimit];
    private readonly Dictionary<int, float> _meterWidths = new();
    private readonly Dictionary<int, string> _meterLabels = new();
    private readonly int[] _labelMeters = new int[VisibleIndicatorLimit];
    private readonly float[] _labelAlphas = new float[VisibleIndicatorLimit];
    private Font _labelFont;
    private int _visibleCount;
    private float _now;
    private float _yaw;

    protected virtual RingIconGraphic CreateIcon(GameObject endpoint) => endpoint.AddComponent<RingIconGraphic>();

    protected override void Awake()
    {
        base.Awake();

        for (var i = _arms.Length - 1; i >= 0; i--)
        {
            var arm = new GameObject("Indicator Arm", typeof(RectTransform));
            arm.transform.SetParent(transform, false);
            _arms[i] = arm.AddComponent<RingArcGraphic>();
            _arms[i].raycastTarget = false;

            var endpoint = new GameObject("Indicator Icon", typeof(RectTransform));
            endpoint.transform.SetParent(arm.transform, false);
            var icon = CreateIcon(endpoint);
            icon.raycastTarget = false;
            _arms[i].Icon = icon;
            endpoint.SetActive(false);
            arm.SetActive(false);
        }

        for (var i = 0; i < VisibleIndicatorLimit; i++)
        {
            _meterBackings[i] = CreateDetails("Distance Backing");
        }

        for (var i = 0; i < VisibleIndicatorLimit; i++)
        {
            _elevationBadges[i] = CreateDetails("Elevation Badge");
        }

        _labelFont = Font.CreateDynamicFontFromOSFont(DistanceFontFamily, DistanceFontSize);
        for (var i = 0; i < _distanceLabels.Length; i++)
        {
            var child = new GameObject("Distance Label", typeof(RectTransform));
            child.SetActive(false);
            child.transform.SetParent(transform, false);

            var label = child.AddComponent<Text>();
            label.font = _labelFont;
            label.fontSize = DistanceFontSize;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.rectTransform.sizeDelta = new Vector2(160f, 58f);
            label.rectTransform.localScale = Vector3.one * MeterTextBaseScale;
            _distanceLabels[i] = label;
            _labelMeters[i] = -1;
        }
    }

    protected virtual RingDetailsGraphic CreateElevation(GameObject child) => child.AddComponent<RingDetailsGraphic>();

    private RingDetailsGraphic CreateDetails(string objectName)
    {
        var child = new GameObject(objectName, typeof(RectTransform));
        child.SetActive(false);
        child.transform.SetParent(transform, false);
        var details = objectName == "Elevation Badge" ? CreateElevation(child) : child.AddComponent<RingDetailsGraphic>();
        details.raycastTarget = false;
        return details;
    }

    protected override void OnDestroy()
    {
        if (_labelFont != null)
        {
            Destroy(_labelFont);
        }

        base.OnDestroy();
    }

    internal void Show(SoundCue cue, string id, bool isTeammate, Vector3 position, float distance, float duration, float fadeTime, Color colour, float? sourceVolume, Player source, int deathLane = 2, float? deathDetailEdge = null)
    {
        if (duration <= 0f || string.IsNullOrEmpty(id)
            || (cue != SoundCue.Death && ((_sources.TryGetValue(id, out var existing) && existing.Dead)
                || (source != null && source.HealthController?.IsAlive == false))))
        {
            return;
        }

        var marker = new IndicatorMarker
        {
            Cue = cue,
            Id = id,
            IsTeammate = isTeammate,
            WaveStart = Time.time,
            Meters = Mathf.RoundToInt(distance),
            Distance = distance,
            Proximity = GetProximity(distance),
            SourceVolume = sourceVolume,
            Start = Time.time,
            Duration = duration,
            FadeTime = fadeTime,
            RefreshAlpha = 1f,
            DeathLane = deathLane,
            DeathDetailEdge = deathDetailEdge,
            Colour = colour
        };

        var count = 0;
        var weakest = -1;
        for (var i = _markers.Count - 1; i >= 0; i--)
        {
            var other = _markers[i];
            if (other.Lane != marker.Lane)
            {
                continue;
            }
            
            if (other.Id == id)
            {
                if (other.Life(marker.Start) > 0f)
                {
                    if (cue == other.Cue)
                    {
                        marker.WaveStart = other.WaveStart;
                        marker.MovementTransition = other.MovementTransition;
                    }
                    else if (marker.Lane == 1)
                    {
                        marker.MovementTransition = new MovementTransition(other, marker.Start);
                    }

                    marker.RefreshAlpha = other.Opacity(marker.Start);
                }

                _markers[i] = marker;
                RetargetSource(id, position, source, marker);
                return;
            }
            count++;
            if (weakest < 0 || other.Priority(marker.Start) < _markers[weakest].Priority(marker.Start))
            {
                weakest = i;
            }
        }

        if (count < TrackedSourcesPerLane)
        {
            _markers.Add(marker);
            RetargetSource(id, position, source, marker);
        }
        else if (marker.DeathDetailEdge.HasValue || marker.Priority(marker.Start) >= _markers[weakest].Priority(marker.Start))
        {
            _markers[weakest] = marker;
            RetargetSource(id, position, source, marker);
        }
    }

    internal void ShowDeath(string id, bool isTeammate, Vector3? finalPosition)
    {
        var camera = Utility.GetMainPlayer()?.CameraPosition;
        if (string.IsNullOrEmpty(id) || camera == null)
        {
            return;
        }

        var tracked = _sources.TryGetValue(id, out var source);
        if (source.Dead || (!finalPosition.HasValue && !tracked))
        {
            return;
        }

        var position = finalPosition ?? source.TargetPosition;
        var distance = (position - camera.position).magnitude;
        var settings = Indicators.Deaths;
        var showSkull = settings.Allows(isTeammate) && settings.IsInRange(distance);
        if (!tracked && !showSkull)
        {
            return;
        }

        source.Dead = true;
        source.Player = null;
        source.Position = position;
        source.TargetPosition = position;
        source.Velocity = Vector3.zero;
        source.TrackUntil = 0f;
        source.PoseFrame = -1;
        _sources[id] = source;

        var deathLane = 2;
        float? deathDetailEdge = null;
        if (showSkull)
        {
            foreach (var entry in _presented)
            {
                if (entry.Marker.Id == id && (!deathDetailEdge.HasValue || entry.Marker.Lane < deathLane))
                {
                    deathLane = entry.Marker.Lane;
                    deathDetailEdge = entry.Layout.DetailEdge;
                }
            }
        }

        var now = Time.time;
        for (var i = _presented.Count - 1; i >= 0; i--)
        {
            var entry = _presented[i];
            var marker = entry.Marker;
            if (marker.Id != id)
            {
                continue;
            }

            if (!entry.Exit.HasValue)
            {
                var fade = Indicators.GetSoundSettings(marker.Cue).FadeTime;
                var opacity = marker.Opacity(now);
                if (fade <= 0f || opacity <= 0f)
                {
                    _presented.RemoveAt(i);
                    continue;
                }

                _presented[i] = new IndicatorPresentation(marker, entry.Layout, new IndicatorExit(now, fade, opacity));
            }
        }

        for (var i = _markers.Count - 1; i >= 0; i--)
        {
            if (_markers[i].Id == id)
            {
                _markers.RemoveAt(i);
            }
        }

        if (showSkull)
        {
            Show(SoundCue.Death, id, isTeammate, position, distance, settings.Duration, settings.FadeTime,
                settings.ColourFor(isTeammate), null, null, deathLane, deathDetailEdge);
        }
    }

    private void RetargetSource(string id, Vector3 position, Player player, in IndicatorMarker marker)
    {
        if (!_sources.TryGetValue(id, out var source))
        {
            if (Utility.TryGetSourcePosition(player, out var bodyPosition))
            {
                position = bodyPosition;
            }

            source.Position = position;
            source.MotionTime = marker.Start;
        }

        source.TargetPosition = position;
        if (player != null)
        {
            source.Player = player;
            var trackingTime = marker.Lane == 1 ? 0.35f : 0.23f;
            source.TrackUntil = Mathf.Max(source.TrackUntil, marker.Start + Mathf.Min(trackingTime, marker.Duration));
        }

        _sources[id] = source;
    }

    private void LateUpdate()
    {
        if (_markers.Count == 0 && _visibleCount == 0)
        {
            return;
        }

        _now = Time.time;
        var camera = Utility.GetMainPlayer()?.CameraPosition;
        _visibleCount = 0;
        
        if (!Indicators.Enable || camera == null)
        {
            _markers.Clear();
            _sources.Clear();
            _presented.Clear();
        }
        else
        {
            _sourceFrame++;
            var cameraPosition = camera.position;
            _yaw = camera.eulerAngles.y;
            for (var i = _markers.Count - 1; i >= 0; i--)
            {
                var marker = _markers[i];
                var settings = Indicators.GetSoundSettings(marker.Cue);
                marker.Duration = settings.Duration;
                marker.FadeTime = settings.FadeTime;
                if (!settings.Allows(marker.IsTeammate) || marker.Life(_now) == 0f)
                {
                    _markers.RemoveAt(i);
                    continue;
                }

                var source = _sources[marker.Id];
                var refreshed = source.PoseFrame != _sourceFrame;
                if (refreshed)
                {
                    UpdateSourcePose(ref source, cameraPosition);
                }

                source.ApplyPose(ref marker);
                if (!settings.IsInRange(marker.Distance))
                {
                    if (refreshed)
                    {
                        _sources[marker.Id] = source;
                    }

                    _markers.RemoveAt(i);
                    continue;
                }

                if (refreshed || source.UsedFrame != _sourceFrame)
                {
                    source.UsedFrame = _sourceFrame;
                    _sources[marker.Id] = source;
                }

                marker.Colour = settings.ColourFor(marker.IsTeammate);
                _markers[i] = marker;
            }
            
            SelectVisible(cameraPosition);
            PruneSources();
        }
        
        UpdateArms();
        UpdateDetails();
    }

    private void UpdateSourcePose(ref IndicatorSource source, Vector3 cameraPosition)
    {
        var elapsed = _now - source.MotionTime;
        if (elapsed > 0f && (!source.Position.Equals(source.TargetPosition) || !source.Velocity.Equals(Vector3.zero)))
        {
            const float response = 19f;
            var displacement = source.Position - source.TargetPosition;
            var step = (source.Velocity + displacement * response) * elapsed;
            var decay = Mathf.Exp(-response * elapsed);
            source.Position = source.TargetPosition + (displacement + step) * decay;
            source.Velocity = (source.Velocity - step * response) * decay;
        }

        source.MotionTime = _now;
        if (_now < source.TrackUntil && Utility.TryGetSourcePosition(source.Player, out var position))
        {
            source.TargetPosition = position;
        }
        else
        {
            source.Player = null;
        }

        var direction = source.Position - cameraPosition;
        source.Distance = direction.magnitude;
        source.Meters = Mathf.RoundToInt(source.Distance);
        source.Proximity = GetProximity(source.Distance);
        source.Bearing = Mathf.Abs(direction.x) + Mathf.Abs(direction.z) < 0.0001f ? _yaw : Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        source.Elevation = Utility.AboveOrBelowCheck(cameraPosition.y, source.Position.y);
        source.PoseFrame = _sourceFrame;
    }

    private void PruneSources()
    {
        _expiredSources.Clear();
        foreach (var entry in _sources)
        {
            if (entry.Value.UsedFrame != _sourceFrame)
            {
                _expiredSources.Add(entry.Key);
            }
        }

        foreach (var id in _expiredSources)
        {
            _sources.Remove(id);
        }
    }

    private static float GetProximity(float distance) => 1f - Mathf.InverseLerp(1f, 75f, distance);

    private void SelectVisible(Vector3 cameraPosition)
    {
        var viewport = rectTransform.rect;
        var center = viewport.center;
        var innerRadius = GetInnerRadius(viewport, out var laneSpacing);
        var activeLimit = System.Math.Min(Indicators.Display.MaxVisibleIndicators, VisibleIndicatorLimit);
        var totalLimit = System.Math.Min(activeLimit + OutgoingIndicatorLimit, VisibleIndicatorLimit);

        _nextPresented.Clear();
        _visibleSources.Clear();
        _outgoingKeys.Clear();
        _markerSlotsValid = false;
        foreach (var entry in _presented)
        {
            if (entry.Exit.HasValue)
            {
                if (_sources.TryGetValue(entry.Marker.Id, out var source) && source.Dead && source.UsedFrame != _sourceFrame)
                {
                    UpdateSourcePose(ref source, cameraPosition);
                    source.UsedFrame = _sourceFrame;
                    _sources[entry.Marker.Id] = source;
                }

                if (TryFadeSlot(entry, center, innerRadius, laneSpacing, 0f, out var fading))
                {
                    _nextPresented.Add(fading);
                    _outgoingKeys.Add(fading.Marker.Key);
                    if (source.Dead)
                    {
                        _visibleSources.Add((entry.Marker.Id, entry.Marker.Lane));
                    }
                }
            }
            else
            {
                _visibleSources.Add((entry.Marker.Id, entry.Marker.Lane));
            }
        }

        var outgoingCount = _nextPresented.Count;
        _candidates.Clear();
        for (var i = 0; i < _markers.Count; i++)
        {
            var marker = _markers[i];
            if (_outgoingKeys.Count != 0 && _outgoingKeys.Contains(marker.Key))
            {
                continue;
            }

            var priority = marker.Priority(_now);
            if (_visibleSources.Contains((marker.Id, marker.Lane)))
            {
                priority += marker.DeathDetailEdge.HasValue ? 4f : VisiblePriorityBonus;
            }

            _candidates.Add(new IndicatorCandidate(i, priority));
        }

        _candidates.Sort();
        _selected.Clear();
        _selectedSlots.Clear();
        foreach (var candidate in _candidates)
        {
            if (_selected.Count >= activeLimit)
            {
                break;
            }

            var marker = _markers[candidate.Index];
            var layout = LayoutIndicator(center, marker, innerRadius + marker.Lane * laneSpacing);
            if (!Overlaps(marker, layout, _selected))
            {
                _selectedSlots.Add(marker.Key, _selected.Count);
                _selected.Add(new IndicatorPresentation(marker, layout));
            }
        }

        var activeCount = 0;
        var retained = 0;
        var fadeLimit = ShortestEnabledDuration();
        foreach (var entry in _presented)
        {
            if (entry.Exit.HasValue)
            {
                continue;
            }

            if (_selectedSlots.TryGetValue(entry.Marker.Key, out var selectedIndex))
            {
                _nextPresented.Add(_selected[selectedIndex]);
                retained |= 1 << selectedIndex;
                activeCount++;
            }
            else if (outgoingCount < OutgoingIndicatorLimit)
            {
                if (TryFadeSlot(entry, center, innerRadius, laneSpacing, fadeLimit, out var fading))
                {
                    _nextPresented.Add(fading);
                    outgoingCount++;
                }
            }
            else if (TryReadPresentedMarker(entry, out var marker) && marker.Life(_now) > 0f)
            {
                var layout = LayoutIndicator(center, marker, innerRadius + marker.Lane * laneSpacing);
                _nextPresented.Add(new IndicatorPresentation(marker, layout));
                activeCount++;
            }
        }

        for (var i = 0; i < _selected.Count && activeCount < activeLimit && _nextPresented.Count < totalLimit; i++)
        {
            var entry = _selected[i];
            if ((retained & (1 << i)) == 0 && !Overlaps(entry.Marker, entry.Layout, _nextPresented))
            {
                _nextPresented.Add(entry);
                activeCount++;
            }
        }

        (_presented, _nextPresented) = (_nextPresented, _presented);
        foreach (var entry in _presented)
        {
            if (!entry.Exit.HasValue)
            {
                Present(entry);
            }
        }

        foreach (var entry in _presented)
        {
            if (entry.Exit.HasValue)
            {
                Present(entry);
            }
        }

        PlaceSourceDetails();

        void Present(in IndicatorPresentation entry)
        {
            _visible[_visibleCount] = entry.Marker;
            _visibleLayouts[_visibleCount++] = entry.Layout;
        }
    }

    private static float ShortestEnabledDuration()
    {
        return Mathf.Min(
            Mathf.Min(EnabledDuration(Indicators.Gunshots), EnabledDuration(Indicators.Sprinting)),
            Mathf.Min(EnabledDuration(Indicators.Walking), Mathf.Min(EnabledDuration(Indicators.Sneaking),
                Mathf.Min(EnabledDuration(Indicators.Voices), EnabledDuration(Indicators.Deaths)))));

        static float EnabledDuration(IndicatorSoundSettings settings) =>
            settings.Enabled ? settings.Duration : float.PositiveInfinity;
    }

    private void PlaceSourceDetails()
    {
        for (var index = 0; index < _visibleCount; index++)
        {
            ref var layout = ref _visibleLayouts[index];
            var marker = _visible[index];
            if (layout is { ShowMeters: false, ShowElevation: false } && !(layout.ShowIcon && marker.ExitOpacity.HasValue))
            {
                continue;
            }

            var opacity = DetailAlpha(marker);
            for (var other = 0; other < _visibleCount; other++)
            {
                if (other == index || _visible[other].Id != marker.Id)
                {
                    continue;
                }

                var otherCue = _visible[other];
                if (otherCue.Cue == SoundCue.Death && otherCue.Lane == marker.Lane && _visibleLayouts[other].ShowIcon)
                {
                    layout.ShowIcon = false;
                }

                if (otherCue.Cue == SoundCue.Death || (marker.Cue != SoundCue.Death && otherCue.Lane < marker.Lane))
                {
                    layout.ShowMeters = false;
                    layout.ShowElevation = false;
                    break;
                }

                if (marker.Cue != SoundCue.Death)
                {
                    opacity = Mathf.Max(opacity, DetailAlpha(otherCue));
                }
            }

            layout.DetailOpacity = opacity;
        }
    }

    private bool TryFadeSlot(in IndicatorPresentation entry, Vector2 center, float innerRadius, float laneSpacing,
        float fadeLimit, out IndicatorPresentation fading)
    {
        fading = default;
        var exit = entry.Exit;
        if ((exit.HasValue && exit.Value.IsComplete(_now)) || !TryReadPresentedMarker(entry, out var marker))
        {
            return false;
        }

        if (!exit.HasValue)
        {
            var duration = Mathf.Min(marker.FadeTime, fadeLimit);
            var opacity = entry.Marker.Opacity(_now);
            if (duration <= 0f || opacity <= 0f)
            {
                return false;
            }

            exit = new IndicatorExit(_now, duration, opacity);
        }

        marker.ExitOpacity = exit.Value.Opacity(_now);
        var layout = LayoutIndicator(center, marker, innerRadius + marker.Lane * laneSpacing);
        fading = new IndicatorPresentation(marker, layout, exit);
        return true;
    }

    private bool TryReadPresentedMarker(in IndicatorPresentation entry, out IndicatorMarker marker)
    {
        if (!_markerSlotsValid)
        {
            _markerSlots.Clear();
            for (var i = 0; i < _markers.Count; i++)
            {
                _markerSlots.Add(_markers[i].Key, i);
            }

            _markerSlotsValid = true;
        }

        marker = _markerSlots.TryGetValue(entry.Marker.Key, out var index) ? _markers[index] : entry.Marker;

        if (_sources.TryGetValue(marker.Id, out var pose) && pose.UsedFrame == _sourceFrame)
        {
            pose.ApplyPose(ref marker);
        }

        var settings = Indicators.GetSoundSettings(marker.Cue);
        marker.Duration = settings.Duration;
        marker.FadeTime = settings.FadeTime;
        if (!settings.Allows(marker.IsTeammate))
        {
            return false;
        }

        if (settings.IsInRange(marker.Distance))
        {
            return true;
        }

        marker = entry.Marker;
        return entry.Exit.HasValue;
    }

    private static bool Overlaps(in IndicatorMarker marker, in IndicatorLayout layout, List<IndicatorPresentation> entries)
    {
        foreach (var entry in entries)
        {
            var other = entry.Layout;
            if (!entry.Exit.HasValue && entry.Marker.Id != marker.Id && layout.Min.x < other.Max.x && layout.Max.x > other.Min.x
                && layout.Min.y < other.Max.y && layout.Max.y > other.Min.y)
            {
                return true;
            }
        }

        return false;
    }

    private IndicatorLayout LayoutIndicator(Vector2 center, IndicatorMarker marker, float radius)
    {
        var display = Indicators.Display;
        var angle = (marker.Bearing - _yaw) * Mathf.Deg2Rad;
        var direction = Direction(angle);
        var cueCenter = center + direction * radius;
        var showIcon = display.ShowIcon(marker.Cue);
        var showMeters = _labelFont != null && display.ShowsDistance(marker.Distance);
        var showElevation = display.ShowElevation && marker.Elevation != VerticalityValues.Neither;
        var arcWidth = marker.Cue switch
        {
            SoundCue.Death => 0f,
            SoundCue.Voice => Quantise(BadgeSize(marker) * 1.10f, 8f),
            _ => Quantise(ArcHalfWidth(marker), 8f)
        };
        var arcExtent = arcWidth * (marker.Cue == SoundCue.Shot ? 1.8f : 1.45f) + 2f;
        var iconExtent = Mathf.Max(showIcon ? BadgeSize(marker) : 0f, arcExtent);
        var layout = new IndicatorLayout
        {
            ArcRadius = radius,
            ArcAngle = angle,
            ArcHalfWidth = arcWidth,
            ShowIcon = showIcon,
            ShowMeters = showMeters,
            ShowElevation = showElevation,
            Min = cueCenter - Vector2.one * iconExtent,
            Max = cueCenter + Vector2.one * iconExtent
        };

        if (showIcon && marker.Cue == SoundCue.Death)
        {
            IncludeBounds(ref layout, cueCenter,
                Vector2.one * (BadgeSize(marker) * DeathIconPeakScale));
        }

        var waveEdge = RibbonHalfExtent(marker.Cue, arcWidth);
        if (marker.Cue != SoundCue.Death && marker.Lane == 1)
        {
            waveEdge *= MovementBodyProfile(0f, Quantise(MovementDistanceFalloff(marker.Distance), 64f));
        }

        var glyphEdge = showIcon ? BadgeSize(marker) * (marker.Cue == SoundCue.Shot ? 0.86f : 0.75f) : 0f;
        layout.DetailEdge = marker.DeathDetailEdge ?? Mathf.Max(waveEdge, glyphEdge);
        if (showMeters || showElevation)
        {
            var axis = new Vector2(direction.y, -direction.x);
            if (axis.x < -0.00001f)
            {
                axis = axis * -1f;
            }

            var meterHalfWidth = showMeters ? MeasureMeterHalfWidth(marker.Meters) * display.LabelScale : 0f;
            var meterHalfHeight = showMeters ? DistanceHalfHeight * display.LabelScale : 0f;
            var elevationHalfSize = (marker.Elevation is VerticalityValues.VeryFarAbove or VerticalityValues.VeryFarBelow
                ? 8f : ElevationHalfSize) * display.IconScale;
            layout.MeterHalfHeight = meterHalfHeight;
            layout.MeterHalfWidth = meterHalfWidth;
            var elevationHalfWidth = showElevation ? (Mathf.Abs(axis.x) + Mathf.Abs(axis.y)) * elevationHalfSize : 0f;
            var elevationClearance = showElevation ? (Mathf.Abs(direction.x) + Mathf.Abs(direction.y)) * elevationHalfSize : 0f;
            var gap = showMeters && showElevation ? 2f : 0f;
            const float detailOverlap = 0.55f;
            var row = cueCenter - direction * (layout.DetailEdge + Mathf.Max(meterHalfHeight, elevationClearance) - detailOverlap);

            layout.TextAxis = axis;
            layout.TextAngle = Mathf.Atan2(axis.y, axis.x) * Mathf.Rad2Deg;
            layout.Meters = row + axis * (elevationHalfWidth + gap * 0.5f);
            layout.Elevation = row - axis * (meterHalfWidth + gap * 0.5f);

            if (showMeters)
            {
                var extents = new Vector2(
                    Mathf.Abs(axis.x) * meterHalfWidth + Mathf.Abs(axis.y) * meterHalfHeight,
                    Mathf.Abs(axis.y) * meterHalfWidth + Mathf.Abs(axis.x) * meterHalfHeight);
                IncludeBounds(ref layout, layout.Meters, extents);
            }

            if (showElevation)
            {
                IncludeBounds(ref layout, layout.Elevation, Vector2.one * elevationHalfSize);
            }
        }

        return layout;
    }

    private static void IncludeBounds(ref IndicatorLayout layout, Vector2 point, Vector2 extents)
    {
        layout.Min = new Vector2(Mathf.Min(layout.Min.x, point.x - extents.x), Mathf.Min(layout.Min.y, point.y - extents.y));
        layout.Max = new Vector2(Mathf.Max(layout.Max.x, point.x + extents.x), Mathf.Max(layout.Max.y, point.y + extents.y));
    }

    private static float GetInnerRadius(Rect viewport, out float spacing)
    {
        var shortSide = Mathf.Min(viewport.width, viewport.height);
        spacing = shortSide * LaneSpacingFraction;
        var margin = Mathf.Min(ViewportMargin, shortSide * 0.12f);
        var maxInnerRadius = Mathf.Max(0f, shortSide * 0.5f - 2f * spacing - margin);
        var preferredInnerRadius = viewport.height * RingHeightFraction + Indicators.IndicatorOffset;
        return Mathf.Clamp(preferredInnerRadius, 0f, maxInnerRadius);
    }

    protected override void OnPopulateMesh(VertexHelper mesh) => mesh.Clear();

    private void UpdateArms()
    {
        var usedArms = 0;
        _armSlots.Clear();
        for (var slot = 0; slot < _arms.Length; slot++)
        {
            var arm = _arms[slot];
            if (arm.gameObject.activeSelf)
            {
                _armSlots.Add((arm.SourceId, arm.Lane, arm.IsDeath), slot);
            }
        }

        for (var i = 0; i < _visibleCount; i++)
        {
            if (_armSlots.TryGetValue(_visible[i].Key, out var slot))
            {
                _visibleArms[i] = _arms[slot];
                usedArms |= 1 << slot;
            }
            else
            {
                _visibleArms[i] = null;
            }
        }

        var freeIndex = 0;
        for (var i = 0; i < _visibleCount; i++)
        {
            var marker = _visible[i];
            var layout = _visibleLayouts[i];
            var shot = marker.Cue == SoundCue.Shot;
            var voice = marker.Cue == SoundCue.Voice;
            var death = marker.Cue == SoundCue.Death;
            var still = voice || death;
            var strength = marker.SourceVolume.HasValue ? Mathf.Clamp01(marker.SourceVolume.Value) : shot ? 0.82f : 0.48f;
            var displayColour = marker.DisplayColour(_now);
            var tint = Color.Lerp(displayColour, Color.white, voice ? 0.13f + 0.16f * strength : 0.06f);
            var display = Indicators.Display;
            var wave = still ? 0f : display.WaveIntensity * (shot ? GunshotWaveScale : 1f);
            var pulse = still ? 0f : display.PulseIntensity;
            var animate = !display.DisableAnimation && (wave > 0f || pulse > 0f);
            var age = animate ? SampleAnimationAge(_now - marker.WaveStart) : 0f;
            var travelTime = shot ? ShotTravelTime(marker.Duration) : Mathf.Min(0.54f, marker.Duration * 0.70f);
            var waveTravel = animate ? Mathf.Min(1f, age / travelTime) : 1f;
            var shapeAge = shot && wave == 0f ? 0f : age;
            var shotTravel = shot && wave > 0f ? GetShotTravel(marker) : -1f;
            var attack = shot && animate && pulse > 0f
                ? pulse * (1f - Mathf.Clamp01(SampleAnimationAge(_now - marker.Start) / 0.16f))
                : 0f;
            var alpha = MarkerAlpha(marker) * ArcDistanceOpacity(marker) * (shot ? 0.97f : voice ? 0.52f : 0.88f);
            var angleLimit = shot ? 40f * Mathf.Deg2Rad : 0.75f;
            var halfAngle = still ? 0f : Mathf.Min(angleLimit, Quantise(ArcHalfLength(marker), 4f) / Mathf.Max(1f, layout.ArcRadius));
            var transition = marker.MovementTransition;
            var weight = transition.Weight(_now);
            var movementBlend = default(MovementArcBlend);
            if (weight > 0f)
            {
                var previousAge = animate ? SampleAnimationAge(_now - transition.WaveStart) : 0f;
                var previousTravel = animate ? Mathf.Min(2f, previousAge / Mathf.Min(0.54f, transition.Duration * 0.70f)) : 2f;
                movementBlend = new MovementArcBlend(transition.Cue, previousAge, previousTravel, transition.Strength, weight);
            }

            var distanceProfile = shot ? ShotPeakDistanceScale(marker.Distance)
                : still ? 0f : MovementDistanceFalloff(marker.Distance);
            var shape = new IndicatorArcShape(marker.Cue, layout.ArcRadius, halfAngle, layout.ArcHalfWidth, strength,
                tint, wave, pulse, shapeAge, waveTravel, shotTravel, attack, Quantise(distanceProfile, 64f), movementBlend);
            var arm = _visibleArms[i];
            if (arm == null)
            {
                while ((usedArms & (1 << freeIndex)) != 0)
                {
                    freeIndex++;
                }

                usedArms |= 1 << freeIndex;
                arm = _arms[freeIndex];
                arm.SourceId = marker.Id;
                arm.Lane = marker.Lane;
                arm.IsDeath = death;
                arm.ShownAt = _now;
            }

            var siblingIndex = _arms.Length - 1 - i;
            if (arm.rectTransform.GetSiblingIndex() != siblingIndex)
            {
                arm.rectTransform.SetSiblingIndex(siblingIndex);
            }

            arm.Present(shape, layout.ArcAngle, alpha);
            if (layout.ShowIcon)
            {
                var iconCue = marker.Lane == 1 && !death ? SoundCue.Step : marker.Cue;
                var iconScale = death ? DeathBadgeScale(_now - arm.ShownAt, display) : 1f;
                arm.Icon.Draw(iconCue, layout.ArcRadius, layout.ArcAngle, Quantise(BadgeSize(marker), 8f),
                    displayColour, DetailAlpha(marker), iconScale);
            }
            else
            {
                arm.Icon.Hide();
            }
        }

        for (var i = 0; i < _arms.Length; i++)
        {
            if ((usedArms & (1 << i)) == 0)
            {
                _arms[i].Hide();
            }
        }
    }

    private static float Quantise(float value, float stepsPerUnit) => Mathf.RoundToInt(value * stepsPerUnit) / stepsPerUnit;

    private static float SampleAnimationAge(float age) => Mathf.RoundToInt(age * ArcAnimationRate) / ArcAnimationRate;

    private float GetShotTravel(IndicatorMarker marker)
    {
        if (Indicators.Display.DisableAnimation)
        {
            return -1f;
        }

        var travel = SampleAnimationAge(_now - marker.Start) / ShotTravelTime(marker.Duration);
        return travel < 1.16f ? travel : -1f;
    }

    internal static void DrawLocalArc(VertexHelper mesh, RingArcGraphic arm, in IndicatorArcShape shape)
    {
        if (shape.Cue == SoundCue.Death)
        {
            return;
        }

        if (shape.Cue == SoundCue.Voice)
        {
            DrawVoiceOval(mesh, Vector2.up * shape.Radius, shape.Width, shape.Tint);
            return;
        }

        var ribbon = IndicatorRibbon.For(shape.Cue == SoundCue.Shot, shape.HalfAngle * shape.Radius);
        var normals = arm.GetRibbonNormals(ribbon, shape.HalfAngle);
        DrawTexturedRibbon(mesh, ribbon, normals, shape);
    }

    private static float ArcHalfLength(IndicatorMarker marker)
    {
        var distance = marker.Distance;
        if (marker.Cue == SoundCue.Shot)
        {
            return 28f + 150f * ShotDistanceFalloff(distance);
        }

        var halfLength = 28f + 116f * DistanceFalloff(distance, 18f);
        return halfLength * (1f + 0.06f * (1f - Mathf.SmoothStep(0f, 1f, distance / 25f)));
    }

    private static float ArcDistanceOpacity(IndicatorMarker marker)
    {
        var farDistance = marker.Cue switch
        {
            SoundCue.Shot => 250f,
            SoundCue.Voice => 45f,
            _ => 50f
        };

        return 1f - 0.35f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(5f, farDistance, marker.Distance));
    }

    private static float ArcHalfWidth(IndicatorMarker marker)
    {
        var distance = marker.Distance;
        return marker.Cue switch
        {
            SoundCue.Shot => 2.65f + 6.4f * ShotDistanceFalloff(distance),
            _ => 1.75f + 5.65f * MovementDistanceFalloff(distance)
        };
    }

    private static float RibbonHalfExtent(SoundCue cue, float width) => width + (cue switch
    {
        SoundCue.Shot => 1.5f,
        SoundCue.Voice or SoundCue.Death => 0f,
        _ => 1.2f + 0.18f * width
    });

    private static float MovementBodyProfile(float side, float proximity)
    {
        var sideSquared = side * side;
        var center = 1f - sideSquared;
        return 1f + proximity * (0.14f * center * center - 0.46f * sideSquared);
    }

    private static float MovementDistanceFalloff(float distance)
    {
        var range = distance / 18f;
        return 1f / (1f + range * range);
    }

    private static float ShotPeakDistanceScale(float distance)
    {
        var range = Mathf.Max(0f, distance - 15f) / 30f;
        return 0.42f + 0.58f / (1f + range * range);
    }

    private static float DistanceFalloff(float distance, float scale) => scale / (scale + distance);

    private static float ShotDistanceFalloff(float distance)
    {
        var range = distance / 116f;
        return 1f / (1f + distance / 220f + range * range);
    }

    private static void DrawTexturedRibbon(VertexHelper mesh, IndicatorRibbon ribbon, Vector2[] normals, in IndicatorArcShape shape)
    {
        var cue = shape.Cue;
        var age = shape.Age;
        var waveIntensity = shape.WaveIntensity;
        var pulseIntensity = shape.PulseIntensity;
        var colour = shape.Tint;
        var movementBlend = shape.MovementBlend;
        var shot = cue == SoundCue.Shot;
        var samples = ribbon.Samples;
        var clear = WithAlpha(colour, 0f);
        var blending = movementBlend.Weight > 0f;
        var fullExtent = RibbonHalfExtent(cue, shape.Width);
        var showFront = waveIntensity > 0f || pulseIntensity > 0f;
        var frontReachedTips = shape.WaveTravel >= 1f;
        var rippleScale = shot && shape.ShotTravel is >= 0f and < 1.16f
            ? Mathf.Min(32f, shape.Width * 3.25f) * shape.DistanceProfile
                * (1f - Mathf.SmoothStep(0f, 1f, (shape.ShotTravel - 1f) / 0.16f))
            : 0f;
        RibbonVertices.Clear();

        for (var i = 0; i < samples.Length; i++)
        {
            ref readonly var sample = ref samples[i];
            var side = sample.Side;
            var signedSide = sample.SignedSide;
            var front = showFront
                ? frontReachedTips ? 1f : Mathf.SmoothStep(0f, 1f, (shape.WaveTravel - side + 0.12f) / 0.12f)
                : 0f;
            var waveFront = waveIntensity * front;
            var pulseFront = pulseIntensity * front;
            var previousFront = blending && showFront
                ? Mathf.SmoothStep(0f, 1f, (movementBlend.Travel - side + 0.12f) / 0.12f)
                : 0f;
            var alpha = colour.a * sample.EndFade;
            var normal = normals[i];
            var displacement = 0f;
            if (waveFront > 0f)
            {
                displacement = shot
                    ? (rippleScale > 0f ? GunshotWave(sample, shape.ShotTravel) * rippleScale : 0f)
                    : MovementTail(cue, side, age, sample.MovementTail);
            }

            displacement *= waveFront;
            if (blending && waveIntensity > 0f)
            {
                var previousDisplacement = MovementTail(movementBlend.Cue, side, movementBlend.Age, sample.MovementTail)
                    * (waveIntensity * previousFront);
                displacement = Mathf.Lerp(displacement, previousDisplacement, movementBlend.Weight);
            }

            var point = normal * (shape.Radius + displacement);
            var roundedProfile = shot ? sample.ShotTaper : MovementBodyProfile(side, shape.DistanceProfile);
            var extent = sample.Roundness * fullExtent * roundedProfile;
            var inner = extent;
            var outer = extent;
            float coreShift;
            Color bright;
            float coreAlpha;

            if (shot)
            {
                coreShift = 0f;
                var roughness = sample.ShotRoughness * waveFront;
                if (roughness > 0f)
                {
                    var grain = ShotGrain(signedSide, age);
                    inner *= 1f + roughness * grain;
                    outer *= 1f - roughness * grain * 0.72f;
                    coreShift = extent * 0.15f * grain * roughness * sample.ShotCoreFactor;
                }

                var ember = Color.Lerp(colour, Ember, 0.17f + 0.23f * sample.Impact);
                var glint = sample.Impact * pulseFront * 0.075f;
                bright = Color.Lerp(ember, Color.white, 0.20f + (0.21f + 0.16f * shape.Attack) * sample.Impact + glint);
                coreAlpha = alpha * (0.92f + sample.Impact * pulseFront * 0.05f);
            }
            else
            {
                var texture = MovementPulse(cue, side, age, pulseFront);
                var coreLight = MovementLight(cue, texture, shape.Strength);
                if (blending)
                {
                    var previousTexture = MovementPulse(movementBlend.Cue, side, movementBlend.Age, pulseIntensity * previousFront);
                    coreLight = Mathf.Lerp(coreLight, MovementLight(movementBlend.Cue, previousTexture, movementBlend.Strength),
                        movementBlend.Weight);
                    texture = Mathf.Lerp(texture, previousTexture, movementBlend.Weight);
                }

                coreShift = 0f;
                bright = Color.Lerp(colour, Color.white, coreLight);
                coreAlpha = alpha * (0.76f + 0.24f * texture);
            }

            var shoulder = WithAlpha(colour, alpha * (shot ? 0.54f + 0.12f * sample.Impact : 0.35f));
            var body = WithAlpha(Color.Lerp(colour, bright, shot ? 0.48f : 0.41f), alpha * (shot ? 0.87f : 0.77f));
            RibbonVertex(point - normal * inner, clear);
            RibbonVertex(point - normal * (inner * 0.72f), shoulder);
            RibbonVertex(point - normal * (inner * 0.29f), body);
            RibbonVertex(point + normal * coreShift, WithAlpha(bright, coreAlpha));
            RibbonVertex(point + normal * (outer * 0.29f), body);
            RibbonVertex(point + normal * (outer * 0.72f), shoulder);
            RibbonVertex(point + normal * outer, clear);
        }

        mesh.AddUIVertexStream(RibbonVertices, ribbon.Indices);
    }

    private static void RibbonVertex(Vector2 position, Color32 colour)
    {
        var vertex = UIVertex.simpleVert;
        vertex.position = new Vector3(position.x, position.y);
        vertex.color = colour;
        RibbonVertices.Add(vertex);
    }

    private static float ShotTravelTime(float duration) => Mathf.Min(0.48f, duration * 0.77f);

    private static float GunshotWave(in IndicatorArcSample sample, float travel)
    {
        var offset = Mathf.Abs(sample.Side - travel);
        if (offset >= 0.31f)
        {
            return 0f;
        }

        var source = sample.ShotPeak;
        var variation = Mathf.SmoothStep(0f, 1f, offset * 45f)
            * (0.62f * Mathf.Sin(offset * 113f + sample.SignedSide * 9f) + 0.31f * Mathf.Sin(offset * 183f))
            * source;
        var cycles = 7.7f * offset + 16f * offset * offset + variation / (2f * Mathf.PI);
        var waveform = 1f - 4f * Mathf.Abs(cycles - Mathf.RoundToInt(cycles));
        var damping = Mathf.Exp(-11.5f * offset) * Mathf.SmoothStep(0f, 1f, 1f - offset / 0.31f);
        var peak = 0.10f + 0.90f * source;
        return waveform * damping * peak * sample.ShotRippleTaper;
    }

    private static float ShotGrain(float signedSide, float age)
    {
        var phase = 2f * Mathf.PI * (signedSide * 7.2f - age * 2.05f);
        return 0.69f * Mathf.Sin(phase) + 0.31f * Mathf.Sin(phase * 1.73f + 0.64f);
    }

    private static float MovementTail(SoundCue cue, float side, float age, float taper)
    {
        if (taper <= 0f)
        {
            return 0f;
        }

        var (amplitude, speed) = cue switch
        {
            SoundCue.Sneak => (0.55f, 0.27f),
            SoundCue.Step => (1.3f, 0.95f),
            _ => (2.25f, 1.95f)
        };
        return amplitude * taper * Mathf.Sin(2f * Mathf.PI * (side * 1.625f - age * speed));
    }

    private static float MovementPulse(SoundCue cue, float side, float age, float pulse) =>
        pulse > 0f ? Mathf.Clamp01(0.27f + (MovementTexture(cue, side, age) - 0.27f) * pulse) : 0.27f;

    private static float MovementLight(SoundCue cue, float texture, float strength) => cue switch
    {
        SoundCue.Sneak => 0.28f + texture * 0.27f,
        SoundCue.Step => 0.27f + texture * (0.48f + 0.12f * strength),
        _ => 0.31f + texture * (0.57f + 0.10f * strength)
    };

    private static float MovementTexture(SoundCue cue, float side, float age)
    {
        var (cycles, speed) = cue switch
        {
            SoundCue.Sneak => (0.45f, 0.28f),
            SoundCue.Step => (1.25f, 1.25f),
            _ => (2.50f, 3.35f)
        };
        var pulse = 0.5f + 0.5f * Mathf.Cos(2f * Mathf.PI * (side * cycles - age * speed));
        return cue switch
        {
            SoundCue.Sneak => 0.22f + 0.36f * pulse,
            SoundCue.Step => 0.09f + 0.91f * pulse * pulse * pulse,
            _ => 0.28f + 0.72f * pulse * pulse * pulse * pulse
        };
    }

    private static void DrawVoiceOval(VertexHelper mesh, Vector2 center, float width, Color colour)
    {
        var start = mesh.currentVertCount;
        var clear = WithAlpha(colour, 0f);
        Vertex(mesh, center, colour);
        foreach (var direction in VoiceOval)
        {
            Vertex(mesh, center + direction * (width * 0.78f), colour);
            Vertex(mesh, center + direction * width, clear);
        }

        for (var i = 0; i < VoiceOval.Length; i++)
        {
            var current = start + 1 + i * 2;
            var next = start + 1 + ((i + 1) % VoiceOval.Length) * 2;
            mesh.AddTriangle(start, current, next);
            mesh.AddTriangle(current, current + 1, next);
            mesh.AddTriangle(current + 1, next + 1, next);
        }
    }

    private void UpdateDetails()
    {
        var usedSlots = 0;
        for (var i = 0; i < _visibleCount; i++)
        {
            _detailSlots[i] = -1;
            var layout = _visibleLayouts[i];
            if (layout is { ShowMeters: false, ShowElevation: false })
            {
                continue;
            }

            for (var slot = 0; slot < _detailSources.Length; slot++)
            {
                if ((usedSlots & (1 << slot)) == 0 && _detailSources[slot] == _visible[i].Id)
                {
                    _detailSlots[i] = slot;
                    usedSlots |= 1 << slot;
                    break;
                }
            }
        }

        var freeSlot = 0;
        var labelScale = MeterTextBaseScale * Indicators.Display.LabelScale;
        for (var i = 0; i < _visibleCount; i++)
        {
            var layout = _visibleLayouts[i];
            if (layout is { ShowMeters: false, ShowElevation: false })
            {
                continue;
            }

            var marker = _visible[i];
            var slot = _detailSlots[i];
            if (slot < 0)
            {
                while ((usedSlots & (1 << freeSlot)) != 0)
                {
                    freeSlot++;
                }

                slot = freeSlot;
                usedSlots |= 1 << slot;
                _detailSources[slot] = marker.Id;
            }

            var label = _distanceLabels[slot];
            var labelWasVisible = label.gameObject.activeSelf;
            if (labelWasVisible != layout.ShowMeters)
            {
                label.gameObject.SetActive(layout.ShowMeters);
            }

            if (layout.ShowMeters)
            {
                if (_labelMeters[slot] != marker.Meters)
                {
                    _labelMeters[slot] = marker.Meters;
                    label.text = GetMeterLabel(marker.Meters);
                }

                var rect = label.rectTransform;
                rect.anchoredPosition = layout.Meters;
                if (!Mathf.Approximately(rect.localScale.x, labelScale))
                {
                    rect.localScale = Vector3.one * labelScale;
                }

                var backing = _meterBackings[slot];
                backing.DrawBacking(layout.Meters, layout.TextAngle, layout.MeterHalfWidth, layout.MeterHalfHeight,
                    layout.DetailOpacity);
                rect.localRotation = backing.rectTransform.localRotation;
                if (!labelWasVisible || !Mathf.Approximately(_labelAlphas[slot], layout.DetailOpacity))
                {
                    _labelAlphas[slot] = layout.DetailOpacity;
                    label.canvasRenderer.SetAlpha(layout.DetailOpacity);
                }
            }
            else
            {
                _meterBackings[slot].Hide();
            }

            if (layout.ShowElevation)
            {
                _elevationBadges[slot].DrawElevation(layout.Elevation, marker.Elevation, Indicators.Display.IconScale,
                    layout.DetailOpacity);
            }
            else
            {
                _elevationBadges[slot].Hide();
            }
        }

        for (var slot = 0; slot < _detailSources.Length; slot++)
        {
            if ((usedSlots & (1 << slot)) != 0 || _detailSources[slot] == null)
            {
                continue;
            }

            _detailSources[slot] = null;
            _distanceLabels[slot].gameObject.SetActive(false);
            _meterBackings[slot].Hide();
            _elevationBadges[slot].Hide();
        }
    }

    internal Font LabelFont
    {
        get => _labelFont;
    }

    internal string GetMeterLabel(int meters)
    {
        if (!_meterLabels.TryGetValue(meters, out var label))
        {
            label = $"{meters}m";
            _meterLabels.Add(meters, label);
        }

        return label;
    }

    internal float MeasureMeterHalfWidth(int meters)
    {
        if (_meterWidths.TryGetValue(meters, out var halfWidth))
        {
            return halfWidth;
        }

        var sample = _distanceLabels[0];
        var settings = sample.GetGenerationSettings(Vector2.zero);
        var width = sample.cachedTextGeneratorForLayout.GetPreferredWidth(GetMeterLabel(meters), settings) / sample.pixelsPerUnit;
        halfWidth = Mathf.Max(DistanceHalfHeight, width * MeterTextBaseScale * 0.5f + 3f);
        _meterWidths[meters] = halfWidth;
        return halfWidth;
    }

    private static Vector2[] CreateMeterCorners()
    {
        var corners = new Vector2[4 * (MeterCornerSegments + 1)];
        for (var i = 0; i < corners.Length; i++)
        {
            var corner = i / (MeterCornerSegments + 1);
            var fraction = (float)(i % (MeterCornerSegments + 1)) / MeterCornerSegments;
            corners[i] = Direction((corner + fraction) * Mathf.PI * 0.5f);
        }

        return corners;
    }

    internal static void DrawMeterBacking(VertexHelper mesh, float halfWidth, float halfHeight, Vector2 center = default)
    {
        var perimeter = MeterCorners.Length;
        var radius = 2f * halfHeight / DistanceHalfHeight;
        const float feather = 0.8f;
        var colour = WithAlpha(Ink, 0.58f);
        var start = mesh.currentVertCount;
        Vertex(mesh, center, colour);
        var fade = WithAlpha(colour, 0f);

        for (var i = 0; i < perimeter; i++)
        {
            var corner = i / (MeterCornerSegments + 1);
            var offset = MeterCorners[i];
            var x = corner < 2 ? halfWidth - radius : radius - halfWidth;
            var y = corner is 0 or 3 ? halfHeight - radius : radius - halfHeight;
            var cornerCenter = center + new Vector2(x, y);
            Vertex(mesh, cornerCenter + offset * radius, colour);
            Vertex(mesh, cornerCenter + offset * (radius + feather), fade);

            var current = start + 1 + 2 * i;
            var next = start + 1 + 2 * ((i + 1) % perimeter);
            mesh.AddTriangle(start, current, next);
            mesh.AddTriangle(current, current + 1, next);
            mesh.AddTriangle(current + 1, next + 1, next);
        }
    }

    private static float DeathBadgeScale(float age, in IndicatorDisplaySettings display)
    {
        if (display.DisableAnimation)
        {
            return 1f;
        }

        const float peakTime = 0.10f;
        const float settleTime = 0.34f;
        var pulse = age < peakTime
            ? Mathf.SmoothStep(0f, 1f, age / peakTime)
            : Mathf.SmoothStep(1f, 0f, (age - peakTime) / (settleTime - peakTime));
        return 1f + pulse * (DeathIconPeakScale - 1f) * Mathf.Clamp01(display.PulseIntensity);
    }

    private static float BadgeSize(IndicatorMarker marker) => (marker.Cue == SoundCue.Shot
        ? BadgeRadius + 3f * DistanceFalloff(marker.Distance, 15f)
        : BadgeRadius) * Indicators.Display.IconScale;

    private float DetailAlpha(IndicatorMarker marker) => MarkerAlpha(marker) * (marker.Cue == SoundCue.Voice ? 0.72f : 1f);

    private float MarkerAlpha(IndicatorMarker marker) => (marker.ExitOpacity ?? marker.Opacity(_now)) * Indicators.Display.IndicatorOpacity;

    private static Vector2 Direction(float radians) => new(Mathf.Sin(radians), Mathf.Cos(radians));
    private static Color WithAlpha(Color colour, float alpha) => new(colour.r, colour.g, colour.b, alpha);

    private static void Vertex(VertexHelper mesh, Vector2 point, Color colour)
    {
        mesh.AddVert(new Vector3(point.x, point.y), colour, Vector2.zero);
    }
}
