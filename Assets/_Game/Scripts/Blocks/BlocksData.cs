using UnityEngine;

[CreateAssetMenu(fileName = "BlockData_", menuName = "BlockData")]
public class BlocksData : ScriptableObject
{
    [field: SerializeField] public float Health { get; private set; } = 3;
}
