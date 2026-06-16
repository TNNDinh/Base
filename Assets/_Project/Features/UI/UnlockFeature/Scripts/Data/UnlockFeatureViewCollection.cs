using System.Linq;
using Assets.Scripts._4.CORE.GameSystems;
using UnityEngine;

[CreateAssetMenu(fileName = "UnlockFeatureViewCollection", menuName = "ScriptableObjects/UnlockFeatureViewCollection",
    order = 2)]
public class UnlockFeatureViewCollection : ScriptableObject
{
    public UnlockFeatureViewModel[] dataGroups;

    public UnlockFeatureViewModel GetConfigByType(EnumBase.Features feature)
    {
        return dataGroups.FirstOrDefault(x => x.feature == feature);
    }
}