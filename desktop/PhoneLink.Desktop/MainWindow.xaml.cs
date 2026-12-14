using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Windows;

namespace PhoneLink.Desktop;

public partial class MainWindow : Window
{
    private sealed record NetworkChoice(string DisplayName, string Address, NetworkInterface Interface)
    {
        public override string ToString() => DisplayName;
    }

    private List<NetworkChoice> _networks = [];

    public MainWindow()
    {
        InitializeComponent();
        RefreshNetworks();
    }

    private void RefreshNetworks_Click(object sender, RoutedEventArgs e) => RefreshNetworks();

    private void NetworkComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (NetworkComboBox.SelectedItem is NetworkChoice choice)
            IpAddressText.Text = choice.Address;
    }

    private void RefreshNetworks()
    {
        var selectedAddress = (NetworkComboBox.SelectedItem as NetworkChoice)?.Address;
        _networks = NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                        n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                        n.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
            .SelectMany(n => n.GetIPProperties().UnicastAddresses
                .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork &&
                            !IPAddress.IsLoopback(a.Address))
                .Select(a => new NetworkChoice(
                    $"{n.Name} ({n.NetworkInterfaceType}) — {a.Address}",
                    a.Address.ToString(), n)))
            .OrderBy(n => n.DisplayName)
            .ToList();

        NetworkComboBox.ItemsSource = _networks;
        var preferred = _networks.FirstOrDefault(n => n.Address == selectedAddress)
                        ?? _networks.FirstOrDefault();
        NetworkComboBox.SelectedItem = preferred;

        if (preferred is null)
        {
            IpAddressText.Text = "No active IPv4 network found";
            StatusText.Text = "Connect to Wi-Fi or enable a hotspot";
        }
        else
        {
            IpAddressText.Text = preferred.Address;
            StatusText.Text = $"{_networks.Count} network address(es) detected";
        }
    }
}
