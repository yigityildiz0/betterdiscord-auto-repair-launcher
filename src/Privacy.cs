using System;

namespace BetterDiscordAutoRepair
{
    public static class Privacy
    {
        public static string Redact(string value, string userProfile, string userName)
        {
            if (string.IsNullOrEmpty(value)) return value;
            string result = value;
            if (!string.IsNullOrWhiteSpace(userProfile)) result = ReplaceInsensitive(result, userProfile, "%USERPROFILE%");
            if (!string.IsNullOrWhiteSpace(userName)) result = ReplaceInsensitive(result, userName, "<USER>");
            return result;
        }

        private static string ReplaceInsensitive(string source, string oldValue, string newValue)
        {
            int index = source.IndexOf(oldValue, StringComparison.OrdinalIgnoreCase);
            while (index >= 0)
            {
                source = source.Substring(0, index) + newValue + source.Substring(index + oldValue.Length);
                index = source.IndexOf(oldValue, index + newValue.Length, StringComparison.OrdinalIgnoreCase);
            }
            return source;
        }
    }
}
