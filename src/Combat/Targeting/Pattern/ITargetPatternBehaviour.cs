using System.Collections.Generic;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.UI;

namespace MonsterCounty.Combat.Targeting.Pattern
{
    public interface ITargetPatternBehaviour
    {
        List<CombatActor> Bind(Arrows arrows);
        List<CombatActor> Navigate(Arrows arrows, int step);
        List<CombatActor> SwitchParty(Arrows arrows, Party party);
        List<CombatActor> GetRandomTargets(List<CombatActor> possibleTargets, CombatActor randomTarget);
    }
}