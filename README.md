# PingPong

Unity 기반의 모바일 PVP RPG 프로젝트입니다. 클라이언트 구조, 데이터 기반 리소스 관리, 서버 연동, PVP 전투 흐름을 구현하기 위해 만든 프로젝트입니다.

## 개발 환경

- Unity 2023.2.16f1
- C#
- MessagePack
- UniTask
- Spine

## 프로젝트 구조

```text
Assets/
├── Animation/          # 캐릭터 및 연출 애니메이션
├── Editor/             # 에디터 확장 코드
├── Prefab/             # 게임 오브젝트 및 UI 프리팹
├── Resources/          # 런타임 로드용 리소스
│   ├── AppData/        # 게임 데이터
│   ├── Audio/          # 프로젝트에서 사용하는 BGM/SFX
│   ├── Prefab/         # 런타임 생성용 프리팹
│   ├── Spine/          # Spine 리소스
│   ├── Texture/        # 텍스처 리소스
│   └── UI/             # UI 리소스
├── Scenes/             # Title, Lobby, PVP, 개발 테스트 씬
├── Scriptable/         # ScriptableObject 기반 설정 데이터
└── Scripts/
    ├── Common/         # 공통 시스템 및 유틸리티
    └── Project/        # PingPong 프로젝트 전용 게임 로직
```

## 주요 기능

- Title, Lobby, PVP 씬 흐름 구성
- 캐릭터, 스탯, 버프, 아이템 시스템 구현
- PVP 전투 상태 및 캐릭터 행동 로직 구현
- 서버 연동을 위한 네트워크 메시지 처리
- CSV 기반 앱 데이터 로드
- UI, 오디오, VFX, 리소스 관리 시스템 구성
- 개발용 캐릭터/VFX 테스트 씬 구성

## 주요 코드

```text
Assets/Scripts/Common/
├── AppDataSystem.cs        # CSV 기반 앱 데이터 관리
├── AudioSystem.cs          # BGM/SFX 재생 관리
├── BuffSystem.cs           # 버프 처리
├── Network.cs              # 네트워크 공통 처리
├── ResourcesSystem.cs      # 런타임 리소스 로드
├── SceneSystem.cs          # 씬 전환 관리
├── StateMachine.cs         # 상태 머신
├── StatSystem.cs           # 스탯 계산
└── UISystem.cs             # UI 생성 및 관리

Assets/Scripts/Project/
├── Character.cs            # 캐릭터 공통 로직
├── Hero.cs                 # 플레이어블 캐릭터 로직
├── HeroStates.cs           # 캐릭터 상태 처리
├── PingPongNetwork.cs      # 프로젝트 네트워크 메시지
├── Controller/             # 씬별 컨트롤러
├── System/                 # 프로젝트 전용 시스템
└── UI/                     # 프로젝트 UI
```

## 씬 구성

```text
Assets/Scenes/Title.unity
Assets/Scenes/Lobby.unity
Assets/Scenes/InGame_Pvp.unity
Assets/Scenes/Dev_Hero.unity
Assets/Scenes/Dev_VFX.unity
```

## 데모 영상

[Demo Video](https://youtu.be/oiZ5a--pyvM)

## 스크린샷

### PVP

![PVP](Docs/Images/Pvp.png)

### Lobby

![Lobby](Docs/Images/Lobby.png)

### Title

![Title](Docs/Images/Title.png)

### Login

![Login](Docs/Images/Login.png)

## 외부 에셋 관리

다음 외부 에셋 원본 폴더는 저장소에 포함하지 않습니다.

```text
Assets/Casual Game Sounds U6/
Assets/Epic Game Music Collection -Free/
Assets/Universal Sound FX/
Assets/Epic Toon FX/
Assets/Layer Lab/
```

프로젝트에서 실제로 사용하는 일부 오디오 파일은 `Assets/Resources/Audio/`에 포함되어 있습니다. 원본 사운드팩 전체를 포함하지 않고, 현재 프로젝트 실행에 필요한 파일만 관리합니다.

## 실행 참고

이 프로젝트는 별도의 서버 프로젝트와 연동되는 클라이언트입니다. 서버 연동 기능을 확인하려면 PingPongServer를 함께 실행해야 합니다.
