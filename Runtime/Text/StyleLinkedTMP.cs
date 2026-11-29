#if !ZAGORA_UNITEXT
using TMPro;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Commons
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class StyleLinkedTMP : TextMeshProUGUI
    {
        [SerializeField] private FontPreset fontSetting;
        [SerializeField] private NumericTextPreset numericTextPreset;

        public FontPreset FontSetting
            => fontSetting;

        public NumericTextPreset NumericTextPreset
            => numericTextPreset;

        public void SetNumericValue(float value)
        {
            text = numericTextPreset != null
                ? numericTextPreset.Format(value)
                : value.ToString();
        }

        public void SetNumericRange(float value, float maximum)
        {
            text = numericTextPreset != null
                ? numericTextPreset.Format(value, maximum)
                : value.ToString();
        }

        protected override void Awake()
        {
            base.Awake();

            ApplyPreset();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            ApplyPreset();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            ApplyPreset();
        }
#endif

        public void ApplyFont()
        {
            if (fontSetting == null || fontSetting.fontAsset == null)
                return;

            if (font == fontSetting.fontAsset)
                return;
           
            font = fontSetting.fontAsset;
            SetAllDirty();
        }

        private void ApplyPreset()
        {
            if (fontSetting == null || fontSetting.fontAsset == null)
                return;

#if UNITY_EDITOR
            if (!EditorApplication.isPlaying)
            {
                ApplyFont();
                return;
            }
#endif

            ApplyFont();
        }
    }
}
#endif
