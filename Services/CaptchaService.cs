namespace SecureAuthApp.Services
{
    /// <summary>
    /// Generates a random alphanumeric CAPTCHA, stores it in Session with a TTL.
    /// </summary>
    public class CaptchaService
    {
        private const string SessionKey = "CaptchaCode";
        private const string SessionExpKey = "CaptchaExpiry";
        private const int ExpirySeconds = 120; // CAPTCHA valid for 2 minutes

        private static readonly char[] Chars =
            "ABCDEFGHJKLMNPQRSTUVWXYZ23456789".ToCharArray(); // no ambiguous chars

        public string GenerateCaptcha(ISession session)
        {
            var random = new Random();
            var code = new string(Enumerable.Range(0, 6)
                .Select(_ => Chars[random.Next(Chars.Length)])
                .ToArray());

            session.SetString(SessionKey, code);
            session.SetString(SessionExpKey,
                DateTime.UtcNow.AddSeconds(ExpirySeconds).ToString("o"));

            return code;
        }

        public bool Validate(ISession session, string userInput)
        {
            var stored = session.GetString(SessionKey);
            var expiryStr = session.GetString(SessionExpKey);

            if (stored == null || expiryStr == null) return false;
            if (DateTime.Parse(expiryStr, null,
                System.Globalization.DateTimeStyles.RoundtripKind) < DateTime.UtcNow)
                return false;

            // Remove after single use
            session.Remove(SessionKey);
            session.Remove(SessionExpKey);

            return string.Equals(stored, userInput.Trim(),
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
