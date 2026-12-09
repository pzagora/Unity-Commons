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
        [SerializeField] private TextFormat format;

        private readonly FormattedTextValue _value = new();

        public FontPreset FontSetting
            => fontSetting;

        public TextFormat Format
            => format;

        public void SetValue<T>(T value)
        {
            _value.Set(value);
            Render();
        }

        public void SetRange<T>(T value, T maximum)
        {
            _value.SetRange(value, maximum);
            Render();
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
            TextCulture.Changed += OnCultureChanged;
            if (_value.HasValue && !Equals(_value.RenderedCulture, TextCulture.Current))
                Render();
        }

        protected override void OnDisable()
        {
            TextCulture.Changed -= OnCultureChanged;
            base.OnDisable();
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

        private void OnCultureChanged()
        {
            if (_value.HasValue)
                Render();
        }

        private void Render()
            => text = _value.Render(format);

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
