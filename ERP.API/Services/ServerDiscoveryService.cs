using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ERP.API.Services;

public class ServerDiscoveryService : BackgroundService
{
    private const int DiscoveryPort = 5050;
    private const string DiscoveryRequest = "ERP_DISCOVER";
    private const string DiscoveryResponse = "ERP_SERVER";
    private readonly ILogger<ServerDiscoveryService> _logger;

    public ServerDiscoveryService(ILogger<ServerDiscoveryService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        UdpClient? udpClient = null;
        try
        {
            udpClient = new UdpClient(DiscoveryPort);
            udpClient.EnableBroadcast = true;
        }
        catch (SocketException)
        {
            _logger.LogWarning("Discovery port {Port} is already in use. Server discovery disabled.", DiscoveryPort);
            return;
        }

        using (udpClient)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = await udpClient.ReceiveAsync(stoppingToken);
                    var message = Encoding.UTF8.GetString(result.Buffer);

                    if (message == DiscoveryRequest)
                    {
                        var serverIp = GetLocalIpAddress();
                        var response = Encoding.UTF8.GetBytes($"{DiscoveryResponse}|{serverIp}|5000");
                        await udpClient.SendAsync(response, response.Length, result.RemoteEndPoint);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch
                {
                    await Task.Delay(1000, stoppingToken);
                }
            }
        }
    }

    private static string GetLocalIpAddress()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
        socket.Connect("8.8.8.8", 65530);
        var endPoint = (IPEndPoint)socket.LocalEndPoint!;
        return endPoint.Address.ToString();
    }
}
