using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    public readonly struct PlacementContext
    {
        public readonly RaycastHit Hit;
        public readonly BrushSettings Brush;

        public PlacementContext(RaycastHit hit, BrushSettings brush)
        {
            Hit   = hit;
            Brush = brush;
        }
    }
}
