#if UNITY_EDITOR && !ZAGORA_UNITEXT
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    [CustomEditor(typeof(StyleLinkedTMP))]
    [CanEditMultipleObjects]
    public class StyleLinkedTMPEditor : UnityEditor.Editor
    {
        private UnityEditor.Editor _internalTMPInspector;

        private void OnEnable()
        {
            var type = Type.GetType("TMPro.EditorUtilities.TMP_EditorPanelUI, Unity.TextMeshPro.Editor");
            if (type != null)
                _internalTMPInspector = CreateEditor(targets, type);
        }

        public override bool UseDefaultMargins() => false;

        public override VisualElement CreateInspectorGUI()
        {
            var root = InspectorLayout.Create();
            var font = InspectorLayout.AddSection(root, "Font Setting");
            var fontPreset = serializedObject.FindProperty("fontSetting");
            var fontField = InspectorLayout.Field(fontPreset);
            font.Add(fontField);
            var apply = InspectorLayout.ActionButton("Apply", null);
            apply.clicked += ApplyFonts;
            font.Add(apply);
            fontField.RegisterValueChangeCallback(_ => ApplyFonts());
            font.schedule.Execute(RefreshFont).Every(250);
            RefreshFont();

            var formatting = InspectorLayout.AddSection(root, "Formatting");
            formatting.Add(InspectorLayout.Field(serializedObject.FindProperty("format")));
            formatting.Add(InspectorLayout.Hint("Optional. Applied to every value bound to this text, including localized text. Leave empty to show values unchanged."));

            if (_internalTMPInspector == null)
                root.Add(new HelpBox("TMP Editor not found. Falling back to default inspector.", HelpBoxMessageType.Warning));
            root.Add(new IMGUIContainer(() =>
            {
                if (_internalTMPInspector != null)
                    _internalTMPInspector.OnInspectorGUI();
                else
                    DrawDefaultInspector();
            }));
            return root;

            void ApplyFonts()
            {
                foreach (var item in targets)
                {
                    if (item is not StyleLinkedTMP text)
                        continue;
                    text.ApplyFont();
                    EditorUtility.SetDirty(text);
                }
                RefreshFont();
            }

            void RefreshFont()
            {
                var showApply = false;
                foreach (var item in targets)
                    if (item is StyleLinkedTMP text && text.FontSetting != null && text.font != text.FontSetting.fontAsset)
                        showApply = true;
                apply.style.display = showApply ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        private void OnDisable()
        {
            if (_internalTMPInspector != null)
                DestroyImmediate(_internalTMPInspector);
        }
    }
}
#endif
