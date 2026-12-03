#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Screen = UnityEngine.Device.Screen;

namespace Commons.Editor
{
    [CustomEditor(typeof(SafeArea))]
    [CanEditMultipleObjects]
    public class SafeAreaEditor : UnityEditor.Editor
    {
        public override bool UseDefaultMargins() => false;

        public override VisualElement CreateInspectorGUI()
        {
            var root = InspectorLayout.Create();
            var section = InspectorLayout.AddSection(root, "Safe Area");
            var followRotation = serializedObject.FindProperty(SafeArea.NameOfFollowDeviceRotation());
            section.Add(InspectorLayout.Field(followRotation, "Follow Device Rotation"));
            var conform = serializedObject.FindProperty(SafeArea.NameOfConform());
            var toggles = new Dictionary<RectEdge, Toggle>();
            var selector = new VisualElement { style = { alignSelf = Align.Center, width = Length.Percent(100), maxWidth = 240 } };
            var edgeHint = InspectorLayout.Hint("");
            section.Add(edgeHint);
            section.Add(selector);
            AddRow(RectEdge.None, RectEdge.Top, RectEdge.None);
            AddRow(RectEdge.Left, RectEdge.None, RectEdge.Right);
            AddRow(RectEdge.None, RectEdge.Bottom, RectEdge.None);
            var description = InspectorLayout.Hint("");
            section.Add(description);
            section.TrackPropertyValue(followRotation, _ => RefreshEdges());
            section.TrackPropertyValue(conform, _ => RefreshEdges());
            section.schedule.Execute(RefreshScreen).Every(250);
            RefreshEdges();
            RefreshScreen();
            return root;

            void AddRow(params RectEdge[] edges)
            {
                var row = new VisualElement { style = { flexDirection = FlexDirection.Row } };
                selector.Add(row);
                foreach (var edge in edges)
                {
                    VisualElement cell;
                    if (edge == RectEdge.None)
                    {
                        cell = new VisualElement();
                    }
                    else
                    {
                        var toggle = new Toggle { text = edge.ToString() };
                        toggle.AddToClassList("zagora-toggle");
                        toggle.RegisterValueChangedCallback(evt =>
                        {
                            serializedObject.UpdateIfRequiredOrScript();
                            var current = (RectEdge)conform.intValue;
                            conform.intValue = (int)(evt.newValue ? current | edge : current & ~edge);
                            serializedObject.ApplyModifiedProperties();
                        });
                        toggles.Add(edge, toggle);
                        cell = toggle;
                    }
                    cell.style.flexGrow = 1;
                    cell.style.flexBasis = 0;
                    cell.style.minWidth = 0;
                    row.Add(cell);
                }
            }

            void RefreshEdges()
            {
                edgeHint.text = followRotation.hasMultipleDifferentValues
                    ? "The selection uses different edge reference frames."
                    : followRotation.boolValue
                        ? "Select device edges as seen in upright portrait. They follow the device when the screen rotates."
                        : "Select edges of the screen in its current orientation.";

                foreach (var (edge, toggle) in toggles)
                {
                    toggle.SetValueWithoutNotify(((RectEdge)conform.intValue & edge) != 0);
                    toggle.showMixedValue = conform.hasMultipleDifferentValues;
                }
            }

            void RefreshScreen()
                => description.text = DescribeSafeArea(Screen.safeArea, Screen.width, Screen.height);
        }

        private static string DescribeSafeArea(Rect area, int width, int height)
        {
            var full = area.x == 0f && area.y == 0f &&
                Mathf.Approximately(area.width, width) && Mathf.Approximately(area.height, height);
            return full
                ? "No safe-area inset in the current view. Open Window > General > Device Simulator to preview an inset."
                : $"Current safe area: ({area.x:0}, {area.y:0}) {area.width:0} \u00D7 {area.height:0} of {width} \u00D7 {height}.";
        }
    }
}
#endif
