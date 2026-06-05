using Cysharp.Threading.Tasks;
using System;
using System.Linq;
using System.Threading;
using UnityEngine;

public class PvpRuntimeData
{
    public ObservableValue<bool> isPaused = new ObservableValue<bool>(false);
    public ObservableValue<float> elapsedTime = new ObservableValue<float>(0f);
}

public class PvpController : MonoBehaviour
{
    [Reference("Background")] public SpriteRenderer backgroundRenderer;
    [Reference("Dim")] public SpriteRenderer dimRenderer;
    [Reference("Character_Points/Left_Player")] public Transform[] leftSideAnchorTransforms;
    [Reference("Character_Points/Right_Player")] public Transform[] rightSideAnchorTransforms;
    [Reference("Center_Point")] public Transform centerPointTransform;

    [SerializeField] public FloatingTextPool floatingTextPool;
    [SerializeField] public HpBarPool hpBarPool;
    [SerializeField] public TargetIndicatorPool targetIndicatorPool;

    PvpRuntimeData runtimeData = new();

    PvpUI pvpUI;

    void Start()
    {
        PP.InGameSys.CenterAnchor = centerPointTransform;

        floatingTextPool.ParentTransform = PP.InGameUIScreenTrans;
        floatingTextPool.Initialize();

        hpBarPool.ParentTransform = PP.InGameUIScreenTrans;
        hpBarPool.Initialize();

        targetIndicatorPool.ParentTransform = PP.InGameUIWorldTrans;
        targetIndicatorPool.Initialize();

        pvpUI = PP.UISys.OpenStatic<PvpUI>();

        runtimeData.elapsedTime.OnValueChanged += (time) => { pvpUI.SetElapsedTime(time); };

        SimulateGameAsync().Forget();
    }

    private async UniTask SimulateGameAsync()
    {
        await SelectHeroesStateStartAsync();
        await SelectHeroesStateUpdateAsync();
        await BattleStateStartAsync();
        var endPayload = await BattleStateUpdateAsync();
        await MatchEndStateStartAsync(endPayload);
    }

    private async UniTask SelectHeroesStateStartAsync()
    {
        bool animCompleted = false;
        pvpUI.PlaySelectHeroesStateNotifyAnim(() => { animCompleted = true; });
        await UniTask.WaitUntil(() => animCompleted);
    }

    private async UniTask SelectHeroesStateUpdateAsync()
    {
        pvpUI.SetElapsedTime(0f);
        pvpUI.SetActiveAbilityInfo(false);
        pvpUI.SetActiveCombatReadinessSlider(false);

        PP.AudioSys.PlayBGM(Local.BGM_IN_GAME_PVP);

        runtimeData.isPaused.Value = true;

        int opponentSpawnedCount = 0;

        Action<Packet> onReceivePvpServicePacket = (packet) =>
        {
            PacketHeader header = new PacketHeader();
            packet.GetHeader(ref header);

            PacketID packetId = (PacketID)header.packetId;

            if (packetId == PacketID.EventSyncSpawnCharacter)
            {
                var charDataTable = PP.AppDataSys.GetTable<CharacterDataTable>();
                var opponentUserHeroDataTable = PP.UserDataSys.GetTable<UserHeroDataTable>(PP.InGameSys.OpponentUUID);

                var payload = Local.GeneratePayloadFromPacket<EventSyncSpawnCharacterPayload>(packet);
                
                var opponentCharData = charDataTable.GetCharacterData(payload.character.id);
                var opponentHeroData = opponentUserHeroDataTable.GetUserHeroData(payload.character.id);

                var opponentHero = SpawnHero(opponentCharData, opponentHeroData, rightSideAnchorTransforms[payload.spawn_index]);
                opponentHero.UUID = payload.character.uuid;
                opponentHero.SetFacing(false);

                PP.InGameSys.RegisterCharacter(opponentHero, PP.InGameSys.OpponentTeamSide);

                ++opponentSpawnedCount;
            }
        };

        PP.NetSys.OnReceivePvpServicePacket += onReceivePvpServicePacket;

        for (int i = 0; i < Local.VAR_MAX_PVP_HERO_COUNT_PER_TEAM; i++)
        {
            // NOTE: request turn permission from server
            ReqTurnPermissionPayload reqPayload = new ReqTurnPermissionPayload()
            {
                match_id = PP.InGameSys.MatchID,
            };

            pvpUI.SetActiveOpponentSelectingHeroNotify(true);

            var permissionResponse = await PP.NetSys.RequestToPvpService<ReqTurnPermissionPayload, ResTurnPermissionPayload>(reqPayload);
            if (!permissionResponse.success)
            {
                Logger.Error($"Failed to get turn permission: {permissionResponse.message}");
                continue;
            }

            pvpUI.SetActiveOpponentSelectingHeroNotify(false);

            bool animCompleted = false;
            pvpUI.PlaySelectYourHeroNotifyAnim(() => { animCompleted = true; });
            await UniTask.WaitUntil(() => animCompleted);

            Logger.Info("Granted turn permission to select and spawn hero.");

            // NOTE: open hero selection UI and wait for player to select a hero
            var indicator = targetIndicatorPool.GetObject();
            indicator.transform.position = leftSideAnchorTransforms[i].position;
            dimRenderer.gameObject.SetActive(true);

            CharacterData selectedCharData = null;
            UserHeroData selectedUserHeroData = null;

            var heroSelectedUI = PP.UISys.OpenPopup<PvpHeroSelectUI>();
            heroSelectedUI.SetOnClickSelect((characterData, userHeroData) => {
                selectedCharData = characterData;
                selectedUserHeroData = userHeroData;
            });

            await UniTask.WaitUntil(() => selectedCharData != null && selectedUserHeroData != null);

            targetIndicatorPool.ReleaseObject(indicator);
            dimRenderer.gameObject.SetActive(false);

            // NOTE: send spawn request to server
            ReqSpawnCharacterPayload reqSpawnPayload = new ReqSpawnCharacterPayload()
            {
                match_id = PP.InGameSys.MatchID,
                character_id = selectedCharData.ID,
                spawn_index = i
            };

            var spawnResponse = await PP.NetSys.RequestToPvpService<ReqSpawnCharacterPayload, ResSpawnCharacterPayload>(reqSpawnPayload);
            if (!spawnResponse.success)
            {
                Logger.Error($"Failed to spawn character: {spawnResponse.message}");
                continue;
            }

            var hero = SpawnHero(selectedCharData, selectedUserHeroData, leftSideAnchorTransforms[i]);
            hero.UUID = spawnResponse.character.uuid;
            hero.SetFacing(true);

            PP.InGameSys.RegisterCharacter(hero, PP.InGameSys.CurrentTeamSide);

            heroSelectedUI.CloseThis();
        }

        await UniTask.WaitUntil(() => opponentSpawnedCount >= Local.VAR_MAX_PVP_HERO_COUNT_PER_TEAM);

        PP.NetSys.OnReceivePvpServicePacket -= onReceivePvpServicePacket;
    }

    private async UniTask BattleStateStartAsync()
    {
        bool startCounterCompleted = false;

        var counterUI = PP.UISys.OpenPopup<StartCounterUI>();
        counterUI.Play(() => { startCounterCompleted = true; });

        await UniTask.WaitUntil(() => startCounterCompleted);

        counterUI.CloseThis();

        runtimeData.isPaused.Value = false;
    }

    private async UniTask<EventMatchEndPayload> BattleStateUpdateAsync()
    {
        pvpUI.SetActiveAbilityInfo(false);
        pvpUI.SetActiveCombatReadinessSlider(true);

        bool running = true;

        CancellationTokenSource cts = new();
        UniTaskCompletionSource<EventCombatActionPayload> combatActionTCS = new();
        EventMatchEndPayload matchEndEvent = default;

        void OnRecievePacket(Packet packet)
        {
            PacketHeader header = new PacketHeader();
            packet.GetHeader(ref header);

            PacketID packetId = (PacketID)header.packetId;

            if (packetId == PacketID.EventCombatAction)
            {
                var combatActionEvent = Local.GeneratePayloadFromPacket<EventCombatActionPayload>(packet);
                combatActionTCS.TrySetResult(combatActionEvent);
            }
            else if (packetId == PacketID.EventMatchEnd)
            {
                matchEndEvent = Local.GeneratePayloadFromPacket<EventMatchEndPayload>(packet);
                running = false;
                cts.Cancel();
            }
        }

        PP.NetSys.OnReceivePvpServicePacket += OnRecievePacket;

        while (running)
        {
            var readinessResponse = await RequestCombatReadiness(cts);
            if (!readinessResponse.success)
            {
                continue;
            }

            pvpUI.UpdateCombatReadinessesSlider(readinessResponse.readinesses);

            var netCR = readinessResponse.readinesses.First();
            if (netCR.value < 1.0f)
            {
                await UniTask.Delay(100);
                continue;
            }
            
            var topCharacter = PP.InGameSys.GetCharacterByUUID(netCR.character_uuid) as Hero;
            if (topCharacter == null)
            {
                Logger.Error($"Attacker with UUID {netCR.character_uuid} not found.");
                continue;
            }

            if (PP.InGameSys.IsCurrentTeamSide(topCharacter))
            {
                var turnHandled = await HandleCurrentPlayerTurn(topCharacter, cts);
                if (!turnHandled)
                {
                    continue;
                }
            }
            else
            {
                await UniTask.WaitForSeconds(2f);

                topCharacter.AbilitySystem.Tick(1);
                topCharacter.BuffSystem.Tick(1);
            }

            var combatActionEvent = await UniTask.WhenAll(combatActionTCS.Task).AttachExternalCancellation(cts.Token);
            if (cts.IsCancellationRequested)
            {
                continue;
            }

            await HandleCombatActionEvent(combatActionEvent[0]);

            var turnEnded = await RequestTurnEnd(cts);
            if (!turnEnded)
            {
                continue;
            }

            combatActionTCS = new UniTaskCompletionSource<EventCombatActionPayload>();
        }

        PP.NetSys.OnReceivePvpServicePacket -= OnRecievePacket;

        return matchEndEvent;
    }

    private async UniTask<ResCombatReadinessesPayload> RequestCombatReadiness(CancellationTokenSource cts)
    {
        ReqCombatReadinessesPayload reqPayload = new ReqCombatReadinessesPayload()
        {
            match_id = PP.InGameSys.MatchID,
        };

        var readinessResponse = await PP.NetSys.RequestToPvpService<ReqCombatReadinessesPayload, ResCombatReadinessesPayload>(reqPayload, 5000, cts);
        if (!readinessResponse.success)
        {
            if (cts.IsCancellationRequested)
            {
                return readinessResponse;
            }

            Logger.Error($"Failed to get combat readinesses: {readinessResponse.message}");
            await UniTask.Delay(1000);
        }

        return readinessResponse;
    }

    private async UniTask<bool> HandleCurrentPlayerTurn(Hero topCharacter, CancellationTokenSource cts)
    {
        ReqCombatActionPermissionPayload reqActionPermissionPayload = new ReqCombatActionPermissionPayload()
        {
            match_id = PP.InGameSys.MatchID,
            actor_uuid = topCharacter.UUID,
        };

        var permissionResponse = await PP.NetSys.RequestToPvpService<ReqCombatActionPermissionPayload, ResCombatActionPermissionPayload>(reqActionPermissionPayload, cts:cts);
        if (permissionResponse.success)
        {
            InputConstraint inputConstraint = null;
            CharacterConstraint characterConstraint = null;
            AbilityConstraint abilityConstraint = null;

            foreach (var netFormat in permissionResponse.constraints)
            {
                ActionConstraintType constraintType = (ActionConstraintType)netFormat.type;

                if (constraintType == ActionConstraintType.Input)
                {
                    inputConstraint = Local.GenerateActionConstraintFromNetFormat(netFormat) as InputConstraint;
                }
                else if (constraintType == ActionConstraintType.Character)
                {
                    characterConstraint = Local.GenerateActionConstraintFromNetFormat(netFormat) as CharacterConstraint;
                }
                else if (constraintType == ActionConstraintType.Ability)
                {
                    abilityConstraint = Local.GenerateActionConstraintFromNetFormat(netFormat) as AbilityConstraint;
                }
            }

            if (!inputConstraint.allow)
            {
                var turnHandled = await HandleForceCombatAction(topCharacter, characterConstraint, abilityConstraint, cts);
                if (!turnHandled)
                {
                    return false;
                }
            }
            else
            {
                var turnHandled = await HandleUserInputCombatAction(topCharacter, characterConstraint, abilityConstraint, cts);
                if (!turnHandled)
                {
                    return false;
                }
            }
        }
        else
        {
            if (cts.IsCancellationRequested)
            {
                return false;
            }

            Logger.Info($"No combat action permission granted : {permissionResponse.message}");

            await UniTask.WaitForSeconds(2.0f);

            topCharacter.AbilitySystem.Tick(1);
            topCharacter.BuffSystem.Tick(1);

            while (true)
            {
                NoAction action = new NoAction()
                {
                    actor_uuid = topCharacter.UUID,
                };

                ReqCombatActionPayload reqActionPayload = new ReqCombatActionPayload()
                {
                    match_id = PP.InGameSys.MatchID,
                    action = action.ToNetCombatAction()
                };

                var resCombatAction = await PP.NetSys.RequestToPvpService<ReqCombatActionPayload, ResCombatActionPayload>(reqActionPayload, cts:cts);
                if (!resCombatAction.success)
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        return false;
                    }

                    Logger.Error($"Failed to send no action: {resCombatAction.message}");
                    continue;
                }

                break;
            }
        }

        // NOTE: undim characters
        dimRenderer.gameObject.SetActive(false);
        foreach (var character in PP.InGameSys.TotalCharacters)
        {
            character.transform.position = new Vector3(character.transform.position.x, character.transform.position.y, 0f);
        }

        return true;
    }

    private async UniTask<bool> HandleForceCombatAction(Hero topCharacter, CharacterConstraint charConst, AbilityConstraint abilityConst, CancellationTokenSource cts)
    {
        topCharacter.AbilitySystem.Tick(1);
        topCharacter.BuffSystem.Tick(1);

        ActivateAbilityAction action = new ActivateAbilityAction()
        {
            actor_uuid = topCharacter.UUID,
            ability_index = abilityConst.available_ability_indices[0],
            target_uuid = charConst.visible_characters[0],
        };

        ReqCombatActionPayload reqActionPayload = new ReqCombatActionPayload()
        {
            match_id = PP.InGameSys.MatchID,
            action = action.ToNetCombatAction()
        };

        var packet = Local.GeneratePacketFromPayload(reqActionPayload);
        var resCombatAction = await PP.NetSys.RequestToPvpService<ReqCombatActionPayload, ResCombatActionPayload>(reqActionPayload, cts: cts);
        if (!resCombatAction.success)
        {
            if (cts.IsCancellationRequested)
            {
                return false;
            }
            Logger.Error($"Failed to send combat action: {resCombatAction.message}");
            return false;
        }

        return true;
    }

    private async UniTask<bool> HandleUserInputCombatAction(Hero topCharacter, CharacterConstraint charConst, AbilityConstraint abilityConst, CancellationTokenSource cts)
    {
        // TODO: apply constraints to UI and character selection

        CharacterAbilitySlot selectedAbilitySlot = null;
        Hero target = null;

        topCharacter.AbilitySystem.Tick(1);
        topCharacter.BuffSystem.Tick(1);

        // NOTE: wait for player to select target
        void OnDoubleClick()
        {
            if (selectedAbilitySlot == null || selectedAbilitySlot.Ability.IsOnCooldown())
            {
                return;
            }

            RaycastHit2D hit = Physics2D.Raycast(PP.UICamera.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            var opponent = hit.collider?.GetComponentInParent<Character>();
            if (opponent && selectedAbilitySlot.Ability.TargetStrategy.CanBeTarget(opponent))
            {
                target = opponent as Hero;
            }
        }

        // NOTE: highlight attacker
        dimRenderer.gameObject.SetActive(true);
        foreach (var character in PP.InGameSys.TotalCharacters)
        {
            if (character == topCharacter)
            {
                character.transform.position = new Vector3(character.transform.position.x, character.transform.position.y, 0f);
            }
            else
            {
                character.transform.position = new Vector3(character.transform.position.x, character.transform.position.y, dimRenderer.transform.position.z + 0.1f);
            }
        }

        var indicator = targetIndicatorPool.GetObject();
        indicator.transform.position = topCharacter.Position;

        while (true)
        {
            // NOTE: show abilities
            pvpUI.SetAbilityInfos(topCharacter.AbilitySystem.Abilities, (slot) => {
                if (selectedAbilitySlot != null)
                {
                    selectedAbilitySlot.SetFocused(false);
                }

                selectedAbilitySlot = slot;
                selectedAbilitySlot.SetFocused(true);

                var targetableLists = selectedAbilitySlot.Ability.TargetStrategy.GetTargetCandidates();
                foreach (var character in PP.InGameSys.TotalCharacters)
                {
                    if (character == topCharacter || targetableLists.Contains(character))
                    {
                        character.transform.position = new Vector3(character.transform.position.x, character.transform.position.y, 0f);
                    }
                    else
                    {
                        character.transform.position = new Vector3(character.transform.position.x, character.transform.position.y, dimRenderer.transform.position.z + 0.1f);
                    }
                }
            });

            pvpUI.SetActiveAbilityInfo(true);

            bool abilityAnimCompleted = false;
            pvpUI.PlayAbilityIconsAnim(() => abilityAnimCompleted = true);
            await UniTask.WaitUntil(() => abilityAnimCompleted);

            PP.InputSys.OnDubleClicked += OnDoubleClick;

            await UniTask.WaitUntil(() => selectedAbilitySlot && target);

            PP.InputSys.OnDubleClicked -= OnDoubleClick;

            pvpUI.SetActiveAbilityInfo(false);

            ActivateAbilityAction action = new ActivateAbilityAction()
            {
                actor_uuid = topCharacter.UUID,
                ability_index = selectedAbilitySlot.Ability.AbilityIndex,
                target_uuid = target.UUID,
            };

            ReqCombatActionPayload reqActionPayload = new ReqCombatActionPayload()
            {
                match_id = PP.InGameSys.MatchID,
                action = action.ToNetCombatAction()
            };

            var packet = Local.GeneratePacketFromPayload(reqActionPayload);

            var resCombatAction = await PP.NetSys.RequestToPvpService<ReqCombatActionPayload, ResCombatActionPayload>(reqActionPayload, cts: cts);
            if (!resCombatAction.success)
            {
                if (cts.IsCancellationRequested)
                {
                    return false;
                }

                Logger.Error($"Failed to send combat action: {resCombatAction.message}");
                continue;
            }

            break;
        }

        targetIndicatorPool.ReleaseObject(indicator);

        return true;
    }

    private async UniTask HandleCombatActionEvent(EventCombatActionPayload actionPayload)
    {
        Logger.Info("Combat action received from server.");

        CombatActionType actionType = (CombatActionType)actionPayload.action.type;

        if (actionType == CombatActionType.NoAction)
        {
            Logger.Info("No action to process.");
        }
        else if (actionType == CombatActionType.ActivateAbility)
        {
            ActivateAbilityAction activateAction = Local.GenerateCombatActionFromNetFormat(actionPayload.action) as ActivateAbilityAction;

            var actionerCharacter = PP.InGameSys.GetCharacterByUUID(activateAction.actor_uuid) as Hero;
            var actionerAbility = actionerCharacter.AbilitySystem.GetAbility(activateAction.ability_index) as CharacterAbility;
            var actionTargetCharacter = PP.InGameSys.GetCharacterByUUID(activateAction.target_uuid) as Hero;

            actionerAbility.ClearNetDatas();
            foreach (var netResult in actionPayload.results)
            {
                var result = Local.GenerateCombatActionResultFromNetFormat(netResult);

                if (result is HitResult hitResult)
                {
                    var hitTargetCharacter = PP.InGameSys.GetCharacterByUUID(hitResult.target_uuid);
                    actionerAbility.SetNetDamages(hitTargetCharacter, hitResult.damages);
                }
                else if (result is BuffAppliedResult buffAppliedResult)
                {
                    var buffTargetCharacter = PP.InGameSys.GetCharacterByUUID(buffAppliedResult.target_uuid);
                    actionerAbility.AddAppliedNetBuff(buffTargetCharacter, buffAppliedResult.buff);
                }
            }

            Logger.Info("Executing combat action...");

            if (actionerAbility.PlayCutscene)
            {
                var cutsceneUI = PP.UISys.OpenPopup<AbilityCutsceneUI>();
                if (PP.InGameSys.IsCurrentTeamSide(actionerCharacter))
                {
                    cutsceneUI.PlayLeftCutscene(actionerCharacter.ID);
                }
                else
                {
                    cutsceneUI.PlayRightCutscene(actionerCharacter.ID);
                }

                await UniTask.WaitForSeconds(2.0f);

                cutsceneUI.CloseThis();
            }

            var activateAbilityCommand = new HeroActivateAbilityCommand(actionerCharacter, activateAction.ability_index, actionTargetCharacter);
            actionerCharacter.AddCommand(activateAbilityCommand);

            await UniTask.WaitUntil(() => activateAbilityCommand.IsCompleted);

            Logger.Info("Combat action processed.");
        }
    }

    private async UniTask<bool> RequestTurnEnd(CancellationTokenSource cts)
    {
        ReqTurnEndPayload reqPayload = new ReqTurnEndPayload()
        {
            match_id = PP.InGameSys.MatchID,
        };

        while (true)
        {
            var turnEndResponse = await PP.NetSys.RequestToPvpService<ReqTurnEndPayload, ResTurnEndPayload>(reqPayload, cts:cts);
            if (!turnEndResponse.success)
            {
                if (cts.IsCancellationRequested)
                {
                    return false;
                }

                Logger.Error($"Failed to end turn: {turnEndResponse.message}");
                await UniTask.Delay(1000);
                continue;
            }

            break;
        }

        Logger.Info("Turn ended successfully.");

        return true;
    }

    private async UniTask MatchEndStateStartAsync(EventMatchEndPayload endPayload)
    {
        runtimeData.isPaused.Value = true;

        PP.NetSys.DisconnectFromPvpService();

        await UniTask.WaitForSeconds(2);

        Logger.Info($"Match ended. Result: {endPayload.result}, Reason: {endPayload.reason}");

        PP.AudioSys.StopBGM();
        PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Hooray));
        PP.AudioSys.PlaySFX(Local.GetSFXName(SFX.Victory));

        var resultUI = PP.UISys.OpenPopup<PvpResultUI>();
        resultUI.SetOnClickClaimButton(() => {
            PP.ScreenEffectSys.FadeOut(1.0f, () => {
                PP.SceneSys.LoadSceneAsync(
                    Local.SCENE_LOBBY_INDEX,
                    null,
                    () =>
                    {
                        floatingTextPool.Cleanup();
                        hpBarPool.Cleanup();
                        targetIndicatorPool.Cleanup();

                        PP.InGameSys.ClearAllCharacters();
                        PP.UISys.CloseAllPopups();
                        PP.UISys.CloseStatic<PvpUI>();
                    }
                );
            });
        });

        await UniTask.CompletedTask;
    }

    Hero SpawnHero(CharacterData characterData, UserHeroData heroData, Transform parent)
    {
        var hero = new Hero.Builder()
            .SetCharacterData(characterData)
            .SetUserHeroData(heroData)
            .SetParent(parent)
            .SetPosition(parent.position)
            .Build();

        var hpBar = hpBarPool.GetObject();

        HpStat hpStat = hero.StatSystem.GetStat<HpStat>();
        hpBar.SetAnchor(PP.UICamera, hero.HpBarAnchor);
        hpBar.SetHp(hero.Health.Value, hpStat.FinalValue);
        hpBar.SetBarrier(hero.Barrier.Value);
        hpBar.SetBuffSystem(hero.BuffSystem);
        hero.Health.OnValueChanged += (health) => { hpBar.SetHp(health, hpStat.FinalValue); };
        hero.Barrier.OnValueChanged += (barrier) => { hpBar.SetBarrier(barrier); };

        hero.OnTakeDamage += (damage) =>
        {
            Vector3 worldPos = damage.Target.FloatingTextPos;

            var floatingText = floatingTextPool.GetObjectAtWorldPosition(PP.UICamera, worldPos);

            floatingText.SetValue(damage.Amount, 0);
            if (damage.IsCritical)
            {
                floatingText.SetTextColor(Color.red);
                floatingText.Play(FloatingTextAnimType.Critical, () => floatingTextPool.ReleaseObject(floatingText));
            }
            else
            {
                floatingText.SetTextColor(Color.white);
                floatingText.Play(FloatingTextAnimType.Normal, () => floatingTextPool.ReleaseObject(floatingText));
            }
        };

        hero.OnTakeHeal += (heal) =>
        {
            Vector3 worldPos = heal.Target.FloatingTextPos;

            var floatingText = floatingTextPool.GetObjectAtWorldPosition(PP.UICamera, worldPos);

            floatingText.SetValue(heal.Amount, 0);
            floatingText.SetTextColor(Color.green);
            floatingText.Play(FloatingTextAnimType.Heal, () => floatingTextPool.ReleaseObject(floatingText));
        };

        return hero;
    }
}