using System.Collections.Generic;

namespace Rogue.Overworld.Lighting
{
    public static class OverworldLightRegistry
    {
        private static readonly List<OverworldLightSource> SourcesList = new List<OverworldLightSource>();

        public static IReadOnlyList<OverworldLightSource> Sources => SourcesList;

        public static void Register(OverworldLightSource source)
        {
            if (source == null || SourcesList.Contains(source))
                return;

            SourcesList.Add(source);
        }

        public static void Unregister(OverworldLightSource source)
        {
            if (source == null)
                return;

            SourcesList.Remove(source);
        }
    }
}
