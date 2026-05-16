using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    // Uses RaycastAll so a non-paintable mesh in front doesn't block a paintable one behind it.
    public static class MeshSampler
    {
        private const float MaxDistance = 1000f;

        public static bool Raycast(Ray ray, out RaycastHit hit)
        {
            var hits = Physics.RaycastAll(ray, MaxDistance);

            if (hits.Length == 0)
            {
                hit = default;
                return false;
            }

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var h in hits)
            {
                var paintable = h.collider.GetComponent<PaintableTarget>();
                if (paintable != null && paintable.IsEnabled)
                {
                    hit = h;
                    return true;
                }
            }

            hit = default;
            return false;
        }

        // Returns the nearest hit regardless of PaintableTarget, used for UI feedback.
        public static bool RaycastAny(Ray ray, out RaycastHit hit)
        {
            return Physics.Raycast(ray, out hit, MaxDistance);
        }
    }
}
