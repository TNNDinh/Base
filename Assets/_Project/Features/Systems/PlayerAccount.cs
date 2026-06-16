using System;
using Assets.Scripts._4.CORE.GameSystems;

[Serializable]
public class PlayerAccountData
{
    public string AccountId;
    public string Email;
    public bool IsLocked;
}

public class PlayerAccount : DataPlayerBaseGeneric<PlayerAccountData>
{
    public string AccountId => dataBase?.AccountId ?? string.Empty;
    public string Email => dataBase?.Email ?? string.Empty;
}
