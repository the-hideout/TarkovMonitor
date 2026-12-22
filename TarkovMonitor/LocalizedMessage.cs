using System.Globalization;

namespace TarkovMonitor
{
    // Keep report text independent of the UI language, including formatted arguments.
    internal sealed class LocalizedMessage(string key, params object?[] args)
    {
        public string English => LocalizationService.FormatResource(key, CultureInfo.InvariantCulture, args);
        public string Display => LocalizationService.T(key, args);

        public static Exception Error(Func<string, Exception> create, string key, params object?[] args)
        {
            var message = new LocalizedMessage(key, args);
            var exception = create(message.English);
            exception.Data[typeof(LocalizedMessage)] = message;
            return exception;
        }

        public static string ForDisplay(Exception exception)
        {
            return exception.Data[typeof(LocalizedMessage)] is LocalizedMessage message
                ? message.Display
                : exception.Message;
        }
    }
}
