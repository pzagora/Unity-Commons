using System;
using System.Globalization;

namespace Commons
{
    public sealed class FormattedTextValue
    {
        private ValueSlot _slot;

        public bool HasValue
            => _slot != null;

        public CultureInfo RenderedCulture { get; private set; }

        public void Set<T>(T value)
            => GetSlot<T>().Set(value);

        public void SetRange<T>(T value, T maximum)
            => GetSlot<T>().SetRange(value, maximum);

        public string Render(TextFormat format)
        {
            RenderedCulture = TextCulture.Current;
            return _slot?.Render(format, RenderedCulture) ?? string.Empty;
        }

        private Slot<T> GetSlot<T>()
        {
            if (_slot is Slot<T> slot)
                return slot;

            slot = new Slot<T>();
            _slot = slot;
            return slot;
        }

        private abstract class ValueSlot
        {
            public abstract string Render(TextFormat format, IFormatProvider provider);
        }

        private sealed class Slot<T> : ValueSlot
        {
            private T _value;
            private T _maximum;
            private bool _isRange;

            public void Set(T value)
            {
                _value = value;
                _isRange = false;
            }

            public void SetRange(T value, T maximum)
            {
                _value = value;
                _maximum = maximum;
                _isRange = true;
            }

            public override string Render(TextFormat format, IFormatProvider provider)
                => _isRange
                    ? TextFormat.ApplyRange(format, _value, _maximum, provider)
                    : TextFormat.Apply(format, _value, provider);
        }
    }
}
