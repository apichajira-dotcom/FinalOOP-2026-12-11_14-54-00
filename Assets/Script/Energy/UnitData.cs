
using UnityEngine;

[CreateAssetMenu(fileName = "New Unit Data", menuName = "Game/Unit Data")]
public class UnitData : ScriptableObject
{
    [Header("Unit Information")]
    public string unitName;
    public GameObject unitPrefab;

    [Header("Energy")]
    public int energyCost = 3;
}
