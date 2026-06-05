using System;
using UnityEngine;

public class Hero : Character
{
    public AbilitySystem AbilitySystem;

    public CommandQueue CommandQueue = new();
    public StateMachine StateMachine = new();

    void Awake()
    {
        BuffSystem.Init(this);
        AbilitySystem.Init(this);
    }

    void Start()
    {
        StateMachine.AddState<HeroIdleState>(this);
        StateMachine.AddState<HeroRunState>(this);
        StateMachine.AddState<HeroJumpState>(this);
        StateMachine.AddState<HeroSuperJumpState>(this);
        StateMachine.AddState<HeroHitState>(this);
        StateMachine.AddState<HeroStunState>(this);
        StateMachine.AddState<HeroLoseState>(this);
        StateMachine.AddState<HeroAbilityState>();
        StateMachine.AddTransition<HeroStunState, HeroIdleState>(() => !IsStunned.Value);
        StateMachine.AddGlobalTransition<HeroLoseState>(() => !IsAlive.Value, 0);
        StateMachine.AddGlobalTransition<HeroStunState>(() => IsAlive.Value && IsStunned.Value, 1);
        StateMachine.SetAsEntryState<HeroIdleState>();

        StateMachine.Start();
    }

    void Update()
    {
        if (IsAlive.Value)
        {
            while (CommandQueue.HasCommand())
            {
                var command = CommandQueue.Peek();

                if (!command.IsExcuted)
                {
                    CommandQueue.ExecutePeek();
                }

                if (!command.IsCompleted)
                {
                    break;
                }
            
                CommandQueue.Dequeue();
            }
        }

        StateMachine.Update();
    }

    public bool HasCommand()
    {
        return CommandQueue.HasCommand();
    }

    public void AddCommand(Command command)
    {
        CommandQueue.Enqueue(command);
    }

    public void MoveTo(Vector3 position)
    {
        var state = StateMachine.GetState<HeroRunState>();
        state.SetTarget(position);
        state.SetNextState(typeof(HeroIdleState));

        StateMachine.ChangeState<HeroRunState>();
    }

    public void JumpTo(Vector3 position)
    {
        var state = StateMachine.GetState<HeroJumpState>();
        state.SetTarget(position);
        StateMachine.ChangeState<HeroJumpState>();
    }

    public void SuperJumpTo(Vector3 position)
    {
        var state = StateMachine.GetState<HeroSuperJumpState>();
        state.SetTarget(position);
        StateMachine.ChangeState<HeroSuperJumpState>();
    }

    public void ActivateAbility(int index, Character target, Action onComplate = null)
    {
        AbilitySystem.Activate(index, target, onComplate);
    }

    public class Builder
    {
        CharacterData characterData;
        UserHeroData userHeroData;

        Transform parent;
        Vector3 position;

        public Builder SetCharacterData(CharacterData characterData)
        {
            this.characterData = characterData;
            return this;
        }

        public Builder SetUserHeroData(UserHeroData userHeroData)
        {
            this.userHeroData = userHeroData;
            return this;
        }

        public Builder SetParent(Transform parent)
        {
            this.parent = parent;
            return this;
        }

        public Builder SetPosition(Vector3 position)
        {
            this.position = position;
            return this;
        }

        public Hero Build()
        {
            if (!PP.ResourcesSys.TryGetPrefab(Local.GetCharacterPrefabName(characterData.ID), out GameObject prefab))
            {
                Logger.Warn($"Failed to load character prefab: {Local.GetCharacterPrefabName(characterData.ID)}");
                return null;
            }

            var heroObj = Instantiate(prefab, parent);

            var hero = heroObj.GetComponent<Hero>();

            Stat stat = hero.StatSystem.AddStat<HpStat>();
            stat.BaseValue = characterData.Hp;

            stat = hero.StatSystem.AddStat<StrStat>();
            stat.BaseValue = characterData.Strength;

            stat = hero.StatSystem.AddStat<DefStat>();
            stat.BaseValue = characterData.Defense;

            stat = hero.StatSystem.AddStat<CriticalRateStat>();
            stat.BaseValue = characterData.CriticalRate;

            stat = hero.StatSystem.AddStat<CriticalDamageStat>();
            stat.BaseValue = characterData.CriticalDamage;

            stat = hero.StatSystem.AddStat<SpeedStat>();
            stat.BaseValue = characterData.Speed;

            if (userHeroData != null)
            {
                foreach (var serialNumber in userHeroData.EquippedEquipmentSerialNumbers)
                {
                    if (serialNumber.IsValid())
                    {
                        var inventoryDataTable = PP.UserDataSys.GetTable<UserInventoryDataTable>();
                        if (inventoryDataTable.TryGetEquipmentBySerialNumber(serialNumber, out var equipment))
                        {
                            equipment.Equip(hero.StatSystem);
                        }
                    }
                }
            }

            hero.Health.Value = hero.StatSystem.GetStat<HpStat>().FinalValue;
            hero.MoveSpeed.Value = 5.0f;
            hero.Position = position;

            return hero;
        }
    }
}

