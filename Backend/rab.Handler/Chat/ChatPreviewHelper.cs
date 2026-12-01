using System;
using System.Text.Json;

namespace Handler.Chat
{
    /// <summary>
    /// Composes the conversation-list "last message" preview shown in the chat sidebar.
    /// Falls back to attachment filenames when a message has no text content (e.g. someone sent a file only),
    /// otherwise the UI would render the empty string and a misleading "No messages yet" placeholder.
    /// </summary>
    internal static class ChatPreviewHelper
    {
        private const int MaxLength = 50;

        public static string Compose(string messageContent, string attachmentsJson)
        {
            var content = (messageContent ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(content))
                return Truncate(content);

            var attachmentPreview = FormatAttachments(attachmentsJson);
            return attachmentPreview ?? string.Empty;
        }

        private static string FormatAttachments(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Array) return "📎 Attachment";
                var count = doc.RootElement.GetArrayLength();
                if (count == 0) return null;

                var first = doc.RootElement[0];
                var name = TryGetString(first, "FileName") ?? TryGetString(first, "fileName") ?? string.Empty;

                if (count == 1)
                    return string.IsNullOrEmpty(name) ? "📎 Attachment" : Truncate("📎 " + name);
                return string.IsNullOrEmpty(name)
                    ? $"📎 {count} attachments"
                    : Truncate($"📎 {name} +{count - 1} more");
            }
            catch
            {
                return "📎 Attachment";
            }
        }

        private static string TryGetString(JsonElement el, string propertyName)
        {
            if (el.ValueKind != JsonValueKind.Object) return null;
            if (!el.TryGetProperty(propertyName, out var prop)) return null;
            return prop.ValueKind == JsonValueKind.String ? prop.GetString() : null;
        }

        private static string Truncate(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length <= MaxLength) return s;
            return s.Substring(0, MaxLength) + "...";
        }
    }
}
