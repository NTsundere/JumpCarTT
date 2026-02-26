using UnityEngine;

[CreateAssetMenu(fileName = "EnemyCarConfig", menuName = "Game/EnemyCarConfig")]
public class EnemyCarConfig : ScriptableObject
{
    public GameObject carPrefab;
    [Range(0f, 1f)] public float spawnChance = 0.3f;  
    public float yOffsetAbovePlatform = 1.5f;  
    public float horizontalSpread = 2f;
}