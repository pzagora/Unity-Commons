using System;
using System.Collections.Generic;
using LightSide;
using UnityEditor;
using UnityEngine;

namespace Commons.Editor
{
    [InitializeOnLoad]
    public static class UniTextInspectorToolRegistry
    {
        private static readonly List<Func<UniText, bool>> Drawers = new();

        static UniTextInspectorToolRegistry()
            => UnityEditor.Editor.finishedDefaultHeaderGUI += DrawHeader;

        public static void Register(Func<UniText, bool> drawer)
        {
            if (drawer == null)
                throw new ArgumentNullException(nameof(drawer));
            Drawers.Remove(drawer);
            Drawers.Add(drawer);
        }

        public static void Unregister(Func<UniText, bool> drawer)
            => Drawers.Remove(drawer);

        private static void DrawHeader(UnityEditor.Editor editor)
        {
            if (editor.target is not UniText text || text.GetType() != typeof(UniText))
                return;

            foreach (var drawer in Drawers)
            {
                try
                {
                    if (drawer(text))
                    {
                        GUIUtility.ExitGUI();
                        return;
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
