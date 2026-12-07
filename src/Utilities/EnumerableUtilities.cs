using System.Collections.Generic;
using System.Linq;

namespace MonsterCounty.Utilities
{
    public static class EnumerableUtilities
    {
        public static IEnumerable<T> Iterate<T>(IList<T> items, int startIndex, int step)
        {
            for (int i = startIndex; i >= 0 && i < items.Count; i += step)
                yield return items[i];
        }
        
        public static IEnumerable<T> Iterate<T>(IList<T> items, int step)
        {
            return Iterate(items, step > 0 ? 0 : items.Count-1, step);
        }
    }
}