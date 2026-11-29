#if !ZAGORA_UNITEXT
using System;
using TMPro;
using UnityEditor;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    [CustomEditor(typeof(TextMeshProUGUI))]
    internal sealed class TextMeshProUGUIEditor : UnityEditor.Editor
    {
        private UnityEditor.Editor _internalEditor;

        private void OnEnable()
        {
            var type = Type.GetType("TMPro.EditorUtilities.TMP_EditorPanelUI, Unity.TextMeshPro.Editor");
            if (type != null)
                _internalEditor = CreateEditor(target, type);
        }

        public override bool UseDefaultMargins() => false;

        public override VisualElement CreateInspectorGUI()
        {
            var text = (TextMeshProUGUI)target;
            var root = InspectorLayout.Create();
            var tools = InspectorLayout.AddSection(root, "Text Tools");
            tools.Add(InspectorLayout.ActionButton("Convert to StyleLinkedTMP",
                () => TMPConversionUtility.Convert<StyleLinkedTMP>(text, "Convert to StyleLinkedTMP"), primary: true));
            TMPInspectorToolRegistry.AddActions(tools, text);
            if (_internalEditor == null)
                root.Add(new HelpBox("Could not find TMP_EditorPanelUI. Showing the default inspector.", HelpBoxMessageType.Warning));
            root.Add(new IMGUIContainer(() =>
            {
                if (target == null)
                    return;
                if (_internalEditor != null)
                    _internalEditor.OnInspectorGUI();
                else
                    DrawDefaultInspector();
            }));
            return root;
        }

        private void OnDisable()
        {
            if (_internalEditor != null)
                DestroyImmediate(_internalEditor);
        }
    }
}
#endif
