using System.Collections.Generic;
using AccessibilityIndicators.Models.Grenades;
using Comfort.Common;
using EFT;
using EFT.CameraControl;
using EFT.InventoryLogic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

namespace AccessibilityIndicators.IndicatorUI;

internal sealed class GrenadeGraphic : MonoBehaviour
{
    private static readonly AccessTools.FieldRef<Grenade, bool> IsPlanted = AccessTools.FieldRefAccess<Grenade, bool>("_isPlantedItem");
    private static readonly AccessTools.FieldRef<SmokeGrenade, float> SmokeEmissionStart = AccessTools.FieldRefAccess<SmokeGrenade, float>("_emissionStart");

    private static GrenadeGraphic active;
    private static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");
    private static readonly int DstBlend = Shader.PropertyToID("_DstBlend");
    private static readonly int Cull = Shader.PropertyToID("_Cull");
    private static readonly int ZWrite = Shader.PropertyToID("_ZWrite");
    private static readonly int ZTest = Shader.PropertyToID("_ZTest");
    private readonly Dictionary<int, GrenadeTrack> _tracks = new();
    private readonly GrenadePinPulses _pins = new();
    private readonly List<int> _removedTracks = [];
    private GrenadeMesh _geometry = new();
    private GrenadeMesh _uploadedGeometry;
    private Mesh _mesh;
    private Material _material;
    private GrenadeMesh _overlayGeometry = new();
    private GrenadeMesh _uploadedOverlayGeometry;
    private Mesh _overlayMesh;
    private Material _overlayMaterial;
    private Canvas _canvas;
    private GrenadeDistanceLabels _distanceLabels;
    private bool? _occlusion;
    private int _frame;
    private Vector3 _previousCameraPosition;
    private Vector3 _previousRight;
    private Vector3 _previousUp;

    private void Awake()
    {
        var shader = Shader.Find("Hidden/Internal-Colored");
        if (shader == null)
        {
            Plugin.LogSource.LogWarning("Could not find the shader for grenade indicators.");
            return;
        }

        _material = new Material(shader) { renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent };
        _material.SetInt(SrcBlend, (int)BlendMode.SrcAlpha);
        _material.SetInt(DstBlend, (int)BlendMode.OneMinusSrcAlpha);
        _material.SetInt(Cull, (int)CullMode.Off);
        _material.SetInt(ZWrite, 0);
        _mesh = new Mesh { name = "Grenade Indicators" };
        _mesh.MarkDynamic();

        _overlayMaterial = new Material(_material)
        {
            renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent + 1
        };
        _overlayMaterial.SetInt(ZTest, (int)CompareFunction.Always);
        _overlayMesh = new Mesh { name = "Grenade Overlay" };
        _overlayMesh.MarkDynamic();
        
        _canvas = GetComponent<Canvas>();
        
        active = this;
    }

    internal void SetLabelStyle(RingGraphic ring)
    {
        if (_canvas != null)
        {
            _distanceLabels = new GrenadeDistanceLabels(_canvas, ring);
        }
    }

    private void OnDestroy()
    {
        if (active == this)
        {
            active = null;
        }

        Destroy(_mesh);
        Destroy(_material);
        Destroy(_overlayMesh);
        Destroy(_overlayMaterial);
    }

    public static GrenadeKind GetThrowType(ThrowWeapType? type) => type switch
    {
        ThrowWeapType.flash_grenade or ThrowWeapType.stun_grenade => GrenadeKind.Flashbang,
        ThrowWeapType.smoke_grenade => GrenadeKind.Smoke,
        _ => GrenadeKind.Explosive
    };

    public static void ShowPin(string profileId, Vector3 position, GrenadeKind kind)
    {
        if (active != null && Indicators.Enable && !string.IsNullOrEmpty(profileId))
        {
            active._pins.Start(profileId, position, Time.time, kind);
        }
    }

    private void LateUpdate()
    {
        _distanceLabels?.BeginFrame();
        
        var world = Singleton<GameWorld>.Instance;
        var camera = CameraManager.Exist ? CameraManager.Instance.Camera : null;
        if (!Indicators.Enable || world == null || camera == null || _material == null)
        {
            _pins.Clear();
            _tracks.Clear();
            _distanceLabels?.EndFrame();
            return;
        }

        _geometry.Clear();
        _overlayGeometry.Clear();

        var now = Time.time;
        var view = camera.transform;
        var cameraPosition = view.position;
        var right = view.right;
        var up = view.up;
        var steadyView = cameraPosition.Equals(_previousCameraPosition) && right.Equals(_previousRight) && up.Equals(_previousUp);
        _previousCameraPosition = cameraPosition;
        _previousRight = right;
        _previousUp = up;
        
        var settings = Indicators.Grenades;
        var trailDistanceSquared = settings.TrailDistance * settings.TrailDistance;
        var iconDistanceSquared = settings.IconDistance * settings.IconDistance;
        _frame++;

        if ((settings.TrailDistance > 0f || settings.IconDistance > 0f) && (settings.ShowExplosive || settings.ShowSmoke || settings.ShowFlashbang))
        {
            foreach (var throwable in world.Grenades.GetValuesEnumerator())
            {
                if (throwable is not Grenade grenade 
                    || grenade == null || !grenade.isActiveAndEnabled
                    || IsPlanted(grenade) || (grenade is SmokeGrenade smoke && SmokeEmissionStart(smoke) > 0f))
                {
                    continue;
                }

                var position = grenade.transform.position;
                var distanceSquared = (position - cameraPosition).sqrMagnitude;
                var showTrail = settings.ShowTrail && settings.TrailDistance > 0f && distanceSquared <= trailDistanceSquared;
                var showIcon = settings.IconDistance > 0f && distanceSquared <= iconDistanceSquared;
                if (!showTrail && !showIcon)
                {
                    continue;
                }

                var kind = grenade switch
                {
                    StunGrenade => GrenadeKind.Flashbang,
                    SmokeGrenade => GrenadeKind.Smoke,
                    _ => GetThrowType(grenade.WeaponSource?.ThrowType)
                };

                if (!settings.Shows(kind))
                {
                    continue;
                }

                if (!_tracks.TryGetValue(grenade.Id, out var track) || track.Grenade != grenade)
                {
                    track = new GrenadeTrack(grenade);
                    _tracks[grenade.Id] = track;
                }

                track.SeenFrame = _frame;
                if (track.Body == null)
                {
                    continue;
                }

                if (showTrail)
                {
                    var sleeping = track.Body.IsSleeping();
                    var speedSquared = sleeping ? 0f : track.Body.velocity.sqrMagnitude;
                    _geometry.DrawTrail(track.Trail, position, cameraPosition, now, speedSquared, sleeping);
                }
                else
                {
                    track.Trail.Clear();
                }

                if (showIcon)
                {
                    DrawGrenadeBadge(camera, cameraPosition, right, up, position, Mathf.Sqrt(distanceSquared), kind, settings, track, now);
                }
            }
        }

        _removedTracks.Clear();
        foreach (var entry in _tracks)
        {
            if (entry.Value.SeenFrame != _frame)
            {
                _removedTracks.Add(entry.Key);
            }
        }

        foreach (var id in _removedTracks)
        {
            _tracks.Remove(id);
        }

        if (_geometry.Indices.Count > 0)
        {
            if (_occlusion != settings.Occlusion)
            {
                _occlusion = settings.Occlusion;
                _material.SetInt(ZTest, (int)(settings.Occlusion ? CompareFunction.LessEqual : CompareFunction.Always));
            }

            Submit(ref _geometry, ref _uploadedGeometry, _mesh, _material, camera, steadyView);
        }

        if (_pins.Active.Count > 0)
        {
            DrawPins(cameraPosition, right, up, now, settings);
        }

        if (_overlayGeometry.Indices.Count > 0)
        {
            Submit(ref _overlayGeometry, ref _uploadedOverlayGeometry, _overlayMesh, _overlayMaterial, camera, steadyView);
        }

        _distanceLabels?.EndFrame();
    }

    private void DrawGrenadeBadge(Camera camera, Vector3 cameraPosition, Vector3 right, Vector3 up,
        Vector3 position, float distance, GrenadeKind kind, GrenadeDisplaySettings settings, GrenadeTrack track, float now)
    {
        var badgeSize = GrenadeMesh.BadgeSize(distance);
        var badgePosition = position;
        var projection = camera.WorldToViewportPoint(badgePosition);
        var width = camera.pixelWidth;
        var height = camera.pixelHeight;
        var relative = badgePosition - cameraPosition;
        var viewOffset = new Vector2(Vector3.Dot(relative, right), Vector3.Dot(relative, up));
        var icon = settings.IconFor(kind);
        var display = Indicators.Display;
        var meters = display.ShowsGrenadeDistance(distance) ? Mathf.RoundToInt(distance) : -1;
        var rect = camera.pixelRect;
        var scale = Mathf.Max(0.001f, _canvas.scaleFactor);
        Vector2 pixel;
        float size;
        if (GrenadeEdge.TryPlace(projection, viewOffset, width, height, now, ref track.Edge, out var edge, out var direction))
        {
            if (!settings.ShowOffScreenIndicators)
            {
                return;
            }

            pixel = rect.center + edge;
            size = GrenadeEdge.BadgeSize(width, height);
        }
        else
        {
            if (!settings.ShowIcon)
            {
                icon = null;
                if (meters < 0)
                {
                    return;
                }
            }

            if (settings.Occlusion && !BadgeIsVisible(track, cameraPosition, badgePosition, right * badgeSize, up * badgeSize, now))
            {
                return;
            }

            var outer = camera.WorldToViewportPoint(badgePosition + up * badgeSize);
            size = Mathf.Abs(outer.y - projection.y) * height;
            pixel = rect.min + new Vector2(projection.x * width, projection.y * height);
        }

        _distanceLabels?.ShowOnHud(track.Grenade.Id, meters, (pixel - _canvas.pixelRect.center) / scale,
            display.LabelScale, icon, size / scale, settings.IconFillColour, settings.IconFillOpacity, direction);
    }

    private static bool BadgeIsVisible(GrenadeTrack track, Vector3 origin, Vector3 center, Vector3 right, Vector3 up, float now)
    {
        const float positionToleranceSquared = 0.0004f;
        if (now < track.VisibilityExpires && (origin - track.VisibilityOrigin).sqrMagnitude < positionToleranceSquared
            && (center - track.VisibilityCenter).sqrMagnitude < positionToleranceSquared
            && (right - track.VisibilityRight).sqrMagnitude < positionToleranceSquared
            && (up - track.VisibilityUp).sqrMagnitude < positionToleranceSquared)
        {
            return track.BadgeVisible;
        }

        track.BadgeVisible = ClearTo(origin, center)
            || ClearTo(origin, center + right * 0.52f) || ClearTo(origin, center - right * 0.52f)
            || ClearTo(origin, center + up * 0.52f) || ClearTo(origin, center - up * 0.52f)
            || ClearTo(origin, center + (right + up) * 0.37f) || ClearTo(origin, center + (right - up) * 0.37f)
            || ClearTo(origin, center + (up - right) * 0.37f) || ClearTo(origin, center - (right + up) * 0.37f);
        track.VisibilityOrigin = origin;
        track.VisibilityCenter = center;
        track.VisibilityRight = right;
        track.VisibilityUp = up;
        track.VisibilityExpires = now + 0.05f;
        return track.BadgeVisible;
    }

    private static bool ClearTo(Vector3 origin, Vector3 target) =>
        !Physics.Linecast(origin, target, LayersMaskController.GrenadeObstaclesColliderMask, QueryTriggerInteraction.Ignore);

    private static void Submit(ref GrenadeMesh geometry, ref GrenadeMesh uploaded, Mesh mesh, Material material, Camera camera, bool steadyView)
    {
        var vertexCountChanged = uploaded == null || uploaded.Vertices.Count != geometry.Vertices.Count;
        var sameIndices = !vertexCountChanged && HaveSameIndices(geometry.Indices, uploaded.Indices);
        if (!steadyView || !sameIndices || !HaveSameVertices(geometry, uploaded))
        {
            if (vertexCountChanged)
            {
                mesh.Clear();
            }

            mesh.SetVertices(geometry.Vertices);
            mesh.SetColors(geometry.Colours);
            if (!sameIndices)
            {
                mesh.SetTriangles(geometry.Indices, 0);
            }
            else
            {
                mesh.RecalculateBounds();
            }

            (geometry, uploaded) = (uploaded ?? new GrenadeMesh(), geometry);
        }

        Graphics.DrawMesh(mesh, Matrix4x4.identity, material, 0, camera);
    }

    private static bool HaveSameVertices(GrenadeMesh first, GrenadeMesh second)
    {
        for (var i = 0; i < first.Vertices.Count; i++)
        {
            if (!first.Vertices[i].Equals(second.Vertices[i]))
            {
                return false;
            }

            var left = first.Colours[i];
            var right = second.Colours[i];
            if (left.r != right.r || left.g != right.g || left.b != right.b || left.a != right.a)
            {
                return false;
            }
        }

        return true;
    }

    private static bool HaveSameIndices(List<int> first, List<int> second)
    {
        if (first.Count != second.Count)
        {
            return false;
        }

        for (var i = 0; i < first.Count; i++)
        {
            if (first[i] != second[i])
            {
                return false;
            }
        }

        return true;
    }

    private void DrawPins(Vector3 cameraPosition, Vector3 right, Vector3 up, float now, GrenadeDisplaySettings settings)
    {
        _pins.RemoveExpired(now);
        foreach (var pulse in _pins.Active)
        {
            if (pulse.InRange(cameraPosition, settings))
            {
                _overlayGeometry.DrawPin(pulse.Position, cameraPosition, right, up, now - pulse.Time, Indicators.Display.DisableAnimation);
            }
        }
    }
}
