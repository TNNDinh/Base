using Sirenix.OdinInspector;

public enum StatModType
{
    Flat = 0,
    PercentAdd = 1,
    PercentMult = 2,
}

[System.Serializable]
public class StatModifier
{
    public float Value;
    
    public readonly StatModType Type;
    public readonly int Order;
    [ShowInInspector]
    public object Source;

    public int id;


    public void SetValue(float value)
    {
        Value = value;
    }

    public StatModifier(float value, StatModType type, int order, object source)
    {
        Value = value;
        Type = type;
        Order = order;
        Source = source;
    }
    
    public StatModifier(float value, StatModType type, object source) : this(value, type, (int) type, source)
    {
    }
}