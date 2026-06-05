using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class ChatController : MonoBehaviour
{
    private ChatUI chatUI;

    private CancellationTokenSource startChatCTS;

    public void OpenChat()
    {
        chatUI = PP.UISys.OpenPopup<ChatUI>();
        chatUI.SetOnClickClose(() => { 
            StopChat(); 
            PP.NetSys.OnReceiveChatServicePacket -= HandleRecieveChatServicePacket;
        });
        chatUI.SetOnClickSend((message) =>
        {
            SendChat(Local.GLOBAL_CHAT_ROOM_ID, message);
            chatUI.AddCurrentUserChatSlot(message);
        });
        chatUI.SetAsLodingMode();

        StartChat((roomId, resJoinChatRoomPayload) =>
        {
            chatUI.AddUserChatSlots(resJoinChatRoomPayload.GetHistorySpan());
            chatUI.SetAsChatMode();
        });

        PP.NetSys.OnReceiveChatServicePacket += HandleRecieveChatServicePacket;
    }

    public void StartChat(Action<int, ResJoinChatRoomPayload> onComplete)
    {
        if (PP.NetSys.IsConnectedToChatService() || startChatCTS != null)
        {
            return;
        }

        startChatCTS = new CancellationTokenSource();
        StartChatAsync(onComplete).Forget();
    }

    private async UniTask StartChatAsync(Action<int, ResJoinChatRoomPayload> onComplete)
    {
        try
        {
            var conn = await PP.NetSys.ConnectToChatService();
            if (!conn)
            {
                var messageUI = PP.UISys.OpenPopup<MessagePopupUI>(UISortingOrder.OverlayPopup);
                messageUI.SetTitle("Network Error");
                messageUI.SetMessage("Failed to connect to chat server.");
                return;
            }

            ReqLoginChatPayload reqLoginChatPayload = new()
            {
                uuid = PP.UserDataSys.CurrentUUID,
            };

            ReqJoinChatRoomPayload reqJoinChatRoomPayload = new()
            {
                roomid = Local.GLOBAL_CHAT_ROOM_ID,
            };

            const int maxRetryCount = 3;
            int retryCount = 0;
            bool completed = false;
            string errorMessage = string.Empty;
            int step = 0;

            while (!completed && retryCount < maxRetryCount)
            {
                startChatCTS.Token.ThrowIfCancellationRequested();

                if (step == 0) // Login to chat server
                {
                    var resLoginChatPayload = await PP.NetSys.RequestToChatService<ReqLoginChatPayload, ResLoginChatPayload>(reqLoginChatPayload).AttachExternalCancellation(startChatCTS.Token);
                    if (!resLoginChatPayload.success)
                    {
                        if (++retryCount == maxRetryCount)
                        {
                            errorMessage = resLoginChatPayload.message;
                        }
                        else
                        {
                            await UniTask.Delay(1000, cancellationToken: startChatCTS.Token);
                        }

                        continue;
                    }

                    retryCount = 0;
                    errorMessage = string.Empty;
                    step = 1;
                }
                else if (step == 1) // Join global chat room
                {
                    var resJoinChatRoomPayload = await PP.NetSys.RequestToChatService<ReqJoinChatRoomPayload, ResJoinChatRoomPayload>(reqJoinChatRoomPayload).AttachExternalCancellation(startChatCTS.Token);
                    if (!resJoinChatRoomPayload.success)
                    {
                        if (++retryCount == maxRetryCount)
                        {
                            errorMessage = resJoinChatRoomPayload.message;
                        }
                        else
                        {
                            await UniTask.Delay(1000, cancellationToken: startChatCTS.Token);
                        }
                        continue;
                    }

                    onComplete?.Invoke(reqJoinChatRoomPayload.roomid, resJoinChatRoomPayload);
                    completed = true;
                }
            }

            if (!completed)
            {
                var messageUI = PP.UISys.OpenPopup<MessagePopupUI>(UISortingOrder.OverlayPopup);
                messageUI.SetTitle("Network Error");
                messageUI.SetMessage(errorMessage);
            }
        }
        catch (OperationCanceledException)
        {
            Logger.Info("StartChatAsync canceled.");
        }
        catch (Exception e)
        {
            Logger.Error($"StartChatAsync Exception: {e}");
        }
        finally
        {
            startChatCTS = null;
        }
    }

    public void StopChat()
    {
        if (startChatCTS != null)
        {
            startChatCTS.Cancel();
            startChatCTS = null;
        }
        else if (PP.NetSys.IsConnectedToChatService())
        {
            PP.NetSys.DisconnectFromChatService();
        }
    }

    public void SendChat(int roomId, string message, Action onComplete = null)
    {
        if (!PP.NetSys.IsConnectedToChatService())
        {
            return;
        }

        SendChatAsync(roomId, message, onComplete).Forget();
    }

    private async UniTask SendChatAsync(int roomId, string message, Action onComplete)
    {
        if (!PP.NetSys.IsConnectedToChatService())
        {
            return;
        }

        try
        {
            ReqChatMessagePayload reqChatMessagePayload = new()
            {
                roomid = roomId,
                message = message,
            };

            var resChatMessagePayload = await PP.NetSys.RequestToChatService<ReqChatMessagePayload, ResChatMessagePayload>(reqChatMessagePayload);

            if (resChatMessagePayload.success)
            {
                onComplete?.Invoke();
            }
        }
        catch (Exception e)
        {
            Logger.Error($"SendChatAsync Exception: {e}");
        }
    }

    private void HandleRecieveChatServicePacket(Packet packet)
    {
        PacketHeader header = new();
        packet.GetHeader(ref header);

        PacketID packetID = (PacketID)header.packetId;

        switch (packetID)
        {
            case PacketID.EventChatMessage:
                {
                    var payload = Local.GeneratePayloadFromPacket<EventChatMessagePayload>(packet);
                    chatUI.AddOtherUserChatSlot(payload.message);
                }
                break;
        }
    }
}