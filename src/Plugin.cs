using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

[assembly: AssemblyTitle(ExtensionRange.Plugin.ModName)]
[assembly: AssemblyVersion(ExtensionRange.Plugin.ModVersion)]

namespace ExtensionRange
{
    // Client-only and read-only: it draws local line renderers and sends nothing over the network,
    // so players without it are unaffected.
    [BepInPlugin(ModGuid, ModName, ModVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string ModGuid = "com.csimon.extensionrange";
        public const string ModName = "ExtensionRange";
        public const string ModVersion = "1.1.0";

        private ConfigEntry<bool> _enabled;
        private ConfigEntry<bool> _showSphere;
        private ConfigEntry<bool> _seeThroughWalls;
        private ConfigEntry<float> _searchDistance;
        private ConfigEntry<float> _otherStationsOpacity;
        private ConfigEntry<Color> _inRangeColor;
        private ConfigEntry<Color> _outOfRangeColor;

        private readonly List<RangeMarker> _markers = new List<RangeMarker>();
        private readonly List<CraftingStation> _nearby = new List<CraftingStation>();
        private Material _material;

        private void Awake()
        {
            _enabled = Config.Bind("General", "Enabled", true,
                "Show the reach of crafting stations while placing one of their improvements.");
            _showSphere = Config.Bind("General", "ShowSphere", true,
                "Also draw the full sphere of reach around the station, not only the ring at the height you are building at.");
            _seeThroughWalls = Config.Bind("General", "SeeThroughWalls", true,
                "Draw the range on top of walls and floors, so it stays visible from a basement.");
            _searchDistance = Config.Bind("General", "SearchDistance", 30f,
                "How far from the piece being placed to look for matching stations, in meters.");
            _otherStationsOpacity = Config.Bind("General", "OtherStationsOpacity", 0.2f,
                new ConfigDescription(
                    "How visible the stations that are not the nearest one are. 0 hides them, 1 draws them like the nearest.",
                    new AcceptableValueRange<float>(0f, 1f)));
            _inRangeColor = Config.Bind("Colors", "InRange", new Color(0.3f, 1f, 0.4f, 0.9f),
                "Color when the improvement would connect to the station.");
            _outOfRangeColor = Config.Bind("Colors", "OutOfRange", new Color(1f, 0.55f, 0.15f, 0.9f),
                "Color when the improvement is too far from the station.");
        }

        private void LateUpdate()
        {
            int used = 0;
            StationExtension extension = _enabled.Value ? SelectedExtension() : null;
            if (extension != null)
            {
                Transform ghost = extension.transform;
                bool ghostPlaced = ghost.gameObject.activeInHierarchy;
                float reach = extension.m_maxStationDistance;
                Vector3 from = ghostPlaced ? ghost.position : Player.m_localPlayer.transform.position;

                _nearby.Clear();
                CraftingStation nearest = null;
                float nearestDistance = float.MaxValue;
                foreach (CraftingStation station in CraftingStation.m_allStations)
                {
                    if (station == null || station.m_name != extension.m_craftingStation.m_name)
                    {
                        continue;
                    }
                    float distance = Vector3.Distance(station.transform.position, from);
                    if (distance > _searchDistance.Value)
                    {
                        continue;
                    }
                    _nearby.Add(station);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearest = station;
                    }
                }

                // The game connects an improvement to its closest station, so that one gets the emphasis.
                float otherOpacity = _otherStationsOpacity.Value;
                foreach (CraftingStation station in _nearby)
                {
                    bool isNearest = station == nearest;
                    if (!isNearest && otherOpacity <= 0f)
                    {
                        continue;
                    }
                    if (used == _markers.Count)
                    {
                        _markers.Add(new RangeMarker(transform, Material()));
                    }
                    Vector3 center = station.transform.position;
                    // Same test the game uses: straight-line distance between the two piece origins.
                    bool inRange = ghostPlaced && Vector3.Distance(center, ghost.position) < reach;
                    Color color = inRange ? _inRangeColor.Value : _outOfRangeColor.Value;
                    float? buildHeight = ghostPlaced ? ghost.position.y : (float?)null;
                    if (isNearest)
                    {
                        _markers[used++].Show(center, reach, buildHeight, _showSphere.Value, color, 1f);
                    }
                    else
                    {
                        color.a *= otherOpacity;
                        _markers[used++].Show(center, reach, buildHeight, false, color, 0.5f);
                    }
                }
            }
            for (int i = used; i < _markers.Count; i++)
            {
                _markers[i].Hide();
            }
        }

        private static StationExtension SelectedExtension()
        {
            Player player = Player.m_localPlayer;
            if (player == null || !player.InPlaceMode() || player.m_placementGhost == null)
            {
                return null;
            }
            StationExtension extension = player.m_placementGhost.GetComponent<StationExtension>();
            return extension != null && extension.m_craftingStation != null ? extension : null;
        }

        private Material Material()
        {
            if (_material == null)
            {
                // Built into every Unity player, so no asset bundle is needed.
                _material = new Material(Shader.Find("Hidden/Internal-Colored"));
                _material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                _material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                _material.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
                _material.SetInt("_ZWrite", 0);
                _material.renderQueue = 4000;
            }
            var zTest = _seeThroughWalls.Value
                ? UnityEngine.Rendering.CompareFunction.Always
                : UnityEngine.Rendering.CompareFunction.LessEqual;
            _material.SetInt("_ZTest", (int)zTest);
            return _material;
        }

        private void OnDestroy()
        {
            foreach (RangeMarker marker in _markers)
            {
                marker.Destroy();
            }
            _markers.Clear();
        }
    }
}
