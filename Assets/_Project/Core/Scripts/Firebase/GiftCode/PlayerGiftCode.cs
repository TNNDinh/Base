using System;
using System.Collections.Generic;
using static PlayerGiftCode;

public class PlayerGiftCode : DataPlayerBaseGeneric<PlayerGiftCodeData>
{
    public PlayerGiftCode()
    {
        //type = DataPlayerType.PlayerGiftCode;
    }

    public bool IsClaimedGiftCode(string code)
    {
        return dataBase.claimedGiftCode.Contains(code);
    }

    public void ClaimGiftCode(string code)
    {
        dataBase.claimedGiftCode.Add(code);
        Save();
    }

    [Serializable]
    public class PlayerGiftCodeData
    {
        public List<string> claimedGiftCode = new List<string>();
    }
}