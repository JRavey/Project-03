using UnityEngine;

[CreateAssetMenu(fileName = "BallData_", menuName = "BallData")]
public class BallsData : ScriptableObject
{
    [field: SerializeField] public Sprite Visuals { get; private set; }
    [field: SerializeField] public string Name { get; private set; } = "default";
    [field: SerializeField] public float Damage { get; private set; } = 3;
    [field: SerializeField] public float Health { get; private set; } = 3;
    [field: SerializeField] public PhysicsMaterial2D PhysicsMaterial { get; private set; }
    [field: SerializeField] public AudioClip HitSFX;
    [field: SerializeField] public AudioClip DestorySFX;
}