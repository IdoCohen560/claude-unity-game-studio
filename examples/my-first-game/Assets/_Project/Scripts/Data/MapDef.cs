using System;
using UnityEngine;

namespace RodentDefense.Data
{
    [CreateAssetMenu(fileName = "New Map", menuName = "RodentDefense/Map Definition")]
    public class MapDef : ScriptableObject
    {
        [Header("Identity")]
        public string MapId;
        public string DisplayName;
        [TextArea] public string Description;
        public Sprite BackgroundSprite;
        public Color AmbientColor = new(0.1f, 0.09f, 0.07f);

        [Header("Paths")]
        public MapPath[] Paths;

        [Header("Tower Slots")]
        public Vector2[] SlotPositions;
        public int BaseSlotCount = 10;

        [Header("Difficulty")]
        [Range(1, 5)] public int DifficultyRating = 1;
    }

    [Serializable]
    public struct MapPath
    {
        public string PathName;
        public Vector2[] Waypoints;
    }
}
