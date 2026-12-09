using LightSide;

namespace Commons
{
    public static class UniTextExtensions
    {
        public static void Clear(this UniTextBase text)
            => text.SetFormatted(string.Empty);

        public static void Clear(this UniTextEditable input)
            => input.SetTextProgrammatic(string.Empty);

        public static void SetFormatted<T>(this UniTextBase text, T value)
        {
            if (text is FormattedUniText formatted)
                formatted.SetValue(value);
            else
                text.Text = TextFormat.Apply(null, value);
        }

        public static void SetFormattedRange<T>(this UniTextBase text, T value, T maximum)
        {
            if (text is FormattedUniText formatted)
                formatted.SetRange(value, maximum);
            else
                text.Text = TextFormat.ApplyRange(null, value, maximum);
        }
    }
}
