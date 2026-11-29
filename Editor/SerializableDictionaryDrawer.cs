using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    [CustomPropertyDrawer(typeof(SerializableDictionary), true)]
    internal sealed class SerializableDictionaryDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var root = InspectorLayout.Create();
            root.AddToClassList("zagora-inspector--embedded");
            root.Add(InspectorLayout.ArrayField(property.FindPropertyRelative("data"), property.displayName, CreateEntry));
            return root;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
            => EditorGUI.PropertyField(position, property.FindPropertyRelative("data"), label, true);

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => EditorGUI.GetPropertyHeight(property.FindPropertyRelative("data"), label, true);

        private static VisualElement CreateEntry(SerializedProperty entry, int _)
        {
            var key = entry.FindPropertyRelative("key");
            var foldout = new Foldout { text = DisplayKey(), value = entry.isExpanded };
            foldout.RegisterValueChangedCallback(evt =>
            {
                if (evt.target == foldout)
                    entry.isExpanded = evt.newValue;
            });
            if (key.propertyType is SerializedPropertyType.String or SerializedPropertyType.ObjectReference)
                foldout.TrackPropertyValue(key, _ => foldout.text = DisplayKey());

            var row = new VisualElement();
            row.AddToClassList("zagora-form-rows");
            row.Add(EntryField(key));
            row.Add(EntryField(entry.FindPropertyRelative("value")));
            foldout.Add(row);
            return foldout;

            string DisplayKey()
            {
                var label = key.propertyType switch
                {
                    SerializedPropertyType.String => key.stringValue,
                    SerializedPropertyType.ObjectReference => key.objectReferenceValue?.name,
                    _ => null
                };
                return string.IsNullOrEmpty(label) ? entry.displayName : label;
            }
        }

        private static VisualElement EntryField(SerializedProperty property)
            => property.isArray && property.propertyType != SerializedPropertyType.String
                ? InspectorLayout.ArrayField(property)
                : InspectorLayout.Field(property);
    }
}
