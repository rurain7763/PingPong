using MessagePack;
using UnityEngine;

public class PingPong : AppManager
{
    public static new PingPong Instance
    {
        get
        {
            return AppManager.Instance as PingPong;
        }
    }

    public UISystem UISys { get; private set; }
    public PingPongAppDataSystem AppDataSys { get; private set; }
    public PingPongUserDataSystem UserDataSys { get; private set; }
    public AudioSystem AudioSys { get; private set; }
    public SceneSystem SceneSys { get; private set; }
    public ResourcesSystem ResourcesSys { get; private set; }
    public ScreenEffectSystem ScreenEffectSys { get; private set; }
    public InputSystem InputSystem { get; private set; }
    public VFXSystem VFXSys { get; private set; }
    public PingPongInGameSystem InGameSys { get; private set; }
    public PingPongNetworkSystem NetworkSys { get; private set; }
    public LocalizationSystem LocalizationSys { get; private set; }

    public Camera UICamera;
    public Transform InGameUIWorldTransform;
    public Transform InGameUIScreenTransform;

    public EventDispatcher EventDispatcher { get; private set; } = new EventDispatcher();

    protected override void Init()
    {
        isDontDestroyOnLoad = true;

        base.Init();

        NetworkSys = AttachSystem<PingPongNetworkSystem>();
        AppDataSys = AttachSystem<PingPongAppDataSystem>();
        UserDataSys = AttachSystem<PingPongUserDataSystem>();
        ResourcesSys = AttachSystem<ResourcesSystem>();
        LocalizationSys = AttachSystem<LocalizationSystem>();
        SceneSys = AttachSystem<SceneSystem>();
        InputSystem = AttachSystem<InputSystem>();
        VFXSys = AttachSystem<VFXSystem>();
        InGameSys = AttachSystem<PingPongInGameSystem>();
        AudioSys = GetSystem<AudioSystem>();
        UISys = GetSystem<UISystem>();
        ScreenEffectSys = GetSystem<ScreenEffectSystem>();
    }

    private void Update()
    {
        EventDispatcher.PollEvents();
    }
}

// Helper static class for easy access to commonly used systems
public static class PP
{
    public static AudioSystem AudioSys => PingPong.Instance.AudioSys;
    public static UISystem UISys => PingPong.Instance.UISys;
    public static SceneSystem SceneSys => PingPong.Instance.SceneSys;
    public static PingPongAppDataSystem AppDataSys => PingPong.Instance.AppDataSys;
    public static PingPongUserDataSystem UserDataSys => PingPong.Instance.UserDataSys;
    public static ResourcesSystem ResourcesSys => PingPong.Instance.ResourcesSys;
    public static ScreenEffectSystem ScreenEffectSys => PingPong.Instance.ScreenEffectSys;
    public static InputSystem InputSys => PingPong.Instance.InputSystem;
    public static VFXSystem VFXSys => PingPong.Instance.VFXSys;
    public static PingPongInGameSystem InGameSys => PingPong.Instance.InGameSys;
    public static PingPongNetworkSystem NetSys => PingPong.Instance.NetworkSys;
    public static LocalizationSystem LocalizationSys => PingPong.Instance.LocalizationSys;
    public static Camera UICamera => PingPong.Instance.UICamera;
    public static Transform InGameUIWorldTrans => PingPong.Instance.InGameUIWorldTransform;
    public static Transform InGameUIScreenTrans => PingPong.Instance.InGameUIScreenTransform;
}
