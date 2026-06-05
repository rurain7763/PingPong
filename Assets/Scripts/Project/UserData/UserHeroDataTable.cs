using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class UserHeroDataTable : UserDataTable
{
    private List<UserHeroData> heroDatas = new();

    public UserHeroData GetUserHeroData(uint heroID)
    {
        return heroDatas.Find(hero => hero.ID == heroID);
    }

    public bool TryGetUserHeroData(uint heroID, out UserHeroData userHeroData)
    {
        userHeroData = GetUserHeroData(heroID);
        return userHeroData != null;
    }

    public override void Clear()
    {
        heroDatas.Clear();
    }

    public override async Task UpdateAsync()
    {
        ReqUserHeroDatasPayload reqPayload = new()
        {
            uuid = UUID,
        };

        var response = await PP.NetSys.RequestToMainService<ReqUserHeroDatasPayload, ResUserHeroDatasPayload>(reqPayload);
        if (response.success)
        {
            heroDatas.Clear();
            for (int i = 0; i < response.hero_datas.Count; i++)
            {
                var netHeroData = response.hero_datas[i];

                var heroData = new UserHeroData()
                {
                    ID = netHeroData.character_id,
                    Level = netHeroData.level,
                    Exp = netHeroData.exp,
                    Stars = netHeroData.stars,
                };

                heroDatas.Add(heroData);
            }
        }
    }
}