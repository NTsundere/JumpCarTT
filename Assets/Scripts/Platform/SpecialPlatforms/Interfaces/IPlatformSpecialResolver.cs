using UnityEngine;

namespace Platform
{
    public interface IPlatformSpecialResolver
    {
        SpecialType GetSpecialType(int number);
        Color GetBaseColor(int number);
        string GetSpecialText(int number);
        Color GetPassedColor();
    }
}