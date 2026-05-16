using System;
using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    [Serializable]
    public class WeightedPrefab
    {
        public GameObject Prefab;
        [Min(0f)] public float Weight = 1f;
    }
}
