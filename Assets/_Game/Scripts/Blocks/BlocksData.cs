using UnityEngine;

[CreateAssetMenu(fileName = "BlockData_", menuName = "BlockData")]
public class BlocksData : ScriptableObject
{
    [field: SerializeField] public float Health { get; private set; } = 3;
    [field: SerializeField] public float Points { get; private set; } = 100;
    [field: SerializeField] public AudioClip BreakSFX { get; private set; }
    [field: SerializeField] public ParticleSystem BreakFX { get; private set; }
}
