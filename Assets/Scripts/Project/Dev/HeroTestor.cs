using System;
using System.Collections;
using UnityEngine;

public class HeroTestor : MonoBehaviour
{
    [Reference("Background")] public SpriteRenderer backgroundRenderer;
    [Reference("Dim")] public SpriteRenderer dimRenderer;

    [SerializeField] public FloatingTextPool floatingTextPool;
    [SerializeField] public HpBarPool hpBarPool;
    [SerializeField] public TargetIndicatorPool targetIndicatorPool;

    public uint mainHeroId;
    public Transform mainHeroSpawnAnchor;

    public Transform[] enemySpawnAnchor;

    Hero mainHero;
    Hero[] enemies;

    PvpUI pvpUI;

    async void Start()
    {
        var connected = await PP.NetSys.ConnectToMainService();
        if (!connected)
        {
            Logger.Error("Failed to connect to main service.");
            return;
        }

        PP.UserDataSys.SetCurrentUser(0);

        await PP.AppDataSys.UpdateTablesAsync(
            typeof(CharacterDataTable)
        );

        floatingTextPool.ParentTransform = PP.InGameUIScreenTrans;
        floatingTextPool.Initialize();

        hpBarPool.ParentTransform = PP.InGameUIScreenTrans;
        hpBarPool.Initialize();

        targetIndicatorPool.ParentTransform = PP.InGameUIWorldTrans;
        targetIndicatorPool.Initialize();

        SpawnMainHero();

        enemies = new Hero[enemySpawnAnchor.Length];
        for (int i = 0; i < enemySpawnAnchor.Length; i++)
        {
            enemies[i] = SpawnRandomEnemyHero(enemySpawnAnchor[i]);
        }

        pvpUI = PP.UISys.OpenStatic<PvpUI>();

        StartCoroutine(SimulateTestCo());
    }

    void SpawnMainHero()
    {
        var characterData = PP.AppDataSys.GetTable<CharacterDataTable>().GetCharacterData(mainHeroId);
        mainHero = new Hero.Builder()
            .SetCharacterData(characterData)
            .SetParent(mainHeroSpawnAnchor.parent)
            .SetPosition(mainHeroSpawnAnchor.position)
            .Build();

        var hpBar = hpBarPool.GetObject();

        HpStat hpStat = mainHero.StatSystem.GetStat<HpStat>();
        hpBar.SetAnchor(PP.UICamera, mainHero.HpBarAnchor);
        hpBar.SetHp(mainHero.Health.Value, hpStat.FinalValue);
        mainHero.Health.OnValueChanged += (health) => { hpBar.SetHp(health, hpStat.FinalValue); };

        mainHero.OnTakeDamage += (damage) =>
        {
            Vector3 worldPos = damage.Target.FloatingTextPos;

            var damageText = floatingTextPool.GetObjectAtWorldPosition(PP.UICamera, worldPos);

            damageText.SetValue(damage.Amount, 0);
            if (damage.IsCritical)
            {
                damageText.SetTextColor(Color.red);
                damageText.Play(FloatingTextAnimType.Critical, () => floatingTextPool.ReleaseObject(damageText));
            }
            else
            {
                damageText.SetTextColor(Color.white);
                damageText.Play(FloatingTextAnimType.Normal, () => floatingTextPool.ReleaseObject(damageText));
            }
        };

        mainHero.OnTakeHeal += (heal) =>
        {
            Vector3 worldPos = heal.Target.FloatingTextPos;

            var damageText = floatingTextPool.GetObjectAtWorldPosition(PP.UICamera, worldPos);

            damageText.SetValue(heal.Amount, 0);
            damageText.SetTextColor(Color.green);
            damageText.Play(FloatingTextAnimType.Heal, () => floatingTextPool.ReleaseObject(damageText));
        };

        PP.InGameSys.RegisterCharacter(mainHero, TeamSide.A);
    }

    Hero SpawnRandomEnemyHero(Transform anchor)
    {
        uint randomEnemyId = (uint)UnityEngine.Random.Range(0, 8);

        var characterData = PP.AppDataSys.GetTable<CharacterDataTable>().GetCharacterData(randomEnemyId);
        var enemyHero = new Hero.Builder()
            .SetCharacterData(characterData)
            .SetParent(anchor.parent)
            .SetPosition(anchor.position)
            .Build();

        enemyHero.Look(mainHero.transform.position);

        var hpBar = hpBarPool.GetObject();

        HpStat hpStat = enemyHero.StatSystem.GetStat<HpStat>();
        hpBar.SetAnchor(PP.UICamera, enemyHero.HpBarAnchor);
        hpBar.SetHp(enemyHero.Health.Value, hpStat.FinalValue);
        enemyHero.Health.OnValueChanged += (health) => { hpBar.SetHp(health, hpStat.FinalValue); };

        enemyHero.OnTakeDamage += (damage) =>
        {
            Vector3 worldPos = damage.Target.FloatingTextPos;

            var damageText = floatingTextPool.GetObjectAtWorldPosition(PP.UICamera, worldPos);

            damageText.SetValue(damage.Amount, 0);
            if (damage.IsCritical)
            {
                damageText.SetTextColor(Color.red);
                damageText.Play(FloatingTextAnimType.Critical, () => floatingTextPool.ReleaseObject(damageText));
            }
            else
            {
                damageText.SetTextColor(Color.white);
                damageText.Play(FloatingTextAnimType.Normal, () => floatingTextPool.ReleaseObject(damageText));
            }
        };

        enemyHero.OnTakeHeal += (heal) =>
        {
            Vector3 worldPos = heal.Target.FloatingTextPos;

            var damageText = floatingTextPool.GetObjectAtWorldPosition(PP.UICamera, worldPos);

            damageText.SetValue(heal.Amount, 0);
            damageText.SetTextColor(Color.green);
            damageText.Play(FloatingTextAnimType.Heal, () => floatingTextPool.ReleaseObject(damageText));
        };

        PP.InGameSys.RegisterCharacter(enemyHero, TeamSide.B);

        return enemyHero;
    }

    IEnumerator SimulateTestCo()
    {
        CharacterAbilitySlot selectedAbilitySlot = null;

        var combatReadinessSys = PP.InGameSys.CombatReadinessSys;

        combatReadinessSys.Start();

        pvpUI.SetActiveCombatReadinessSlider(true);
        pvpUI.SetCombatReadinessList(combatReadinessSys.CombatReadinessList);

        dimRenderer.gameObject.SetActive(false);

        while (true)
        {
            while (combatReadinessSys.HasCombatReady() == false)
            {
                combatReadinessSys.Update();
                yield return new WaitForSeconds(0.02f);
            }

            var topCombatReadiness = combatReadinessSys.GetTopCombatReadiness();

            var attacker = topCombatReadiness.Character as Hero;
            TeamSide teamSide = PP.InGameSys.GetTeamSide(attacker);

            TargetIndicator indicator = null;
            Command command = null;

            if (teamSide == TeamSide.A)
            {
                indicator = targetIndicatorPool.GetObject();
                indicator.transform.position = attacker.Position;

                dimRenderer.gameObject.SetActive(true);

                pvpUI.SetAbilityInfos(attacker.AbilitySystem.Abilities, (slot) => {
                    if (selectedAbilitySlot != null)
                    {
                        selectedAbilitySlot.SetFocused(false);
                    }

                    selectedAbilitySlot = slot;
                    selectedAbilitySlot.SetFocused(true);
                });

                pvpUI.SetActiveAbilityInfo(true);

                bool abilityAnimCompleted = false;
                pvpUI.PlayAbilityIconsAnim(() => abilityAnimCompleted = true);
                yield return new WaitUntil(() => abilityAnimCompleted && selectedAbilitySlot != null);

                while (command == null)
                {
                    Hero target = null;

                    Action doubleClickHandler = () =>
                    {
                        RaycastHit2D hit = Physics2D.Raycast(PP.UICamera.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
                        if (hit.collider)
                        {
                            var opponent = hit.collider.GetComponentInParent<Character>();
                            if (opponent == null)
                            {
                                return;
                            }

                            if (!selectedAbilitySlot.Ability.TargetStrategy.CanBeTarget(opponent))
                            {
                                return;
                            }

                            target = opponent as Hero;
                        }
                    };

                    PP.InputSys.OnDubleClicked += doubleClickHandler;

                    yield return new WaitUntil(() => target != null);

                    PP.InputSys.OnDubleClicked -= doubleClickHandler;

                    command = new HeroActivateAbilityCommand(attacker, selectedAbilitySlot.Ability.AbilityIndex, target);
                    yield return null;
                }
            }
            else
            {
                pvpUI.SetActiveAbilityInfo(false);

                command = new HeroActivateAbilityCommand(attacker, 0, mainHero);
            }

            attacker.AddCommand(command);

            yield return new WaitUntil(() => command.IsCompleted);

            bool leftSideAllDead = true;
            bool rightSideAllDead = true;

            foreach (var character in PP.InGameSys.ASideCharacters)
            {
                if (character.IsAlive.Value)
                {
                    leftSideAllDead = false;
                    break;
                }
            }

            foreach (var character in PP.InGameSys.BSideCharacters)
            {
                if (character.IsAlive.Value)
                {
                    rightSideAllDead = false;
                    break;
                }
            }

            if (leftSideAllDead && !rightSideAllDead)
            {
                Logger.Info("Left side is defeated!");
                break;
            }
            else if (rightSideAllDead && !leftSideAllDead)
            {
                Logger.Info("Right side is defeated!");
                break;
            }
            else if (leftSideAllDead && rightSideAllDead)
            {
                Logger.Info("Draw!");
                break;
            }

            Heal heal = new Heal()
            {
                Source = mainHero,
                Target = mainHero,
                Amount = 10,
            };

            mainHero.TakeHeal(heal);

            yield return new WaitForSeconds(1f);

            if (indicator != null)
            {
                targetIndicatorPool.ReleaseObject(indicator);
            }

            dimRenderer.gameObject.SetActive(false);

            combatReadinessSys.ResetTopCombatReadiness();
        }
    }
}
