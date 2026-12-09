using UnityEditor;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    [CustomEditor(typeof(NumericTextFormat))]
    [CanEditMultipleObjects]
    internal sealed class NumericTextFormatEditor : UnityEditor.Editor
    {
        public override bool UseDefaultMargins() => false;

        public override VisualElement CreateInspectorGUI()
        {
            var root = InspectorLayout.Create();
            var section = InspectorLayout.AddSection(root, "Formatting");
            section.Add(InspectorLayout.EnumDropdown(serializedObject.FindProperty("mode")));
            section.Add(InspectorLayout.EnumDropdown(serializedObject.FindProperty("precision")));
            section.Add(InspectorLayout.Field(serializedObject.FindProperty("prefix")));
            section.Add(InspectorLayout.Field(serializedObject.FindProperty("suffix")));
            return root;
        }
    }

#if !ZAGORA_UNITEXT
    [CustomEditor(typeof(FontPreset))]
    [CanEditMultipleObjects]
    internal sealed class FontPresetEditor : UnityEditor.Editor
    {
        public override bool UseDefaultMargins() => false;

        public override VisualElement CreateInspectorGUI()
        {
            var root = InspectorLayout.Create();
            InspectorLayout.AddSection(root, "Font")
                .Add(InspectorLayout.Field(serializedObject.FindProperty("fontAsset")));
            return root;
        }
    }
#endif
}
