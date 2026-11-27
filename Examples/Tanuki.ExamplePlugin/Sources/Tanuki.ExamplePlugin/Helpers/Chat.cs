using Tanuki.ExamplePlugin.Extensions;

namespace Tanuki.ExamplePlugin.Helpers;

internal sealed class Chat
{
    public static void AddTranslatedMessage(string translationKey, params object[] placeholder) =>
        Atlyss.Core.Tanuki.Instance.Managers.Chat.AddMessage(Main.Translate(translationKey, placeholder));

    public static void AddMessage(string message) =>
        Atlyss.Core.Tanuki.Instance.Managers.Chat.AddMessage(message);
}
