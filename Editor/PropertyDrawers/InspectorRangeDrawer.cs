using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    [CustomPropertyDrawer(typeof(RangeAttribute))]
    internal sealed class InspectorRangeDrawer : PropertyDrawer
    {
        private const string STYLED_ROOT_CLASS = "zagora-inspector";
        private const string UNSUPPORTED_TYPE = "Use Range with float or int.";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var host = new VisualElement();
            var target = property.Copy();
            var label = preferredLabel ?? property.displayName;
            host.RegisterCallback<AttachToPanelEvent>(_ => Build(host, target, label));
            return host;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var range = (RangeAttribute)attribute;

            switch (property.propertyType)
            {
                case SerializedPropertyType.Float:
                    EditorGUI.Slider(position, property, range.min, range.max, label);
                    break;
                case SerializedPropertyType.Integer:
                    EditorGUI.IntSlider(position, property, (int)range.min, (int)range.max, label);
                    break;
                default:
                    EditorGUI.LabelField(position, label.text, UNSUPPORTED_TYPE);
                    break;
            }
        }

        private void Build(VisualElement host, SerializedProperty property, string label)
        {
            if (host.childCount > 0)
                return;

            var field = CreateField(property, label, IsStyled(host));
            host.Add(field);
        }

        private VisualElement CreateField(SerializedProperty property, string label, bool styled)
        {
            var range = (RangeAttribute)attribute;

            switch (property.propertyType)
            {
                case SerializedPropertyType.Float:
                {
                    var slider = styled
                        ? InspectorLayout.Range(property, range.min, range.max)
                        : InspectorLayout.AlignField(new Slider(range.min, range.max) { showInputField = true });
                    slider.label = label;
                    slider.BindProperty(property);
                    return slider;
                }
                case SerializedPropertyType.Integer:
                {
                    var slider = styled
                        ? InspectorLayout.RangeInt(property, (int)range.min, (int)range.max)
                        : InspectorLayout.AlignField(new SliderInt((int)range.min, (int)range.max) { showInputField = true });
                    slider.label = label;
                    slider.BindProperty(property);
                    return slider;
                }
                default:
                    return new HelpBox(UNSUPPORTED_TYPE, HelpBoxMessageType.Warning);
            }
        }

        private static bool IsStyled(VisualElement element)
        {
            for (var current = element; current != null; current = current.parent)
            {
                if (current.ClassListContains(STYLED_ROOT_CLASS))
                    return true;
            }

            return false;
        }
    }
}
