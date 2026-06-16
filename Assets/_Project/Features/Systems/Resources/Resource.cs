using Assets.Scripts._4.CORE.GameSystems;
using Newtonsoft.Json;

[System.Serializable]
public class Resource
{
    /// <summary>
    /// A type in EnumBase.ResourceType.
    /// </summary>
    [JsonProperty("type")] public EnumBase.ResourceTypes resType;

    /// <summary>
    /// Unique identify of a type.
    /// </summary>
    [JsonProperty("id")] public int resId;

    /// <summary>
    /// Number of resource.
    /// </summary>
    [JsonProperty("number")] public long resNumber;


    public float[] customValue;

    public virtual Resource Clone()
    {
        return (Resource)this.MemberwiseClone();
    }

    public Resource()
    {
    }

    public Resource(EnumBase.ResourceTypes resType, int resId, long resNumber)
    {
        this.resType = resType;
        this.resId = resId;
        this.resNumber = resNumber;
    }

    public string GetName() => resType.ToString().ToLower() + "_" + resId;
}