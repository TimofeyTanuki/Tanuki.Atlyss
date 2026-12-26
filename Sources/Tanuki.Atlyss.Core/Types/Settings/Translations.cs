using System;
using System.Collections.Generic;
using System.IO;
using Tanuki.Atlyss.Shared.Extensions;

namespace Tanuki.Atlyss.Core.Types.Settings;

public sealed class Translations(Providers.Settings settingsProvider) : Section(settingsProvider)
{
    internal readonly Dictionary<string, byte> preferredLanguageOrder = [with(StringComparer.OrdinalIgnoreCase)];

    public string[] PreferredLanguages { get; internal set; } = null!;
    public IReadOnlyDictionary<string, byte> PreferredLanguageOrder => preferredLanguageOrder;

    protected override void Refresh()
    {
        HashSet<char> invalidCharacters = [.. Path.GetInvalidFileNameChars()];
        List<string> languages = [];

        byte priority = 0;
        foreach (string rawString in Configuration.Translations.PreferredLanguages.Value.Split(',', StringSplitOptions.RemoveEmptyEntries))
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

            string language = span.ToString();

            if (!preferredLanguageOrder.TryAdd(language, priority))
                continue;

            languages.Add(language);

            if (priority == byte.MaxValue)
                break;

            priority++;
        }

        PreferredLanguages = [.. languages];
    }
}
