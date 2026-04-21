using System.Net.NetworkInformation;

namespace NetworkConnectionAnalyzer.Models;

public class NetworkInterfaceModel
{
    public string Name { get; set; }
    public string IpAddress { get; set; }
    public string SubnetMask { get; set; }
    public string MacAddress { get; set; }
    public OperationalStatus Status { get; set; }
    public long Speed { get; set; }
    public NetworkInterfaceType InterfaceType { get; set; }
}
