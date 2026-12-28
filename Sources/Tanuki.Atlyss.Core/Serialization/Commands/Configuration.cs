using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Tanuki.Atlyss.Core.Serialization.Commands;

[Serializable]
public sealed class Configuration
{
    [JsonProperty("Names")]
    public List<string> names = null!;

    [JsonProperty("Help")]
    public string? help;

    [JsonProperty("Syntax")]
    public string? syntax;

    public static Configuration CreateFromType(Type type, string restrictedPrefix)
    {
        Configuration configuration = new();
        string? commandName = Utilities.Commands.Name.Normalize(Utilities.Commands.Name.GetUnique(type), restrictedPrefix);

        configuration.names = commandName is null ? [] : [commandName];

        return configuration;
    }

    public static Configuration CreateFromType<T>(string restrictedPrefix) => CreateFromType(typeof(T), restrictedPrefix);
}
