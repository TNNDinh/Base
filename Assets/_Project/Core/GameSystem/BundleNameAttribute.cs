using System;

/// <summary>
/// Khai báo bundle chứa prefab screen của feature này.
/// Dùng khi bundle name khác với featureType.ToString().ToLower().
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public class BundleNameAttribute : Attribute
{
    public string Name { get; }
    public BundleNameAttribute(string name) => Name = name;
}
