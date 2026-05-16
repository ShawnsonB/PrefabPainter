using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    public static class AssetPainterBrush
    {
        // Raised above the sample point before projecting down, to clear the surface.
        private const float ProjectionLift = 2f;

        public static void Paint(PlacementContext ctx)
        {
            var brush   = ctx.Brush;
            var prefabs = brush.Prefabs;

            if (prefabs == null || prefabs.Count == 0) return;

            for (int i = 0; i < brush.Density; i++)
            {
                var prefab = PickWeightedRandom(prefabs);
                if (prefab == null) continue;

                var candidate = SamplePointInDisc(ctx.Hit.point, ctx.Hit.normal, brush.Radius);

                // Validate the candidate lands on a paintable surface.
                if (!ProjectOntoPaintable(candidate, ctx.Hit.normal, out var surfaceHit))
                    continue;

                var rotation = BuildRotation(surfaceHit.normal, brush);
                var scale    = Vector3.one * Random.Range(brush.ScaleRange.x, brush.ScaleRange.y);

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.transform.SetPositionAndRotation(surfaceHit.point, rotation);
                instance.transform.localScale = scale;
                instance.transform.SetParent(surfaceHit.collider.transform, worldPositionStays: true);

                Undo.RegisterCreatedObjectUndo(instance, "Paint Asset");
            }
        }

        private static GameObject PickWeightedRandom(List<WeightedPrefab> prefabs)
        {
            float total = 0f;
            foreach (var wp in prefabs)
                if (wp.Prefab != null) total += wp.Weight;

            if (total <= 0f) return null;

            float roll       = Random.Range(0f, total);
            float cumulative = 0f;
            foreach (var wp in prefabs)
            {
                if (wp.Prefab == null) continue;
                cumulative += wp.Weight;
                if (roll < cumulative) return wp.Prefab;
            }

            return null;
        }

        // Lifts the candidate point along the original normal and raycasts back down,
        // returning the actual surface hit on a PaintableTarget (if any).
        private static bool ProjectOntoPaintable(Vector3 point, Vector3 normal, out RaycastHit hit)
        {
            var origin = point + normal * ProjectionLift;
            var ray    = new Ray(origin, -normal);
            return MeshSampler.Raycast(ray, out hit);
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
