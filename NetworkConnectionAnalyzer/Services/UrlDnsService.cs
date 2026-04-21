using System.Net;

namespace NetworkConnectionAnalyzer.Services;

public static class UrlDnsService
{
    public static string ParseUrl(string url, out string scheme, out string host, out int port, out string path, out string query, out string fragment)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            scheme = host = path = query = fragment = "";
            port = 0;
            return "Некорректный URL";
        }

        scheme = uri.Scheme;
        host = uri.Host;
        port = uri.Port;
        path = uri.AbsolutePath;
        query = uri.Query;
        fragment = uri.Fragment;

        return "OK";
    }

    public static async Task<string> PingHostAsync(string host)
    {
        try
        {
            using var ping = new System.Net.NetworkInformation.Ping();
            var reply = await ping.SendPingAsync(host, 3000);
            return reply.Status == System.Net.NetworkInformation.IPStatus.Success
                ? $"Доступен ({reply.RoundtripTime} мс)"
                : "Недоступен";
        }
        catch
        {
            return "Ошибка Ping";
        }
    }

    public static string GetDnsInfo(string host)
    {
        try
        {
            var entries = Dns.GetHostEntry(host);
            return $"IP: {string.Join(", ", entries.AddressList.Select(x => x.ToString()))}";
        }
        catch
        {
            return "DNS не найден";
        }
    }

    public static string GetAddressType(string ip)
    {
        if (IPAddress.TryParse(ip, out var addr))
        {
            if (IPAddress.IsLoopback(addr)) return "Loopback";
            var bytes = addr.GetAddressBytes();
            if (bytes[0] == 10 || (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) || (bytes[0] == 192 && bytes[1] == 168))
                return "Локальный (private)";
            return "Публичный (public)";
        }
        return "Неизвестно";
    }
}
