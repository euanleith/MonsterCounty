using System;

namespace MonsterCounty.Combat.Targeting
{
    [Flags]
    public enum TargetGroups
    {
        Opponents = 1 << 1,
        Allies = 1 << 2,
        Self = 1 << 3
    }
}