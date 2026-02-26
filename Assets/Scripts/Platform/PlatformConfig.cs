using UnityEngine;

namespace Platform
{
    [CreateAssetMenu(fileName = "PlatformConfig", menuName = "Game/PlatformConfig")]
    public class PlatformConfig : ScriptableObject
    {
        public GameObject platformPrefab;
        public float fixedYStep = 4f;
        public int initialPlatformsAbove = 5;   
    }
}