using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace Identity.Services;

/// <summary>One optional, exact IPv4 binding. Empty means no network restriction.</summary>
public static class UserIpBinding
{
    public const string DenialReason = "IpAddressNotAllowed";
    public const string DenialMessage = "Access is not allowed from this IP address. Contact your administrator.";
    public const string ValidationMessage = "IP Address must be a valid IPv4 address (for example, 192.168.0.10), or blank.";

    private static readonly Regex DottedDecimal = new(
        @"^(0|[1-9][0-9]{0,2})\.(0|[1-9][0-9]{0,2})\.(0|[1-9][0-9]{0,2})\.(0|[1-9][0-9]{0,2})$",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    public static bool TryNormalize(string value, out string normalized)
    {
        normalized = null;
        if (string.IsNullOrWhiteSpace(value)) return true;
        var trimmed = value.Trim();
        if (trimmed.Length > 15 || !DottedDecimal.IsMatch(trimmed)
            || !IPAddress.TryParse(trimmed, out var parsed)
            || parsed.AddressFamily != AddressFamily.InterNetwork)
            return false;
        normalized = parsed.ToString();
        return true;
    }

    public static string GetClientIp(HttpContext context)
    {
        // ForwardedHeadersMiddleware has already validated the forwarding peer.
        return NormalizeClientAddress(context?.Connection.RemoteIpAddress)?.ToString();
    }

    private static IPAddress NormalizeClientAddress(IPAddress address)
    {
        // Both loopback addresses identify this host. Browsers commonly resolve
        // localhost to ::1 even though administrators configure IPv4 bindings.
        if (IPAddress.IPv6Loopback.Equals(address)) return IPAddress.Loopback;
        return address?.IsIPv4MappedToIPv6 == true ? address.MapToIPv4() : address;
    }

    public static bool IsAllowed(string binding, string clientIp)
    {
        if (string.IsNullOrWhiteSpace(binding)) return true;
        if (!TryNormalize(binding, out var expected)
            || !IPAddress.TryParse(clientIp, out var actual))
            return false;
        actual = NormalizeClientAddress(actual);
        return actual.AddressFamily == AddressFamily.InterNetwork
            && IPAddress.Parse(expected).Equals(actual);
    }
}
