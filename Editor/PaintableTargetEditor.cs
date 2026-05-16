using UnityEditor;
using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    [CustomEditor(typeof(PaintableTarget))]
    public class PaintableTargetEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var t = (PaintableTarget)target;

            if (t.GetComponent<Collider>() == null)
            {
                EditorGUILayout.HelpBox(
                    "No Collider found. Asset Painter uses Physics.Raycast for hit detection — add a collider to this object.",
                    MessageType.Warning);
            }
        }

        [DrawGizmo(GizmoType.Selected)]
        static void DrawGizmoSelected(PaintableTarget target, GizmoType _)
        {
            DrawBounds(target, new Color(0f, 1f, 0.5f, 0.8f));
        }

        [DrawGizmo(GizmoType.NonSelected)]
        static void DrawGizmoNonSelected(PaintableTarget target, GizmoType _)
        {
            if (!target.IsEnabled) return;
            DrawBounds(target, new Color(0f, 1f, 0.5f, 0.25f));
        }

        static void DrawBounds(PaintableTarget target, Color color)
        {
            var r = target.GetComponent<Renderer>();
            if (r == null) return;

            var prev = Gizmos.color;
            Gizmos.color = color;
            Gizmos.DrawWireCube(r.bounds.center, r.bounds.size);
            Gizmos.color = prev;
        }
    }
}
