using LightSide;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    [CustomEditor(typeof(FormattedUniText), true)]
    [CanEditMultipleObjects]
    public class FormattedUniTextEditor : UniTextEditor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = base.CreateInspectorGUI();
            var section = CreateToolkitSection("Formatting");
            var field = new PropertyField(serializedObject.FindProperty("format"));
            field.Bind(serializedObject);
            section.Add(field);
            var hint = new Label("Optional. Applied to every value bound to this text, including localized text. Leave empty to show values unchanged.");
            hint.AddToClassList(InspectorVisuals.MutedTextClass);
            hint.style.whiteSpace = WhiteSpace.Normal;
            section.Add(hint);
            root.Insert(0, section);
            return root;
        }
    }
}
