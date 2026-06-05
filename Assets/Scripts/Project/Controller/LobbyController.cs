using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class LobbyFindGameData
{
    public ObservableValue<bool> IsFindingGame = new(false);
    public ObservableValue<float> FindGameElapsedTime = new(0f);
}

public class LobbyController : MonoBehaviour
{
    [SerializeField] private ChatController chatController;
    [SerializeField] private InboxController inboxController;

    LobbyFindGameData findGameData = new();

    private object findGameLock = new();
    private CancellationTokenSource findGameCTS;

    LobbyUI lobbyUI;

    private void Start()
    {
        lobbyUI = PP.UISys.OpenStatic<LobbyUI>();

        lobbyUI.SetGolds(PP.UserDataSys.Goods.Golds);
        lobbyUI.SetGems(PP.UserDataSys.Goods.Gems);

        lobbyUI.SetOnClickSettings(() => {
            var ui = PingPong.Instance.UISys.OpenPopup<SettingsUI>();
            ui.SetOnClickCloseButton(() => {
                PP.UISys.ClosePopup(ui);
                PP.UserDataSys.UploadTables(typeof(UserSettingsDataTable));
            });
            ui.SetSFXVolume(PP.UserDataSys.Settings.SFXVolume.Value);
            ui.SetOnChangedSFXVolume((value) => {
                PP.UserDataSys.Settings.SFXVolume.Value = value;
                PP.AudioSys.SetSFXVolume(value); 
            });
            ui.SetMusicVolume(PP.UserDataSys.Settings.MusicVolume.Value);
            ui.SetOnChangedMusicVolume((value) => {
                PP.UserDataSys.Settings.MusicVolume.Value = value;
                PP.AudioSys.SetVolume(value); 
            });
        });

        lobbyUI.SetFindingGameState(false);
        lobbyUI.SetOnClickBattle(() => {
            FindGame();

            var ui = PP.UISys.OpenPopup<FindGameUI>();
            ui.SetFindingGameState(true);
            ui.SetOnClickOkButton(() => { ui.CloseThis(); });
            ui.SetOnClickCancelButton(() =>
            {
                CancelFindGame();
                ui.CloseThis();
            });
        });

        lobbyUI.SetOnClickHeroes(() =>
        {
            var ui = PP.UISys.OpenPopup<HeroListUI>();
            ui.SetOnClickEquip((characterData, heroData, equipment) => {
                heroData.SetEquippedEquipmentSerialNumber(equipment.Slot, equipment.SerialNumber);
                PP.UserDataSys.UploadTables(typeof(UserHeroData));
            });
        });

        lobbyUI.SetOnClickChat(chatController.OpenChat);
        lobbyUI.SetOnClickInbox(inboxController.OpenInbox);

        PP.ScreenEffectSys.FadeIn(1.0f);
        PP.AudioSys.PlayBGM(Local.BGM_LOBBY);
    }

    public void FindGame()
    {
        if (findGameData.IsFindingGame.Value)
        {
            return;
        }

        lock (findGameLock)
        {
            findGameData.IsFindingGame.Value = true;
            findGameCTS = new CancellationTokenSource();
        }
        FindGameAsync().Forget();
    }

    private async UniTaskVoid FindGameAsync()
    {
        try
        {
            ReqFindMatchPayload reqFindMatchPayload = new ReqFindMatchPayload();

            var resFindMatchPayload = await PP.NetSys.RequestToMainService<ReqFindMatchPayload, ResFindMatchPayload>(reqFindMatchPayload).AttachExternalCancellation(findGameCTS.Token);
            if (!resFindMatchPayload.success)
            {
                var messageUI = PP.UISys.OpenPopup<MessagePopupUI>(UISortingOrder.OverlayPopup);
                messageUI.SetTitle("Find Match Error");
                messageUI.SetMessage(resFindMatchPayload.message);

                findGameData.IsFindingGame.Value = false;

                return;
            }

            TeamSide teamSide = (TeamSide)resFindMatchPayload.team_side;

            var findGameUI = PingPong.Instance.UISys.GetFirstActivePopup<FindGameUI>();
            if (findGameUI == null)
            {
                findGameUI = PingPong.Instance.UISys.OpenPopup<FindGameUI>();
            }
            findGameUI.SetFindingGameState(false);

            await UniTask.WaitForSeconds(2.0f);

            PP.AudioSys.StopBGM();

            var gameVsUI = PP.UISys.OpenPopup<GameVSUI>(UISortingOrder.OverlayPopup);
            if (teamSide == TeamSide.A)
            {
                gameVsUI.SetASidePlayerName(PP.UserDataSys.Info.NickName);
                gameVsUI.SetBSidePlayerName(resFindMatchPayload.opponent_nickname);
            }
            else if (teamSide == TeamSide.B)
            {
                gameVsUI.SetASidePlayerName(resFindMatchPayload.opponent_nickname);
                gameVsUI.SetBSidePlayerName(PP.UserDataSys.Info.NickName);
            }

            await UniTask.WaitForSeconds(1.0f);

            PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.SwordClash));

            await UniTask.WaitForSeconds(1.0f);

            PP.ScreenEffectSys.FadeOut(1.0f);

            await UniTask.WaitForSeconds(1.0f);

            PP.ScreenEffectSys.Reset();
            gameVsUI.CloseThis();

            var loadingUI = PP.UISys.OpenPopup<LoadingUI>(UISortingOrder.OverlayPopup);

            loadingUI.SetProgress(0f);

            bool connected = await PP.NetSys.ConnectToPvpService();
            if (!connected)
            {
                var messageUI = PP.UISys.OpenPopup<MessagePopupUI>(UISortingOrder.OverlayPopup);
                messageUI.SetTitle("Network Error");
                messageUI.SetMessage("Failed to connect to PvP service.");

                PP.AudioSys.PlayBGM(Local.BGM_LOBBY);
                findGameUI.CloseThis();
                loadingUI.CloseThis();
                return;
            }

            loadingUI.SetProgress(0.3f);

            ReqJoinMatchPayload reqJoinMatchPayload = new ReqJoinMatchPayload()
            {
                match_id = resFindMatchPayload.match_id,
                uuid = PP.UserDataSys.Info.UUID,
                team_side = resFindMatchPayload.team_side
            };

            var resJoinMatchPayload = await PP.NetSys.RequestToPvpService<ReqJoinMatchPayload, ResJoinMatchPayload>(reqJoinMatchPayload);
            if (!resJoinMatchPayload.success)
            {
                var messageUI = PP.UISys.OpenPopup<MessagePopupUI>(UISortingOrder.OverlayPopup);
                messageUI.SetTitle("Join Match Error");
                messageUI.SetMessage(resJoinMatchPayload.message);

                PP.NetSys.DisconnectFromPvpService();
                PP.AudioSys.PlayBGM(Local.BGM_LOBBY);
                findGameUI.CloseThis();
                loadingUI.CloseThis();
                return;
            }

            loadingUI.SetProgress(0.4f);

            PP.InGameSys.MatchID = resFindMatchPayload.match_id;
            PP.InGameSys.CurrentTeamSide = teamSide;
            PP.InGameSys.OpponentUUID = resFindMatchPayload.opponent_uuid;

            loadingUI.SetProgress(0.5f);

            await PP.UserDataSys.UpdatePvpDatas();

            loadingUI.SetProgress(0.7f);

            await PP.UserDataSys.UpdatePvpOpponentDatas(PP.InGameSys.OpponentUUID);

            loadingUI.SetProgress(0.9f);

            PP.SceneSys.LoadSceneAsync(
                Local.SCENE_INDEX_IN_GAME_PVP,
                (progress) => { loadingUI.SetProgress(0.5f + 0.5f * progress); },
                () => {
                    PingPong.Instance.UISys.CloseAllStatics();
                    PingPong.Instance.UISys.CloseAllPopups();
                }
            );
        }
        catch (OperationCanceledException ce)
        {
            Logger.Info($"FindGameAsync Canceled: {ce}");
        }
        catch (Exception e)
        {
            Logger.Error($"FindGameAsync Exception: {e}");
        }
        finally
        {
            lock (findGameLock)
            {
                findGameData.IsFindingGame.Value = false;
                findGameCTS = null;
            }
        }
    }

    public void CancelFindGame()
    {
        if (!findGameData.IsFindingGame.Value)
        {
            return;
        }

        CancelFindGameAsync().Forget();
    }

    private async UniTaskVoid CancelFindGameAsync()
    {
        try
        {
            ReqCancelFindMatchPayload reqCancelFindMatchPayload = new ReqCancelFindMatchPayload();
            
            var resCancelFindMatchPayload = await PP.NetSys.RequestToMainService<ReqCancelFindMatchPayload, ResCancelFindMatchPayload>(reqCancelFindMatchPayload);
            if (!resCancelFindMatchPayload.success)
            {
                Logger.Warn($"CancelFindGameAsync failed: {resCancelFindMatchPayload.message}");
            }
            else
            {
                lock (findGameLock)
                {
                    findGameCTS?.Cancel();
                    findGameCTS = null;
                }
            }
        }
        catch (Exception e)
        {
            Logger.Error($"CancelFindGameAsync Exception: {e}");
        }
    }
}
