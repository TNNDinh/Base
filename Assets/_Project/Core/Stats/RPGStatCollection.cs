using Assets.Scripts._4.CORE.Stats.StatCollections;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BlackFace.Libraries.Modules.InstanceFactory;
using UnityEngine;

/// <summary>
/// The base class used to define a collection of RPGStats.
/// Also used to apply and remove RPGStatModifiers from individual
/// RPGStats.
/// </summary>
public class RPGStatCollection : ICloneable
{
    private Dictionary<RPGStatType, RPGStat> _statDict;

    /// <summary>
    /// Dictionary containing all stats held within the collection
    /// </summary>
    public Dictionary<RPGStatType, RPGStat> StatDict
    {
        get
        {
            if (_statDict == null)
            {
                _statDict = new Dictionary<RPGStatType, RPGStat>();
            }
            return _statDict;
        }
    }

    /// <summary>
    /// Initializes the RPGStats class
    /// </summary>
    private void Awake()
    {
        ConfigureStats();
    }

    public void SetDict(Dictionary<RPGStatType, RPGStat> data)
    {
        _statDict = data;
    }

    /// <summary>
    /// Overridable method used to create and setup the stats contained within
    /// the RPGStats class: StatLinkers, Stat Default Values, Etc.
    /// </summary>
    protected virtual void ConfigureStats() { }

    /// <summary>
	/// Checks if there is a RPGStat with the given type and id
	/// </summary>
    public bool ContainStat(RPGStatType statType)
    {
        return StatDict.ContainsKey(statType);
    }

    /// <summary>
	/// Gets the RPGStat with the given RPGStatTyp and ID
	/// </summary>
    public RPGStat GetStat(RPGStatType statType)
    {
        if (ContainStat(statType))
        {
            return StatDict[statType];
        }
        return null;
    }

    /// <summary>
	/// Gets the RPGStat with the given RPGStatType and ID as type T
	/// </summary>
    public T GetStat<T>(RPGStatType type) where T : RPGStat
    {
        return GetStat(type) as T;
    }

    /// <summary>
    /// Creates a new instance of the stat ands adds it to the StatDict
    /// </summary>
    public T CreateStat<T>(RPGStatType statType) where T : RPGStat
    {
        //var stat = System.Activator.CreateInstance<T>();
        var stat = InstanceFactory.CreateInstance(typeof(T));
        StatDict.Add(statType, (T)stat);
        return (T)stat;
    }

    //public void Tank<T>()
    //{
    //    // Make a NewExpression that calls the ctor with the args we just created
    //    NewExpression newExp = Expression.New(ctor, argsExp);

    //    // Create a lambda with the New expression as body and our param object[] as arg
    //    LambdaExpression lambda = Expression.Lambda(typeof(ObjectActivator), newExp, param);

    //    // Compile it
    //    ObjectActivator compiled = (ObjectActivator)lambda.Compile();
    //}
    public static ObjectActivator CreateCtor(Type type)
    {
        if (type == null)
        {
            throw new NullReferenceException("type");
        }
        ConstructorInfo emptyConstructor = type.GetConstructor(Type.EmptyTypes);
        var dynamicMethod = new DynamicMethod("CreateInstance", type, Type.EmptyTypes, true);
        ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
        ilGenerator.Emit(OpCodes.Nop);
        ilGenerator.Emit(OpCodes.Newobj, emptyConstructor);
        ilGenerator.Emit(OpCodes.Ret);
        return (ObjectActivator)dynamicMethod.CreateDelegate(typeof(ObjectActivator));
    }

    public delegate object ObjectActivator();

    /// <summary>
	/// Creates or Gets a RPGStat of type T. Used within the setup method during initialization.
	/// </summary>
    public T CreateOrGetStat<T>(RPGStatType statType) where T : RPGStat
    {
        T stat = GetStat<T>(statType);
        if (stat == null)
        {
            stat = CreateStat<T>(statType);
        }
        return stat;
    }


    /// <summary>
    /// Adds a Stat Modifier to the Target stat.
    /// </summary>
    public void AddStatModifier(RPGStatType target, RPGStatModifier mod)
    {
        AddStatModifier(target, mod, false);
    }

    public void AddStatModifier(RPGStatType target, List<RPGStatModifier> mod, bool update)
    {
        foreach (var s in mod)
        {
            AddStatModifier(target, s, update);
        }
    }

    /// <summary>
    /// Adds a Stat Modifier to the Target stat and then updates the stat's value.
    /// </summary>
    public void AddStatModifier(RPGStatType target, RPGStatModifier mod, bool update)
    {
        if (ContainStat(target))
        {
            var modStat = GetStat(target) as IStatModifiable;
            if (modStat != null)
            {
                modStat.AddModifier(mod);
                if (update == true)
                {
                    modStat.UpdateModifiers();
                }
            }
            else
            {
                Debug.Log("[RPGStats] Trying to add Stat Modifier to non modifiable stat \"" + target.ToString() + "\"");
            }
        }
        else
        {
            Debug.Log("[RPGStats] Trying to add Stat Modifier to \"" + target.ToString() + "\", but RPGStats does not contain that stat");
        }
    }

    /// <summary>
    /// Removes a Stat Modifier to the Target stat.
    /// </summary>
    public void RemoveStatModifier(RPGStatType target, RPGStatModifier mod)
    {
        RemoveStatModifier(target, mod, false);
    }

    /// <summary>
    /// Removes a Stat Modifier to the Target stat and then updates the stat's value.
    /// </summary>
    public void RemoveStatModifier(RPGStatType target, RPGStatModifier mod, bool update)
    {
        if (ContainStat(target))
        {
            var modStat = GetStat(target) as IStatModifiable;
            if (modStat != null)
            {
                modStat.RemoveModifier(mod);
                if (update == true)
                {
                    modStat.UpdateModifiers();
                }
            }
            else
            {
                Debug.Log("[RPGStats] Trying to remove Stat Modifier from non modifiable stat \"" + target.ToString() + "\"");
            }
        }
        else
        {
            Debug.Log("[RPGStats] Trying to remove Stat Modifier from \"" + target.ToString() + "\", but RPGStatCollection does not contain that stat");
        }
    }

    public List<RPGStatModifier> GetStatModifiers(RPGStatType target) =>
        ((IStatModifiable)GetStat(target)).GetStatModifiers();

    public List<RPGStatModifier> GetStatModifiers<T>(RPGStatType target) =>
        ((IStatModifiable)GetStat(target)).GetStatModifiers<T>();

    /// <summary>
    /// Clears all stat modifiers from all stats in the collection.
    /// </summary>
    public void ClearStatModifiers()
    {
        ClearStatModifiers(false);
    }

    /// <summary>
    /// Clears all stat modifiers from all stats in the collection then updates all the stat's values.
    /// </summary>
    /// <param name="update"></param>
    public void ClearStatModifiers(bool update)
    {
        foreach (var key in StatDict.Keys)
        {
            ClearStatModifier(key, update);
        }
    }

    /// <summary>
    /// Clears all stat modifiers from the target stat.
    /// </summary>
    public void ClearStatModifier(RPGStatType target)
    {
        ClearStatModifier(target, false);
    }

    /// <summary>
    /// Clears all stat modifiers from the target stat then updates the stat's value.
    /// </summary>
    public void ClearStatModifier(RPGStatType target, bool update)
    {
        if (ContainStat(target))
        {
            var modStat = GetStat(target) as IStatModifiable;
            if (modStat != null)
            {
                modStat.ClearModifiers();
                if (update == true)
                {
                    modStat.UpdateModifiers();
                }
            }
            else
            {
                Debug.Log("[RPGStats] Trying to clear Stat Modifiers from non modifiable stat \"" + target.ToString() + "\"");
            }
        }
        else
        {
            Debug.Log("[RPGStats] Trying to clear Stat Modifiers from \"" + target.ToString() + "\", but RPGStatCollection does not contain that stat");
        }
    }

    /// <summary>
    /// Updates all stat modifier's values
    /// </summary>
    public void UpdateStatModifiers()
    {
        foreach (var key in StatDict.Keys)
        {
            UpdateStatModifer(key);
        }
    }

    /// <summary>
    /// Updates the target stat's modifier value
    /// </summary>
    public void UpdateStatModifer(RPGStatType target)
    {
        if (ContainStat(target))
        {
            var modStat = GetStat(target) as IStatModifiable;
            if (modStat != null)
            {
                modStat.UpdateModifiers();
            }
            else
            {
                Debug.Log("[RPGStats] Trying to Update Stat Modifiers for a non modifiable stat \"" + target.ToString() + "\"");
            }
        }
        else
        {
            Debug.Log("[RPGStats] Trying to Update Stat Modifiers for \"" + target.ToString() + "\", but RPGStatCollection does not contain that stat");
        }
    }

    /// <summary>
    /// Scales all stats in the collection to the same target level
    /// </summary>
    public void ScaleStatCollection(int level)
    {
        foreach (var key in StatDict.Keys)
        {
            ScaleStat(key, level);
        }
    }

    /// <summary>
    /// Scales the target stat in the collection to the target level
    /// </summary>
    public void ScaleStat(RPGStatType target, int level)
    {
        if (ContainStat(target))
        {
            var stat = GetStat(target) as IStatScalable;
            if (stat != null)
            {
                stat.ScaleStat(level);
            }
            else
            {
                Debug.Log("[RPGStats] Trying to Scale Stat with a non scalable stat \"" + target.ToString() + "\"");
            }
        }
        else
        {
            Debug.Log("[RPGStats] Trying to Scale Stat for \"" + target.ToString() + "\", but RPGStatCollection does not contain that stat");
        }
    }

    public object Clone()
    {
        var result = this.MemberwiseClone() as RPGStatCollection;
        result._statDict = new Dictionary<RPGStatType, RPGStat>();
        StatManager.InitNewStatCollection(ref result);
        foreach (var rpgStat in _statDict)
        {
            RPGAttribute statInfo = null;
            switch (rpgStat.Key)
            {
                case RPGStatType.Health:
                    statInfo = result.CreateOrGetStat<RPGVital>(rpgStat.Key);
                    statInfo.StatType = rpgStat.Key;
                    statInfo.StatBaseValue = rpgStat.Value.StatBaseValue;
                    ((RPGVital)statInfo).SetCurrentValueToMax();
                    break;
                default:
                    statInfo = result.CreateOrGetStat<RPGAttribute>(rpgStat.Key);
                    statInfo.StatType = rpgStat.Key;
                    statInfo.StatBaseValue = rpgStat.Value.StatBaseValue;
                    break;
            }

            var statMod = GetStatModifiers(rpgStat.Key);
            if (statMod != null)
                result.AddStatModifier(rpgStat.Key, statMod, true);
        }
        return result;
    }
}