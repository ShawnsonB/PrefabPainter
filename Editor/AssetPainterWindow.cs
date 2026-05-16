using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace BurntoutStudio.AssetPainter
{
    public class AssetPainterWindow : EditorWindow
    {
        private BrushSettings _brush;
        private ReorderableList _prefabList;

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

            BuildPrefabList();
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
        }

        private void BuildPrefabList()
        {
            _prefabList = new ReorderableList(_brush.Prefabs, typeof(WeightedPrefab),
                draggable: true, displayHeader: true, displayAddButton: true, displayRemoveButton: true);

            _prefabList.drawHeaderCallback = rect =>
            {
                var prefabRect  = new Rect(rect.x, rect.y, rect.width - 62f, rect.height);
                var weightRect  = new Rect(rect.xMax - 60f, rect.y, 60f, rect.height);
                EditorGUI.LabelField(prefabRect, "Prefab");
                EditorGUI.LabelField(weightRect, "Weight");
            };

            _prefabList.drawElementCallback = (rect, index, isActive, isFocused) =>
            {
                rect.y += 2;
                rect.height = EditorGUIUtility.singleLineHeight;

                var item        = _brush.Prefabs[index];
                var prefabRect  = new Rect(rect.x, rect.y, rect.width - 62f, rect.height);
                var weightRect  = new Rect(rect.xMax - 60f, rect.y, 60f, rect.height);

                item.Prefab  = (GameObject)EditorGUI.ObjectField(prefabRect, item.Prefab, typeof(GameObject), allowSceneObjects: false);
                item.Weight  = Mathf.Max(0f, EditorGUI.FloatField(weightRect, item.Weight));
            };

            _prefabList.onAddCallback = _ => _brush.Prefabs.Add(new WeightedPrefab());
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Brush Settings", EditorStyles.boldLabel);

            if (_brush != null)
            {
                _brush.Radius        = EditorGUILayout.Slider("Radius",            _brush.Radius,        0.1f, 50f);
                _brush.Density       = EditorGUILayout.IntSlider("Density",         _brush.Density,       1,    50);
                _brush.AlignToNormal = EditorGUILayout.Toggle("Align to Normal",    _brush.AlignToNormal);
                _brush.RandomizeYaw  = EditorGUILayout.Toggle("Randomize Rotation", _brush.RandomizeYaw);
                _brush.ScaleRange    = EditorGUILayout.Vector2Field("Scale Range",  _brush.ScaleRange);

                EditorGUILayout.Space();
                _prefabList.DoLayoutList();

                DrawDropZone();
            }
        }

        private void DrawDropZone()
        {
            var dropRect = GUILayoutUtility.GetRect(0, 40, GUILayout.ExpandWidth(true));
            var isDraggingPrefab = IsDraggingPrefabs();

            var style = new GUIStyle(EditorStyles.helpBox)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize   = 11,
            };

            GUI.color = isDraggingPrefab ? new Color(0.4f, 1f, 0.6f, 1f) : Color.white;
            GUI.Box(dropRect, "Drop prefabs here to add them", style);
            GUI.color = Color.white;

            HandleDragAndDrop(dropRect);
        }

        private static bool IsDraggingPrefabs()
        {
            if (Event.current.type != EventType.DragUpdated &&
                Event.current.type != EventType.DragPerform) return false;

            foreach (var obj in DragAndDrop.objectReferences)
            {
                if (obj is GameObject go && IsPrefab(go)) return true;
            }
            return false;
        }

        private void HandleDragAndDrop(Rect dropRect)
        {
            var evt = Event.current;
            if (!dropRect.Contains(evt.mousePosition)) return;
            if (evt.type != EventType.DragUpdated && evt.type != EventType.DragPerform) return;

            bool hasPrefab = false;
            foreach (var obj in DragAndDrop.objectReferences)
            {
                if (obj is GameObject go && IsPrefab(go)) { hasPrefab = true; break; }
            }

            if (!hasPrefab) return;

            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

            if (evt.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                foreach (var obj in DragAndDrop.objectReferences)
                {
                    if (obj is GameObject go && IsPrefab(go))
                        _brush.Prefabs.Add(new WeightedPrefab { Prefab = go, Weight = 1f });
                }
                evt.Use();
                Repaint();
            }
        }

        private static bool IsPrefab(GameObject go) =>
            PrefabUtility.GetPrefabAssetType(go) != PrefabAssetType.NotAPrefab;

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
