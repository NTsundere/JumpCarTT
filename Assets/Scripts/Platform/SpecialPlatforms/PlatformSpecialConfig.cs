using UnityEngine;

namespace Platform
{
    [CreateAssetMenu(fileName = "PlatformSpecialConfig", menuName = "Game/PlatformSpecialConfig")]
    public class PlatformSpecialConfig : ScriptableObject
    {
        [System.Serializable]
        public struct SpecialEntry
        {
            public int number;
            public SpecialType type;
            public Color color;
            public string displayText;
        }

        public SpecialEntry[] specialEntries;
        public Color normalColor = Color.white;
        public Color passedColor = Color.gray; 
    }
}