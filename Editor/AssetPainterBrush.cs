using UnityEditor;
using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    public static class AssetPainterBrush
    {
        public static void Paint(PlacementContext ctx)
        {
            var brush   = ctx.Brush;
            var prefabs = brush.Prefabs;

            if (prefabs == null || prefabs.Count == 0) return;

            for (int i = 0; i < brush.Density; i++)
            {
                var prefab = prefabs[Random.Range(0, prefabs.Count)];
                if (prefab == null) continue;

                var position = SamplePointInDisc(ctx.Hit.point, ctx.Hit.normal, brush.Radius);
                var rotation = BuildRotation(ctx.Hit.normal, brush);
                var scale    = Vector3.one * Random.Range(brush.ScaleRange.x, brush.ScaleRange.y);

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.transform.SetPositionAndRotation(position, rotation);
                instance.transform.localScale = scale;

                Undo.RegisterCreatedObjectUndo(instance, "Paint Asset");
            }
        }

        private static Vector3 SamplePointInDisc(Vector3 center, Vector3 normal, float radius)
        {
            var tangent = Vector3.Cross(normal, Vector3.up);
            if (tangent.sqrMagnitude < 0.001f)
                tangent = Vector3.Cross(normal, Vector3.right);
            tangent.Normalize();

            var bitangent = Vector3.Cross(normal, tangent);
            var offset    = Random.insideUnitCircle * radius;

            return center + tangent * offset.x + bitangent * offset.y;
        }

        private static Quaternion BuildRotation(Vector3 normal, BrushSettings brush)
        {
            var up  = brush.AlignToNormal ? normal : Vector3.up;
            var yaw = brush.RandomizeYaw ? Random.Range(0f, 360f) : 0f;
            return Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, yaw, 0f);
        }
    }
}
