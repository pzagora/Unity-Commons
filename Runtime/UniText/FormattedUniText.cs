using LightSide;
using UnityEngine;

namespace Commons
{
    public class FormattedUniText : UniText
    {
        [SerializeField, StatePassive] private TextFormat format;

        private readonly FormattedTextValue _value = new();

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

        protected override void OnEnable()
        {
            base.OnEnable();
            TextCulture.Changed += OnCultureChanged;
            if (_value.HasValue && !Equals(_value.RenderedCulture, TextCulture.Current))
                Render();
        }

        protected override void OnDisable()
        {
            TextCulture.Changed -= OnCultureChanged;
            base.OnDisable();
        }

        private void OnCultureChanged()
        {
            if (_value.HasValue)
                Render();
        }

        private void Render()
            => Text = _value.Render(format);
    }
}
