using UnityEngine;

[CreateAssetMenu(fileName = "CarConfig", menuName = "Game/CarConfig")]
public class CarConfig : ScriptableObject
{
    public float playerCarSpeed = 20f;
    public float enemyCarSpeed = 7f;
}