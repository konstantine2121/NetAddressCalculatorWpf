using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NetAddressCalculator.Core;
using System.Net;

namespace NetAddressCalculatorWpf;

internal class MainWindowVM : ObservableObject
{
    private const char IpPrefixSeparatorChar = '/';

    private string _input;
    private string _networkAddress;
    private string _error;

    public MainWindowVM ()
    {
        CalculateNetworkAddressCommand = new RelayCommand(CalculateNetworkAddress);
    }

    public string InputExample { get; } = "172.16.0.0/16";
    public string Input { get => _input; set => SetProperty(ref _input, value); }
    public string Error { get => _error; set => SetProperty(ref _error, value); }
    public IRelayCommand CalculateNetworkAddressCommand { get; }
    public string NetworkAddress { get => _networkAddress; set => SetProperty(ref _networkAddress, value); }


    private void CalculateNetworkAddress()
    {
        Error = string.Empty;
        NetworkAddress = string.Empty;

        try
        {
            if (ValidateArgs(out var lineArgs) &&
                IPv4Calculator.TryCalcualteNetworkAddress(lineArgs[0], uint.Parse(lineArgs[1]), out var address))
            {
                NetworkAddress = address.ToString();
            }
        }
        catch (Exception ex)
        {
            Error += Environment.NewLine + ex.Message;
        }
    }

    private bool ValidateArgs(out string[] lineArgs)
    {
        if (string.IsNullOrWhiteSpace(Input))
        {

            Error = "Empty line.";
            lineArgs = new string[0];

            return false;
        }

        return 
            ValidateNumberOfArgs(Input, out lineArgs) &&
            ValidateIp(lineArgs[0]) &
            ValidatePrefix(lineArgs[1]);

        bool ValidateNumberOfArgs(string line, out string[] lineArgs)
        {
            lineArgs = line.Split(IpPrefixSeparatorChar, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (lineArgs.Length != 2)
            {
                Error = "Invalid line format. Expected 'IP/Prefix'.";
                return false;
            }

            return true;
        }

        bool ValidateIp(string ip)
        {
            if (IPAddress.TryParse(ip, out _))
            {
                return true;
            }

            Error = "Invalid IP" + Environment.NewLine;

            return false;
        }

        bool ValidatePrefix(string prefix)
        {
            if (uint.TryParse(prefix, out var result))
            {
                if (result > 32)
                {
                    Error += "Prefix must be less or equal 32";
                    return false;
                }

                return true;
            }

            Error += "Invalid prefix";

            return false;
        }
    }


}
