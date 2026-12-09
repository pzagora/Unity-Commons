using System;
using UnityEngine;

namespace Commons
{
    public abstract class TextFormat : ScriptableObject
    {
        public static string Apply<T>(TextFormat format, T value)
            => Apply(format, value, TextCulture.Current);

        public static string Apply<T>(TextFormat format, T value, IFormatProvider provider)
            => format is ITextFormat<T> typed ? typed.Format(value, provider) : ToText(value, provider);

        public static string ApplyRange<T>(TextFormat format, T value, T maximum)
            => ApplyRange(format, value, maximum, TextCulture.Current);

        public static string ApplyRange<T>(TextFormat format, T value, T maximum, IFormatProvider provider)
            => format is IRangeTextFormat<T> typed ? typed.Format(value, maximum, provider) : ToText(value, provider);

        private static string ToText<T>(T value, IFormatProvider provider)
            => value is IFormattable formattable
                ? formattable.ToString(null, provider)
                : value?.ToString() ?? string.Empty;
    }
}
