using System.Collections.Generic;
using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    public class BrushSettings : ScriptableObject
    {
        public float Radius       = 5f;
        public int   Density      = 5;
        public bool  AlignToNormal = true;
        public bool  RandomizeYaw  = true;
        public Vector2 ScaleRange  = new Vector2(0.8f, 1.2f);

        public List<WeightedPrefab> Prefabs = new();
    }
}
