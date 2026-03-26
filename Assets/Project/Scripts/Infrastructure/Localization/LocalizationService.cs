using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace NotionTestwork.Infrastructure.Localization
{
    public sealed class LocalizationService : MonoBehaviour
    {
        private const string DefaultLocale = "en";
        private const string ResourceBasePath = "Project/Localization";

        private readonly Dictionary<string, string> values = new(StringComparer.Ordinal);

        public string LocaleCode { get; private set; } = DefaultLocale;

        public void Initialize()
        {
            values.Clear();

            var defaultLoaded = MergeLocale(DefaultLocale);
            LocaleCode = defaultLoaded ? DefaultLocale : string.Empty;
        }

        public string Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }

            if (values.TryGetValue(key, out var value))
            {
                return value;
            }

            return $"[{key}]";
        }

        public string Format(string key, params object[] args)
        {
            var format = Get(key);
            if (args == null || args.Length == 0)
            {
                return format;
            }

            try
            {
                return string.Format(CultureInfo.CurrentCulture, format, args);
            }
            catch (FormatException)
            {
                return format;
            }
        }

        private bool MergeLocale(string localeCode)
        {
            if (string.IsNullOrWhiteSpace(localeCode))
            {
                return false;
            }

            var textAsset = Resources.Load<TextAsset>($"{ResourceBasePath}/{localeCode.ToLowerInvariant()}");
            if (textAsset == null)
            {
                return false;
            }

            var table = JsonUtility.FromJson<LocalizationTable>(textAsset.text);
            if (table == null || table.entries == null)
            {
                return false;
            }

            for (var i = 0; i < table.entries.Length; i++)
            {
                var entry = table.entries[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.key))
                {
                    continue;
                }

                values[entry.key] = entry.value ?? string.Empty;
            }

            return true;
        }

        [Serializable]
        private sealed class LocalizationTable
        {
            public string locale;
            public LocalizationEntry[] entries;
        }

        [Serializable]
        private sealed class LocalizationEntry
        {
            public string key;
            public string value;
        }
    }
}
