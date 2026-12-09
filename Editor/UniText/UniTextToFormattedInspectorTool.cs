using LightSide;
using UnityEditor;
using UnityEngine;

namespace Commons.Editor
{
    [InitializeOnLoad]
    internal static class UniTextToFormattedInspectorTool
    {
        static UniTextToFormattedInspectorTool()
            => UniTextInspectorToolRegistry.Register(Draw);

        private static bool Draw(UniText text)
        {
            if (!GUILayout.Button("Convert to FormattedUniText"))
                return false;

            var converted = UniTextConversionUtility.Convert<FormattedUniText>(text, "Convert to FormattedUniText");
            Debug.Log($"Converted {converted.gameObject.name} to FormattedUniText.", converted);
            return true;
        }
    }
}
