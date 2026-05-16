using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    // Wraps Physics.Raycast; future versions can add manual mesh triangle intersection
    // for meshes without colliders.
    public static class MeshSampler
    {
        private const float MaxDistance = 1000f;

        public static bool Raycast(Ray ray, out RaycastHit hit)
        {
            return Physics.Raycast(ray, out hit, MaxDistance);
        }
    }
}
