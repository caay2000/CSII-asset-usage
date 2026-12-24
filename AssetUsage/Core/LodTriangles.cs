using System;
using System.Collections.Generic;
using System.Linq;

namespace AssetUsage.Core
{
    public sealed class MeshLevels
    {
        public MeshLevels(int state, params int[] levels)
        {
            State = state;
            Levels = levels;
        }

        public int State { get; }

        public IReadOnlyList<int> Levels { get; }
    }

    public static class LodTriangles
    {
        public static List<int> Sum(IReadOnlyList<MeshLevels> meshes)
        {
            var drawable = meshes.Where(m => m.Levels.Count > 0).ToList();
            if (drawable.Count == 0)
            {
                return null;
            }

            int levels = drawable.Max(m => m.Levels.Count);
            var always = drawable.Where(m => m.State == 0).ToList();
            var variants = drawable.Where(m => m.State != 0).GroupBy(m => m.State).ToList();
            return Enumerable.Range(0, levels)
                .Select(level => At(always, level) + variants.Select(v => At(v, level)).DefaultIfEmpty(0).Max())
                .ToList();
        }

        static int At(IEnumerable<MeshLevels> meshes, int level) =>
            meshes.Sum(m => m.Levels[Math.Min(level, m.Levels.Count - 1)]);
    }
}
