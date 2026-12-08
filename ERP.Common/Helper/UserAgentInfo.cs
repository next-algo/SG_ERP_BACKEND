using System.Text.RegularExpressions;

namespace ERP.Common.Helper
{
    /// <summary>
    /// Browser, OS and device kind read from a User-Agent string — enough to name a device
    /// ("Chrome · Windows", "Chrome · Android (SM-A515F)") and to tell a phone from a computer.
    /// A browser cannot tell a laptop from a desktop PC, so computers get no type until someone picks one.
    /// </summary>
    public class UserAgentInfo
    {
        /// <summary>
        /// The caller's IP as people read it: IPv4 stays IPv4 (also when it arrives IPv6-mapped),
        /// a real IPv6 address stays IPv6 — MapToIPv4() on those gives nonsense like 0.0.0.1.
        /// </summary>
        public static string? ClientIp(System.Net.IPAddress? address)
        {
            if (address == null) return null;
            if (address.IsIPv4MappedToIPv6) return address.MapToIPv4().ToString();
            return address.ToString();
        }

        public string Browser { get; private set; } = "Browser";
        public string OS { get; private set; } = "Unknown OS";
        public string? Model { get; private set; }
        public bool IsMobile { get; private set; }
        public bool IsTablet { get; private set; }

        /// <summary>UserSecurity.TYPE_MOBILE / TYPE_TABLET, or null for a computer.</summary>
        public string? SuggestedType => IsTablet ? UserSecurity.TYPE_TABLET : IsMobile ? UserSecurity.TYPE_MOBILE : null;

        public string SuggestedName => Model != null ? $"{Browser} · {OS} ({Model})" : $"{Browser} · {OS}";

        public static UserAgentInfo Parse(string? userAgent)
        {
            var ua = userAgent ?? string.Empty;
            var info = new UserAgentInfo();

            // Order matters: Edge and Opera also say "Chrome", Chrome also says "Safari".
            if (ua.Contains("Edg/")) info.Browser = "Edge";
            else if (ua.Contains("OPR/") || ua.Contains("Opera")) info.Browser = "Opera";
            else if (ua.Contains("SamsungBrowser/")) info.Browser = "Samsung Internet";
            else if (ua.Contains("Firefox/") || ua.Contains("FxiOS/")) info.Browser = "Firefox";
            else if (ua.Contains("Chrome/") || ua.Contains("CriOS/")) info.Browser = "Chrome";
            else if (ua.Contains("Safari/")) info.Browser = "Safari";

            if (ua.Contains("Android"))
            {
                info.OS = "Android";
                info.IsTablet = !ua.Contains("Mobile");
                info.IsMobile = !info.IsTablet;
                // "Android 13; SM-A515F Build/..." or "Android 13; SM-A515F)"
                var m = Regex.Match(ua, @"Android [\d.]+;\s*([^;)]+?)(?:\s+Build/|\))");
                if (m.Success && m.Groups[1].Value.Trim().Length is > 1 and < 40 && m.Groups[1].Value.Trim() != "K")
                    info.Model = m.Groups[1].Value.Trim();
            }
            else if (ua.Contains("iPhone")) { info.OS = "iPhone"; info.IsMobile = true; }
            else if (ua.Contains("iPad")) { info.OS = "iPad"; info.IsTablet = true; }
            else if (ua.Contains("Windows NT")) info.OS = "Windows";
            else if (ua.Contains("Mac OS X")) info.OS = "Mac";
            else if (ua.Contains("CrOS")) info.OS = "ChromeOS";
            else if (ua.Contains("Linux")) info.OS = "Linux";

            return info;
        }
    }
}
