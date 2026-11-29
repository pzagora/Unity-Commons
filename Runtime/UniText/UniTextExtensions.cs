using LightSide;

namespace Commons
{
    public static class UniTextExtensions
    {
        public static void Clear(this UniTextBase text)
            => text.Text = string.Empty;

        public static void Clear(this UniTextEditable input)
            => input.SetTextProgrammatic(string.Empty);
    }
}
