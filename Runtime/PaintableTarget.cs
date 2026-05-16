using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    [AddComponentMenu("Asset Painter/Paintable Target")]
    [DisallowMultipleComponent]
    public class PaintableTarget : MonoBehaviour
    {
        [Tooltip("Uncheck to temporarily exclude this surface from the Asset Painter brush without removing the component.")]
        public bool IsEnabled = true;
    }
}
