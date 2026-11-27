using System;
using Godot;
using Godot.Collections;

namespace MonsterCounty.Utilities
{
    public static class ArrayUtilities
    {
        public static int IndexOf<[MustBeVariant] T>(Array<T> array, Predicate<T> condition)
        {
            for (int i = 0; i < array.Count; i++)
            {
                if (condition(array[i])) return i;
            }
            return -1;
        }
    }
}