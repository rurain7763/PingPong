using UnityEngine;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;

public class TitleController : MonoBehaviour
{
    public class LoadingData
    {
        public ObservableValue<bool> IsLoading { get; private set; } = new(false);
        public ObservableValue<float> LoadingProgress { get; private set; } = new(0);
    }

    private LoadingData loadingData = new();

    private TitleUI titleUI;

    private void Start()
    {
        titleUI = PP.UISys.OpenStatic<TitleUI>();

        titleUI.SetActiveWelcome(true);
        titleUI.SetActiveLodingPorgressBar(false);

        titleUI.SetOnClickBackground(() => { StartLoading(); });

        loadingData.LoadingProgress.OnValueChanged += (progress) =>
        {
            titleUI.SetLodingProgressBar(progress);
        };

        PP.AudioSys.SetVolume(0.1f);
        PP.AudioSys.PlayBGM(Local.BGM_TITLE);
    }

    public void StartLoading()
    {
        if (loadingData.IsLoading.Value)
        {
            return;
        }

        loadingData.IsLoading.Value = true;

        titleUI.SetActiveWelcome(false);
        titleUI.SetActiveLodingPorgressBar(true);
        titleUI.SetLodingProgressBar(0f);

        StartLoadingAsync().Forget();
    }

    private async UniTaskVoid StartLoadingAsync()
    {
        try
        {
            loadingData.LoadingProgress.Value = 0.0f;
            await ConnectToServerAsync();
            loadingData.LoadingProgress.Value = 0.2f;
            await PP.AppDataSys.UpdateEssentialDatas();
            loadingData.LoadingProgress.Value = 0.5f;
            ulong uuid = await LoginOrSignUpAsync();
            PP.UserDataSys.SetCurrentUser(uuid);
            loadingData.LoadingProgress.Value = 0.6f;
            await PP.NetSys.ConnectToInboxService();
            loadingData.LoadingProgress.Value = 0.7f;
            await PP.UserDataSys.UpdateEssentialDatas();
            loadingData.LoadingProgress.Value = 0.8f;
            PP.AudioSys.SetBGMVolume(PP.UserDataSys.Settings.MusicVolume.Value);
            PP.AudioSys.SetSFXVolume(PP.UserDataSys.Settings.SFXVolume.Value);
            loadingData.LoadingProgress.Value = 0.9f;
            PP.SceneSys.LoadSceneAsync(
                Local.SCENE_LOBBY_INDEX,
                (progress) => {
                    loadingData.LoadingProgress.Value = loadingData.LoadingProgress.Value + progress * (1.0f - loadingData.LoadingProgress.Value);
                },
                () => {
                    PP.UISys.CloseAllPopups();
                    PP.UISys.CloseAllStatics();
                }
            );
        }
        catch (System.Exception ex)
        {
            Logger.Error($"TitleController StartLoadingAsync Exception: {ex}");
        }
    }

    private async UniTask ConnectToServerAsync()
    {
        bool connected = await PP.NetSys.ConnectToMainService();
        if (connected)
        {
            return;
        }

        var ui = PP.UISys.OpenPopup<ErrorNetworkUI>();

        while (!connected)
        {
            var tcs = new UniTaskCompletionSource<bool>();
            ui.SetAlertMode();
            ui.SetOnClickOk(() => tcs.TrySetResult(true));

            await tcs.Task;

            ui.SetRetryMode();
            connected = await PP.NetSys.ConnectToMainService();
        }

        ui.CloseThis();
    }

    private async UniTask<ulong> LoginOrSignUpAsync()
    {
        ulong uuid = 0;

        var tcsLogin = new UniTaskCompletionSource<ReqLoginPayload>();
        var tcsSignUp = new UniTaskCompletionSource<ReqSignUpPayload>();

        var loginUI = PP.UISys.OpenPopup<LoginUI>();
        loginUI.SetOnClickLogin((username, password) =>
        {
            // TODO: check if id and password are valid format

            var payload = new ReqLoginPayload
            {
                username = username,
                password = password
            };

            tcsLogin.TrySetResult(payload);
        });

        loginUI.SetOnClickSignUp((username, nickname, password) =>
        {
            // TODO: check if id, nickname and password are valid format

            var payload = new ReqSignUpPayload
            {
                username = username,
                nickname = nickname,
                password = password
            };

            tcsSignUp.TrySetResult(payload);
        });

        bool loginSuccess = false;
        while (!loginSuccess)
        {
            // 로그인 또는 회원가입 클릭 이벤트 대기
            var completedTask = await UniTask.WhenAny(tcsLogin.Task, tcsSignUp.Task);

            if (completedTask.winArgumentIndex == 0)
            {
                var loginPayload = completedTask.result1;

                loginUI.SetInteractableLoginButton(false);

                var resLoginPayload = await PP.NetSys.RequestToMainService<ReqLoginPayload, ResLoginPayload>(loginPayload);

                loginSuccess = resLoginPayload.success;
                if (!loginSuccess)
                {
                    var messageUI = PP.UISys.OpenPopup<MessagePopupUI>();
                    messageUI.SetTitle("Login Failed");
                    messageUI.SetMessage(resLoginPayload.message);
                }
                else
                {
                    uuid = resLoginPayload.uuid;
                }

                loginUI.SetInteractableLoginButton(true);

                tcsLogin = new UniTaskCompletionSource<ReqLoginPayload>();
            }
            else if (completedTask.winArgumentIndex == 1)
            {
                var signUpPayload = completedTask.result2;
                var resSignUpPayload = await PP.NetSys.RequestToMainService<ReqSignUpPayload, ResSignUpPayload>(signUpPayload);

                if (!resSignUpPayload.success)
                {
                    var messageUI = PP.UISys.OpenPopup<MessagePopupUI>();
                    messageUI.SetTitle("Sign Up Failed");
                    messageUI.SetMessage("The username is already taken.");
                }

                tcsSignUp = new UniTaskCompletionSource<ReqSignUpPayload>();
            }
        }

        loginUI.CloseThis();

        return uuid;
    }
}
