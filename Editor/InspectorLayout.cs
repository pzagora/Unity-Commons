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
            var section = new VisualElement();
            section.AddToClassList("zagora-section");
            var content = new VisualElement();
            content.AddToClassList("zagora-section__body");

            var expanded = preferenceKey == null || EditorPrefs.GetBool(preferenceKey, true);
            var rail = preferenceKey == null ? new VisualElement() : new Button();
            rail.AddToClassList("zagora-section__rail");
            rail.tooltip = title;
            var heading = new Label(title);
            heading.AddToClassList("zagora-section__title");
            rail.Add(heading);
            if (rail is Button disclosure)
            {
                disclosure.clicked += () =>
                {
                    expanded = !expanded;
                    EditorPrefs.SetBool(preferenceKey, expanded);
                    ApplyDisclosure();
                };
            }
            rail.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                if (!expanded)
                    return;

                var titleWidth = heading.MeasureTextSize(title, 0, VisualElement.MeasureMode.Undefined,
                    0, VisualElement.MeasureMode.Undefined).x;
                if (!float.IsNaN(titleWidth))
                    rail.style.minHeight = Math.Max(48, titleWidth + 8);
                heading.style.maxWidth = Math.Max(0, evt.newRect.height - 4);
            });
            section.Add(rail);
            section.Add(content);
            ApplyDisclosure();
            root.Add(section);
            return content;

            void ApplyDisclosure()
            {
                section.EnableInClassList("zagora-section--collapsed", !expanded);
                content.style.display = expanded ? DisplayStyle.Flex : DisplayStyle.None;
                rail.style.minHeight = StyleKeyword.Null;
                heading.style.maxWidth = StyleKeyword.Null;
                if (rail is Button button)
                    button.tooltip = expanded ? $"Collapse {title}" : $"Expand {title}";
            }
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
            var toggle = new Toggle
            {
                text = label ?? property.displayName,
                bindingPath = property.propertyPath,
                tooltip = tooltip ?? property.tooltip
            };
            toggle.AddToClassList("zagora-toggle");
            return toggle;
        }
    }
}
