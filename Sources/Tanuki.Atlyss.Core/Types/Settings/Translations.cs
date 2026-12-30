using System;
using System.Collections.Generic;
using System.IO;
using Tanuki.Atlyss.Shared.Extensions;

namespace Tanuki.Atlyss.Core.Types.Settings;

public sealed class Translations(Providers.Settings settingsProvider) : Section(settingsProvider)
{
    internal readonly Dictionary<string, byte> preferredLocaleOrder = [with(StringComparer.OrdinalIgnoreCase)];

    public string[] PreferredLocales { get; internal set; } = null!;
    public IReadOnlyDictionary<string, byte> PreferredLocaleOrder => preferredLocaleOrder;

    protected override void Refresh()
    {
        HashSet<char> invalidCharacters = [.. Path.GetInvalidFileNameChars()];
        List<string> locales = [];

        byte priority = 0;
        foreach (string rawString in Configuration.Translations.PreferredLocales.Value.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            Span<char> span = rawString
                .ToCharArray()
                .AsSpan();

            for (int position = 0; position < span.Length; position++)
                span[position] = char.ToLower(span[position]);

            span = span.RemoveCharacters(invalidCharacters);

            int start = 0;
            while (start < span.Length && span[start] == ' ')
                start++;

            int end = span.Length;
            while (end > start && (span[end - 1] == ' ' || span[end - 1] == '.'))
                end--;

            span = span[start..end];

            if (span.Length == 0 || (span.Length == 1 && span[0] == '.'))
                continue;

            string locale = span.ToString();

            if (!preferredLocaleOrder.TryAdd(locale, priority))
                continue;

            locales.Add(locale);

            if (priority == byte.MaxValue)
                break;

            priority++;
        }

        PreferredLocales = [.. locales];
    }
}
