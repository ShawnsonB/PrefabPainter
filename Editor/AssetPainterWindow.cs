using UnityEditor;
using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    public class AssetPainterWindow : EditorWindow
    {
        private BrushSettings _brush;

        [MenuItem("Tools/Asset Painter")]
        public static void Open()
        {
            GetWindow<AssetPainterWindow>("Asset Painter");
        }

        private void OnEnable()
        {
            SceneView.duringSceneGui += OnSceneGUI;

            if (_brush == null)
                _brush = CreateInstance<BrushSettings>();
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Brush Settings", EditorStyles.boldLabel);

            if (_brush != null)
            {
                _brush.Radius    = EditorGUILayout.Slider("Radius",    _brush.Radius,    0.1f, 50f);
                _brush.Density   = EditorGUILayout.IntSlider("Density", _brush.Density,   1,    50);
                _brush.AlignToNormal = EditorGUILayout.Toggle("Align to Normal", _brush.AlignToNormal);
                _brush.RandomizeYaw  = EditorGUILayout.Toggle("Randomize Rotation", _brush.RandomizeYaw);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Drag prefabs into the Scene View to paint.", EditorStyles.helpBox);
        }

        private void OnSceneGUI(SceneView sceneView)
        {
            if (_brush == null) return;

            var ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);

            if (MeshSampler.Raycast(ray, out var hit))
            {
                Handles.color = new Color(0f, 1f, 0.5f, 0.4f);
                Handles.DrawWireDisc(hit.point, hit.normal, _brush.Radius);

                if (Event.current.type == EventType.MouseDown && Event.current.button == 0)
                {
                    AssetPainterBrush.Paint(new PlacementContext(hit, _brush));
                    Event.current.Use();
                }
            }
            else if (MeshSampler.RaycastAny(ray, out var anyHit))
            {
                Handles.color = new Color(1f, 0.3f, 0.3f, 0.35f);
                Handles.DrawWireDisc(anyHit.point, anyHit.normal, _brush.Radius);
                Handles.Label(anyHit.point, " Not paintable — add a Paintable Target component");
            }

            sceneView.Repaint();
        }
    }
}
