using System;
using LightSide;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Commons.Editor
{
    public static class UniTextConversionUtility
    {
        public static T Convert<T>(UniText source, string undoName) where T : UniText
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            var gameObject = source.gameObject;
            var sourceIndex = Array.IndexOf(gameObject.GetComponents<Component>(), source);
            var serializedState = EditorJsonUtility.ToJson(source);
            var undoGroup = Undo.GetCurrentGroup();

            Undo.SetCurrentGroupName(undoName);
            Undo.DestroyObjectImmediate(source);
            var converted = Undo.AddComponent<T>(gameObject);
            EditorJsonUtility.FromJsonOverwrite(serializedState, converted);
            MoveToComponentIndex(converted, sourceIndex);
            Undo.CollapseUndoOperations(undoGroup);

            EditorUtility.SetDirty(gameObject);
            Selection.activeGameObject = gameObject;
            return converted;
        }

        private static void MoveToComponentIndex(Component component, int targetIndex)
        {
            var components = component.gameObject.GetComponents<Component>();
            var currentIndex = Array.IndexOf(components, component);
            while (currentIndex > targetIndex && ComponentUtility.MoveComponentUp(component))
                currentIndex--;
        }
    }
}
