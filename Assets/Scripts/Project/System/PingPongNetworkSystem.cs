using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using Unity.VisualScripting;

public class PingPongNetworkSystem : AppSystem
{
    public const string MAIN_SERVICE_IP_ADDRESS = "192.168.50.48";
    public const int MAIN_SERVICE_PORT = 9090;

    public const string CHAT_SERVICE_IP_ADDRESS = "192.168.50.48";
    public const int CHAT_SERVICE_PORT = 9091;

    public const string PVP_SERVICE_IP_ADDRESS = "192.168.50.48";
    public const int PVP_SERVICE_PORT = 9092;

    public const string INBOX_SERVICE_IP_ADDRESS = "192.168.50.48";
    public const int INBOX_SERVICE_PORT = 9093;

    private AsyncTcpClient mainService;
    private AsyncTcpClient chatService;
    private AsyncTcpClient pvpService;
    private AsyncTcpClient inboxService;

    public event Action<Packet> OnReceiveMainServicePacket
    {
        add { mainService.OnPacketReceived += value; }
        remove { mainService.OnPacketReceived -= value; }
    }

    public event Action<Packet> OnReceiveChatServicePacket
    {
        add { chatService.OnPacketReceived += value; }
        remove { chatService.OnPacketReceived -= value; }
    }

    public event Action<Packet> OnReceivePvpServicePacket
    {
        add { pvpService.OnPacketReceived += value; }
        remove { pvpService.OnPacketReceived -= value; }
    }

    public event Action<Packet> OnReceiveInboxServicePacket
    {
        add { inboxService.OnPacketReceived += value; }
        remove { inboxService.OnPacketReceived -= value; }
    }

    public override void OnAttach(AppManager appManager)
    {
        base.OnAttach(appManager);

        mainService = new AsyncTcpClient();
        chatService = new AsyncTcpClient();
        pvpService = new AsyncTcpClient();
        inboxService = new AsyncTcpClient();
    }

    public bool IsConnectedToMainService()
    {
        return mainService.IsConnected();
    }

    public bool IsConnectedToChatService()
    {
        return chatService.IsConnected();
    }

    public bool IsConnectedToPvpService()
    {
        return pvpService.IsConnected();
    }

    public bool IsConnectedToInboxService()
    {
        return inboxService.IsConnected();
    }

    private async UniTask<bool> ConnectToService(AsyncTcpClient client, string ipAddress, int port)
    {
        try
        {
            int maxRetryCount = 5;
            int retryCount = 0;
            while (retryCount < maxRetryCount)
            {
                await client.Connect(ipAddress, port);

                bool connected = client.IsConnected();
                if (connected)
                {
                    Logger.Info($"Connected to {ipAddress}:{port}.");
                    return true;
                }

                retryCount++;
                await UniTask.Delay(1000);
            }

            return false;
        }
        catch (Exception e)
        {
            Logger.Error($"Failed to connect: {e}");
            return false;
        }
    }

    public async UniTask<bool> ConnectToMainService()
    {
        return await ConnectToService(mainService, MAIN_SERVICE_IP_ADDRESS, MAIN_SERVICE_PORT);
    }

    public async UniTask<bool> ConnectToChatService()
    {
        return await ConnectToService(chatService, CHAT_SERVICE_IP_ADDRESS, CHAT_SERVICE_PORT);
    }

    public async UniTask<bool> ConnectToPvpService()
    {
        return await ConnectToService(pvpService, PVP_SERVICE_IP_ADDRESS, PVP_SERVICE_PORT);
    }

    public async UniTask<bool> ConnectToInboxService()
    {
        return await ConnectToService(inboxService, INBOX_SERVICE_IP_ADDRESS, INBOX_SERVICE_PORT);
    }

    public void DisconnectFromMainService()
    {
        mainService.Disconnect();
    }

    public void DisconnectFromChatService()
    {
        chatService.Disconnect();
    }

    public void DisconnectFromPvpService()
    {
        pvpService.Disconnect();
    }

    public void DisconnectFromInboxService()
    {
        inboxService.Disconnect();
    }

    private async UniTask<TResponse> RequestToService<TRequest, TResponse>(AsyncTcpClient client, TRequest request, int timeoutMillis = 5000, CancellationTokenSource cts = null) where TRequest : IPacketPayload where TResponse : IPacketPayload, IPacketResponsePayload, new()
    {         
        try
        {
            Packet reqPacket = Local.GeneratePacketFromPayload(request);
            if (cts == null)
            {
                var responsePacket = await client.SendRequestAndWaitResponse(reqPacket, timeoutMillis); ;
                TResponse responsePayload = Local.GeneratePayloadFromPacket<TResponse>(responsePacket);
                return responsePayload;
            }
            else
            {
                var responsePacket = await client.SendRequestAndWaitResponse(reqPacket, timeoutMillis).AsUniTask().AttachExternalCancellation(cts.Token);
                if (cts.IsCancellationRequested)
                {
                    TResponse responsePayload = new TResponse();
                    responsePayload.success = false;
                    responsePayload.message = "Request cancelled.";
                    return responsePayload;
                }
                else
                {
                    TResponse responsePayload = Local.GeneratePayloadFromPacket<TResponse>(responsePacket);
                    return responsePayload;

                }
            }
        }
        catch (TimeoutException)
        {
            TResponse responsePayload = new TResponse();
            responsePayload.success = false;
            responsePayload.message = $"Request Timeout : {timeoutMillis}ms";
            return responsePayload;
        }
        catch (Exception e)
        {
            TResponse responsePayload = new TResponse();
            responsePayload.success = false;
            responsePayload.message = $"RequestToService Exception: {e.ToShortString()}";
            return responsePayload;
        }
    }

    public async UniTask<TResponse> RequestToMainService<TRequest, TResponse>(TRequest request, int timeoutMillis = 0, CancellationTokenSource cts = null) where TRequest : IPacketPayload where TResponse : IPacketPayload, IPacketResponsePayload, new()
    {
        return await RequestToService<TRequest, TResponse>(mainService, request, timeoutMillis, cts);
    }

    public async UniTask<TResponse> RequestToChatService<TRequest, TResponse>(TRequest request, int timeoutMillis = 0, CancellationTokenSource cts = null) where TRequest : IPacketPayload where TResponse : IPacketPayload, IPacketResponsePayload, new()
    {
        return await RequestToService<TRequest, TResponse>(chatService, request, timeoutMillis, cts);
    }

    public async UniTask<TResponse> RequestToPvpService<TRequest, TResponse>(TRequest request, int timeoutMillis = 0, CancellationTokenSource cts = null) where TRequest : IPacketPayload where TResponse : IPacketPayload, IPacketResponsePayload, new()
    {
        return await RequestToService<TRequest, TResponse>(pvpService, request, timeoutMillis, cts);
    }

    public async UniTask<TResponse> RequestToInboxService<TRequest, TResponse>(TRequest request, int timeoutMillis = 0, CancellationTokenSource cts = null) where TRequest : IPacketPayload where TResponse : IPacketPayload, IPacketResponsePayload, new()
    {
        return await RequestToService<TRequest, TResponse>(inboxService, request, timeoutMillis, cts);
    }

    void OnApplicationQuit()
    {
        pvpService.Disconnect();
        chatService.Disconnect();
        mainService.Disconnect();
        inboxService.Disconnect();
    }
}
