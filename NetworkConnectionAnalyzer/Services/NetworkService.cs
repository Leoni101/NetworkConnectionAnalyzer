using System.Net.NetworkInformation;
using System.Net;
using NetworkConnectionAnalyzer.Models;

namespace NetworkConnectionAnalyzer.Services;

public static class NetworkService
{
    public static List<NetworkInterfaceModel> GetNetworkInterfaces()
    {
        var result = new List<NetworkInterfaceModel>();

        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            var ipProps = nic.GetIPProperties();
            var ipv4 = ipProps.UnicastAddresses
                .FirstOrDefault(addr => addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);

            if (ipv4 == null) continue;

            var model = new NetworkInterfaceModel
            {
                Name = nic.Name,
                IpAddress = ipv4.Address.ToString(),
                SubnetMask = ipv4.IPv4Mask?.ToString() ?? "N/A",
                MacAddress = nic.GetPhysicalAddress().ToString(),
                Status = nic.OperationalStatus,
                Speed = nic.Speed,
                InterfaceType = nic.NetworkInterfaceType
            };
            result.Add(model);
        }

        return result;
    }
}
