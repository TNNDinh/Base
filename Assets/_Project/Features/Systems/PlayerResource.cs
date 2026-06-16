using System;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.GameSystems;
using UnityEngine;

[Serializable]
public class PlayerResourceData
{
    public List<Resource> Items = new();
    public long LastTimeRestoreEnergy;
}

public class PlayerResource : DataPlayerBaseGeneric<PlayerResourceData>
{
    public class PlayerDataStorage
    {
        public long EndTimeInfinityEnergy;
    }

    private static readonly PlayerDataStorage _playerData = new();
    public static PlayerDataStorage PlayerData => _playerData;

    public static long DelaySecondToRestoreEnergy => 300;

    #region Instance Methods

    public void AddCurrency(EnumBase.MoneyTypes moneyType, long amount, bool updateResource = true, bool isRunAnimation = false) { }

    #endregion

    #region Static Methods

    public static long GetCurrencyValue(EnumBase.MoneyTypes moneyType) => 0;

    public static Sprite GetCurrencyImage(EnumBase.MoneyTypes moneyType) => null;

    public static Sprite GetCurrencyImage(int resId) => null;

    public static Sprite GetResImage(Resource resource) => null;

    public static Sprite GetSkillImage(int id) => null;

    public static Sprite GetPassiveImage(int id) => null;

    public static Sprite GetPackageImage(int id) => null;

    public static long GetResNumber(int resId) => 0;

    public static long GetMoneyQuantity(EnumBase.MoneyTypes moneyType) => 0;

    public static bool IsEnough(EnumBase.MoneyTypes moneyType, long amount) => true;

    public static bool IsEnough(Resource resource) => true;

    public static bool IsEnough(List<Resource> resources) => true;

    public static void RemoveResource(Resource resource, Action successAction = null, string source = "", string sourceId = "", string placement = "", bool notifyResourceUi = true) { }

    public static void RemoveResource(List<Resource> resources, string source = "", string sourceId = "", string placement = "", bool notifyResourceUi = true) { }

    public static void RemoveCurrency(EnumBase.MoneyTypes moneyType, long amount, string source = "", string sourceId = "", string placement = "", bool notifyResourceUi = true) { }

    public static EnumBase.ItemTypes GetItemTypeById(int id) => EnumBase.ItemTypes.None;

    public static bool IsMaxEnergy() => false;

    public static bool IsInfinityEnergy() => false;

    public static long GetLimitEnergy() => 100;

    public static float GetTimeRestoreEnergy() => 300f;

    public static string GetItemName(Resource resource) => string.Empty;

    public static void ResetRuntimeState() { }

    #endregion
}
