#if !ZAGORA_UNITEXT
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    public static class TMPInspectorToolRegistry
    {
        private static readonly List<Func<TextMeshProUGUI, bool>> Drawers = new();
        private static readonly Dictionary<string, Action<TextMeshProUGUI>> Actions = new();

        public static void RegisterAction(string label, Action<TextMeshProUGUI> action)
            => Actions[label] = action ?? throw new ArgumentNullException(nameof(action));

        internal static void AddActions(VisualElement section, TextMeshProUGUI target)
        {
            foreach (var (label, action) in Actions)
                section.Add(InspectorLayout.ActionButton(label, () => action(target)));
            if (Drawers.Count > 0)
                section.Add(new IMGUIContainer(() =>
                {
                    if (target != null && Draw(target))
                        GUIUtility.ExitGUI();
                }));
        }

        public static void Register(Func<TextMeshProUGUI, bool> drawer)
        {
            if (drawer == null)
                throw new ArgumentNullException(nameof(drawer));

            Drawers.Remove(drawer);
            Drawers.Add(drawer);
        }

        public static void Unregister(Func<TextMeshProUGUI, bool> drawer)
            => Drawers.Remove(drawer);

        internal static bool Draw(TextMeshProUGUI target)
        {
            foreach (var drawer in Drawers)
            {
                try
                {
                    if (drawer(target))
                        return true;
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }

            return false;
        }
    }
}
#endif
