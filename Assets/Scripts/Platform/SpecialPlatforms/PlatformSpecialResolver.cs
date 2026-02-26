using System.Collections.Generic;
using UnityEngine;

namespace Platform
{
    public class PlatformSpecialResolver : IPlatformSpecialResolver
    {
        private readonly PlatformSpecialConfig _config;
        private readonly Dictionary<int, PlatformSpecialConfig.SpecialEntry> _lookup;

        public PlatformSpecialResolver(PlatformSpecialConfig config)
        {
            _config = config;
            _lookup = new Dictionary<int, PlatformSpecialConfig.SpecialEntry>();
            foreach (var entry in config.specialEntries)
            {
                _lookup[entry.number] = entry;
            }
        }

        public SpecialType GetSpecialType(int number) => _lookup.TryGetValue(number, out var entry) ? entry.type : SpecialType.Normal;

        public Color GetBaseColor(int number) => _lookup.TryGetValue(number, out var entry) ? entry.color : _config.normalColor;

        public string GetSpecialText(int number) => _lookup.TryGetValue(number, out var entry) ? entry.displayText : string.Empty;

        public Color GetPassedColor() => _config.passedColor;
    }
}