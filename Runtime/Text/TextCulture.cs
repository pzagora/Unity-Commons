using System;
using System.Globalization;
using UnityEngine;

namespace Commons
{
    public static class TextCulture
    {
        public static event Action Changed;

        public static CultureInfo Current { get; private set; } = Device;

        public static void Set(CultureInfo culture)
        {
            culture ??= Device;
            if (Equals(Current, culture))
                return;

            Current = culture;
            Changed?.Invoke();
        }

        public static CultureInfo ForLanguage(string languageCode)
        {
            var device = Device;
            if (string.IsNullOrEmpty(languageCode) || Matches(device, languageCode))
                return device;

            try
            {
                return CultureInfo.GetCultureInfo(languageCode);
            }
            catch (CultureNotFoundException)
            {
                return device;
            }
        }

        private static CultureInfo Device
            => CultureInfo.CurrentCulture;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnLoad()
        {
            Changed = null;
            Current = Device;
        }

        private static bool Matches(CultureInfo culture, string languageCode)
            => string.Equals(culture.Name, languageCode, StringComparison.OrdinalIgnoreCase)
               || string.Equals(culture.TwoLetterISOLanguageName, languageCode, StringComparison.OrdinalIgnoreCase)
               || culture.Name.StartsWith(languageCode + REGION_SEPARATOR, StringComparison.OrdinalIgnoreCase);

        private const string REGION_SEPARATOR = "-";
    }
}
