using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using NetworkConnectionAnalyzer.Models;
using NetworkConnectionAnalyzer.Services;
using NetworkConnectionAnalyzer.Helpers;

namespace NetworkConnectionAnalyzer.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private ObservableCollection<NetworkInterfaceModel> _interfaces;
    private NetworkInterfaceModel _selectedInterface;
    private string _url;
    private string _parsedInfo;
    private string _pingResult;
    private string _dnsResult;
    private string _addressType;
    private ObservableCollection<string> _urlHistory;

    public MainViewModel()
    {
        LoadInterfaces();
        UrlHistory = new ObservableCollection<string>();
        ParseUrlCommand = new RelayCommand(ParseUrl);
        PingCommand = new RelayCommand(async () => await PingAsync());
        DnsCommand = new RelayCommand(async () => await DnsLookupAsync());
        CheckAddressTypeCommand = new RelayCommand(CheckAddressType);
    }

    public ObservableCollection<NetworkInterfaceModel> Interfaces
    {
        get => _interfaces;
        set { _interfaces = value; OnPropertyChanged(); }
    }

    public NetworkInterfaceModel SelectedInterface
    {
        get => _selectedInterface;
        set { _selectedInterface = value; OnPropertyChanged(); }
    }

    public string Url
    {
        get => _url;
        set { _url = value; OnPropertyChanged(); }
    }

    public string ParsedInfo
    {
        get => _parsedInfo;
        set { _parsedInfo = value; OnPropertyChanged(); }
    }

    public string PingResult
    {
        get => _pingResult;
        set { _pingResult = value; OnPropertyChanged(); }
    }

    public string DnsResult
    {
        get => _dnsResult;
        set { _dnsResult = value; OnPropertyChanged(); }
    }

    public string AddressType
    {
        get => _addressType;
        set { _addressType = value; OnPropertyChanged(); }
    }

    public ObservableCollection<string> UrlHistory
    {
        get => _urlHistory;
        set { _urlHistory = value; OnPropertyChanged(); }
    }

    public RelayCommand ParseUrlCommand { get; }
    public RelayCommand PingCommand { get; }
    public RelayCommand DnsCommand { get; }
    public RelayCommand CheckAddressTypeCommand { get; }

    private void LoadInterfaces()
    {
        Interfaces = new ObservableCollection<NetworkInterfaceModel>(NetworkService.GetNetworkInterfaces());
    }

    private void ParseUrl()
    {
        if (string.IsNullOrWhiteSpace(Url)) return;

        var result = UrlDnsService.ParseUrl(Url, out string scheme, out string host, out int port, out string path, out string query, out string fragment);
        if (result == "OK")
        {
            ParsedInfo = $"Схема: {scheme}\nХост: {host}\nПорт: {port}\nПуть: {path}\nПараметры: {query}\nФрагмент: {fragment}";
            if (!UrlHistory.Contains(Url)) UrlHistory.Insert(0, Url);
        }
        else
        {
            ParsedInfo = result;
        }
    }

    private async Task PingAsync()
    {
        if (string.IsNullOrWhiteSpace(Url)) return;
        var host = new Uri(Url).Host;
        PingResult = await UrlDnsService.PingHostAsync(host);
    }

    private async Task DnsLookupAsync()
    {
        if (string.IsNullOrWhiteSpace(Url)) return;
        var host = new Uri(Url).Host;
        DnsResult = UrlDnsService.GetDnsInfo(host);
    }

    private void CheckAddressType()
    {
        if (SelectedInterface == null) return;
        AddressType = UrlDnsService.GetAddressType(SelectedInterface.IpAddress);
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
