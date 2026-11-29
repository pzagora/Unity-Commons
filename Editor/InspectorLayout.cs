using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    /// <summary>Shared UI Toolkit layout for Zagora project settings and inspectors.</summary>
    public static class InspectorLayout
    {
        private const string StylePath = "Packages/com.zagoradev.unity.commons/Editor/InspectorLayout.uss";

        public static VisualElement Create()
        {
            var root = new VisualElement();
            root.AddToClassList("zagora-inspector");
            if (EditorGUIUtility.isProSkin)
                root.AddToClassList("zagora-inspector--dark");

            var stylesheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath);
            if (stylesheet != null)
                root.styleSheets.Add(stylesheet);

            return root;
        }

        public static VisualElement AddSection(VisualElement root, string title, string preferenceKey = null)
        {
            if (preferenceKey != null)
            {
                var foldout = new Foldout { text = title, value = EditorPrefs.GetBool(preferenceKey, true) };
                foldout.AddToClassList("zagora-section");
                foldout.RegisterValueChangedCallback(evt =>
                {
                    if (evt.target == foldout)
                        EditorPrefs.SetBool(preferenceKey, evt.newValue);
                });
                var body = new VisualElement();
                body.AddToClassList("zagora-section__body");
                foldout.Add(body);
                root.Add(foldout);
                return body;
            }

            var section = new VisualElement();
            section.AddToClassList("zagora-section");
            var heading = new Label(title);
            heading.AddToClassList("zagora-section__title");
            section.Add(heading);
            var content = new VisualElement();
            content.AddToClassList("zagora-section__body");
            section.Add(content);
            root.Add(section);
            return content;
        }

        public static void AddIMGUISection(
            VisualElement root, SerializedObject serializedObject, string title,
            Action draw, string preferenceKey = null)
        {
            var container = new IMGUIContainer(() =>
            {
                serializedObject.UpdateIfRequiredOrScript();
                draw();
                serializedObject.ApplyModifiedProperties();
            });
            AddSection(root, title, preferenceKey).Add(container);
        }

        public static Button ActionButton(string text, Action clicked, bool primary = false)
        {
            var button = new Button(clicked) { text = text };
            button.AddToClassList("zagora-action");
            if (primary)
                button.AddToClassList("zagora-action--primary");
            return button;
        }

        public static PropertyField Field(SerializedProperty property, string label = null, string tooltip = null)
        {
            var field = label == null ? new PropertyField(property) : new PropertyField(property, label);
            if (tooltip != null)
                field.tooltip = tooltip;
            return field;
        }

        public static Label Hint(string text)
        {
            var label = new Label(text);
            label.AddToClassList("zagora-hint");
            return label;
        }

        public static Toggle Toggle(SerializedProperty property, string label = null, string tooltip = null)
        {
            var toggle = new Toggle(label ?? property.displayName)
            {
                bindingPath = property.propertyPath,
                tooltip = tooltip ?? property.tooltip
            };
            toggle.AddToClassList("zagora-toggle");
            return toggle;
        }
    }
}
