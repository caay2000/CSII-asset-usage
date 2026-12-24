using System;
using System.Collections.Generic;
using System.Linq;

namespace AssetUsage.Core
{
    public static class LodTriangles
    {
        public static List<int> Sum(IReadOnlyList<IReadOnlyList<int>> meshes)
        {
            int levels = meshes.Count == 0 ? 0 : meshes.Max(m => m.Count);
            if (levels == 0)
            {
                return null;
            }

            return Enumerable.Range(0, levels)
                .Select(level => meshes.Where(m => m.Count > 0).Sum(m => m[Math.Min(level, m.Count - 1)]))
                .ToList();
        }
    }
}
