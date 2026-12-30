using System.Collections.Generic;
using System.IO;

namespace Tanuki.Atlyss.Core.Utilities.Translations;

public static class LocaleFileSelector
{
    public const string DEFAULT_LOCALE = "neutral";

    public static string? FindPreferredFile(IReadOnlyDictionary<string, byte> preferredLocales, string directory, string? extension, SearchOption searchOption = SearchOption.AllDirectories)
    {
        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException($"Directory not found: {directory}");

        int extensionLength;
        if (string.IsNullOrEmpty(extension))
            extensionLength = 0;
        else
        {
            if (!extension.StartsWith('.'))
                extension = $".{extension}";

            extensionLength = extension.Length;
        }

        string searchPattern = string.IsNullOrEmpty(extension) ? "*" : $"*{extension}";

        string? result = null;
        byte bestPriority = byte.MaxValue;

        foreach (string file in Directory.EnumerateFiles(directory, searchPattern, searchOption))
        {
            string fileName = Path.GetFileName(file);

            if (fileName.Length <= extensionLength)
                continue;

            string fileLocale = extension is null ? fileName : fileName[..^extensionLength];

            if (!preferredLocales.TryGetValue(fileLocale, out byte priority))
                continue;

            if (bestPriority < priority)
                continue;

            bestPriority = priority;
            result = file;

            if (bestPriority == 0)
                break;
        }

        return result;
    }

    public static string GetPreferredFile(IReadOnlyDictionary<string, byte> preferredLocales, string directory, string? extension, SearchOption searchOption = SearchOption.AllDirectories) =>
        FindPreferredFile(preferredLocales, directory, extension, searchOption) ?? Path.Combine(directory, $"{DEFAULT_LOCALE}{extension}");
}
