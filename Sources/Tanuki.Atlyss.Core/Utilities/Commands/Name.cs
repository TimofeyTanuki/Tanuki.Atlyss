using System;
using System.Text;

namespace Tanuki.Atlyss.Core.Utilities.Commands;

public static class Name
{
    public static string? Normalize(string? raw, string prefix)
    {
        if (string.IsNullOrEmpty(raw))
            return null;

        ReadOnlySpan<char> span = raw.AsSpan();

        if (span.StartsWith(prefix.AsSpan(), StringComparison.Ordinal))
            span = span[prefix.Length..];

        int spanLength = span.Length;
        char[] buffer = new char[spanLength];
        int charactersCount = 0;

        for (int index = 0; index < spanLength; index++)
        {
            if (char.IsWhiteSpace(span[index]))
                continue;

            buffer[charactersCount++] = span[index];
        }

        return charactersCount > 0 ? new string(buffer, 0, charactersCount) : null;
    }

    public static string? GetUnique(Type type)
    {
        string fullName = type.FullName;

        if (string.IsNullOrEmpty(fullName))
            return null;

        int namespaceEnd = fullName.LastIndexOf('.');

        StringBuilder uniqueName = new();

        for (int index = 0; index < namespaceEnd; index++)
        {
            char character = fullName[index];

            if (!char.IsUpper(character))
                continue;

            uniqueName.Append(character);

            if (uniqueName.Length == 5)
                break;
        }

        if (uniqueName.Length > 0)
            uniqueName.Append('-');

        uniqueName.Append(type.Name);

        return uniqueName.ToString();
    }
}