using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CombatReadinessSystem
{
    List<Character> characters = new();

    List<CombatReadiness> combatReadinessListA = new();
    List<CombatReadiness> combatReadinessListB = new();
    List<CombatReadiness> combatReadinessList = new();

    public IReadOnlyList<CombatReadiness> CombatReadinessList => combatReadinessList;

    public void Init(List<Character> characterList)
    {
        characters = characterList;
    }

    public void Start()
    {
        combatReadinessListA.Clear();
        combatReadinessListB.Clear();

        for (int i = 0; i < characters.Count; i++)
        {
            CombatReadiness cr = new CombatReadiness()
            {
                Character = characters[i],
                Value = UnityEngine.Random.Range(0, 0.05f)
            };

            combatReadinessListA.Add(cr);

            Helper.SortAtLast(combatReadinessListA, CombatReadiness.Comparision);
        }

        combatReadinessList = combatReadinessListA;
    }

    public void Update()
    {
        List<CombatReadiness> newList = combatReadinessList == combatReadinessListA ? combatReadinessListB : combatReadinessListA;
        newList.Clear();

        for (int i = 0; i < combatReadinessList.Count; i++)
        {
            var cr = combatReadinessList[i];

            if (!cr.Character.IsAlive.Value)
            {
                cr.Value = 0f;
                newList.Add(cr);
            }
            else
            {
                var speedStat = cr.Character.StatSystem.GetStat<SpeedStat>();

                cr.Value += speedStat.FinalValue / 100f;
                newList.Add(cr);
            }

            Helper.SortAtLast(newList, CombatReadiness.Comparision);
        }

        combatReadinessList = newList;
    }

    public bool HasCombatReady()
    {
        return combatReadinessList.Count > 0 && combatReadinessList.Last().Value >= 1.0f;
    }

    public CombatReadiness GetTopCombatReadiness()
    {
        return combatReadinessList.Last();
    }

    public void ResetTopCombatReadiness()
    {
        combatReadinessList.Last().Value = 0f;
    }
}

public class PingPongInGameSystem : AppSystem
{
    List<Character> aSideCharacters = new();
    List<Character> bSideCharacters = new();
    List<Character> totalCharacters = new();

    Dictionary<Character, TeamSide> characterTeams = new();

    CombatReadinessSystem combatReadinessSystem = new();

    public int MatchID { get; set; }
    public TeamSide CurrentTeamSide { get; set; }
    public ulong OpponentUUID { get; set; }
    public TeamSide OpponentTeamSide => CurrentTeamSide == TeamSide.A ? TeamSide.B : TeamSide.A;
    public IReadOnlyList<Character> ASideCharacters => aSideCharacters;
    public IReadOnlyList<Character> BSideCharacters => bSideCharacters;
    public IReadOnlyList<Character> CurrentSideCharacters => CurrentTeamSide == TeamSide.A ? aSideCharacters : bSideCharacters;
    public IReadOnlyList<Character> OpponentSideCharacters => CurrentTeamSide == TeamSide.A ? bSideCharacters : aSideCharacters;
    public IReadOnlyList<Character> TotalCharacters => totalCharacters;
    public CombatReadinessSystem CombatReadinessSys => combatReadinessSystem;

    public Transform CenterAnchor { get; set; }

    override public void OnAttach(AppManager appManager)
    {
        base.OnAttach(appManager);

        combatReadinessSystem.Init(totalCharacters);
    }

    public void RegisterCharacter(Character character, TeamSide teamSide)
    {
        if (teamSide == TeamSide.A)
        {
            aSideCharacters.Add(character);
        }
        else if (teamSide == TeamSide.B)
        {
            bSideCharacters.Add(character);
        }

        characterTeams[character] = teamSide;
        totalCharacters.Add(character);
    }

    public void UnregisterCharacter(Character character)
    {
        if (characterTeams.TryGetValue(character, out var teamSide))
        {
            if (teamSide == TeamSide.A)
            {
                aSideCharacters.Remove(character);
            }
            else if (teamSide == TeamSide.B)
            {
                bSideCharacters.Remove(character);
            }

            characterTeams.Remove(character);
            totalCharacters.Remove(character);
        }
    }

    public Character GetCharacterByUUID(ulong uuid)
    {
        return totalCharacters.Find(c => c.UUID == uuid);
    }

    public IReadOnlyList<Character> GetOpponents(Character character)
    {
        if (characterTeams.TryGetValue(character, out var teamSide))
        {
            if (teamSide == TeamSide.A)
            {
                return bSideCharacters;
            }
            else if (teamSide == TeamSide.B)
            {
                return aSideCharacters;
            }
        }

        return new List<Character>();
    }

    public void EachAllies(Character character, Action<Character> action)
    {
        if (characterTeams.TryGetValue(character, out var teamSide))
        {
            if (teamSide == TeamSide.A)
            {
                foreach (var ally in aSideCharacters)
                {
                    action(ally);
                }
            }
            else if (teamSide == TeamSide.B)
            {
                foreach (var ally in bSideCharacters)
                {
                    action(ally);
                }
            }
        }
    }

    public void EachOpponents(Character character, Action<Character> action)
    {
        if (characterTeams.TryGetValue(character, out var teamSide))
        {
            if (teamSide == TeamSide.A)
            {
                foreach (var opponent in bSideCharacters)
                {
                    action(opponent);
                }
            }
            else if (teamSide == TeamSide.B)
            {
                foreach (var opponent in aSideCharacters)
                {
                    action(opponent);
                }
            }
        }
    }

    public bool IsAlly(Character characterA, Character characterB)
    {
        if (characterTeams.TryGetValue(characterA, out var teamSideA) && characterTeams.TryGetValue(characterB, out var teamSideB))
        {
            return teamSideA == teamSideB;
        }

        return false;
    }

    public bool IsCurrentTeamSide(Character character)
    {
        if (characterTeams.TryGetValue(character, out var teamSide))
        {
            return teamSide == CurrentTeamSide;
        }
        return false;
    }

    public TeamSide GetTeamSide(Character character)
    {
        if (characterTeams.TryGetValue(character, out var teamSide))
        {
            return teamSide;
        }

        throw new Exception("Character is not registered in any team.");
    }

    public void ClearAllCharacters()
    {
        aSideCharacters.Clear();
        bSideCharacters.Clear();
        totalCharacters.Clear();
        characterTeams.Clear();
    }

    public void ClearLeftSide()
    {
        for (int i = aSideCharacters.Count - 1; i >= 0; i--)
        {
            var character = aSideCharacters[i];
            characterTeams.Remove(character);
            totalCharacters.Remove(character);
        }

        aSideCharacters.Clear();
    }

    public void ClearRightSide()
    {
        for (int i = bSideCharacters.Count - 1; i >= 0; i--)
        {
            var character = bSideCharacters[i];
            characterTeams.Remove(character);
            totalCharacters.Remove(character);
        }

        bSideCharacters.Clear();
    }
}

