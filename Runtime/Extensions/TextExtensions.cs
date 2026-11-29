#if !ZAGORA_UNITEXT
using TMPro;
#endif
using UnityEngine.UI;

namespace Commons
{
    public static class TextExtensions
    {
#if !ZAGORA_UNITEXT
        /// <summary>
        /// Clears TMP_Text.text value of a given input.
        /// </summary>
        /// <param name="input">The input to clear.</param>
        public static void Clear(this TMP_Text input)
        {
            input.text = string.Empty;
        }
#endif
        
        /// <summary>
        /// Clears Text.text value of a given input.
        /// </summary>
        /// <param name="input">The input to clear.</param>
        public static void Clear(this Text input)
        {
            input.text = string.Empty;
        }
    }
}
