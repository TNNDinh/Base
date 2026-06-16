using System;
using UnityEngine;
using System.Collections;


/// <summary>
/// The base class for all other Stats.
/// </summary>
public class RPGStat : ICloneable
{
    /// <summary>
    /// Used by the StatType Property
    /// </summary>
    private RPGStatType _statType;

    /// <summary>
    /// Used by the StatBase Value Property
    /// </summary>
    private float _statBaseValue;

    /// <summary>
    /// The Name of the Stat
    /// </summary>
    public RPGStatType StatType
    {
        get { return _statType; }
        set { _statType = value; }
    }

    /// <summary>
    /// The Total Value of the stat
    /// </summary>
    public virtual float StatValue
    {
        get { return StatBaseValue; }
    }

    /// <summary>
    /// The Base Value of the stat
    /// </summary>
    public virtual float StatBaseValue
    {
        get { return _statBaseValue; }
        set { _statBaseValue = value; }
    }

    /// <summary>
    /// Basic Constructor
    /// </summary>
    public RPGStat()
    {
        this.StatType = RPGStatType.None;
        this.StatBaseValue = 0;
    }

    public virtual object Clone()
    {
        return this.MemberwiseClone();
    }
}
