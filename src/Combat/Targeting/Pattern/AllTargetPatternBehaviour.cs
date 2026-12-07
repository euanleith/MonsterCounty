using System.Collections.Generic;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.UI;

namespace MonsterCounty.Combat.Targeting.Pattern
{
    public class AllTargetPatternBehaviour : ITargetPatternBehaviour
    {
        public List<CombatActor> Bind(Arrows arrows)
        {
            foreach (CombatActor actor in arrows.TargetableActors)
            {
                arrows.AddArrow(actor);
            }
            return arrows.TargetableActors;
        }

        public List<CombatActor> Navigate(Arrows arrows, int step)
        {
            return arrows.TargetableActors;
        }

        public List<CombatActor> SwitchParty(Arrows arrows, Party party)
        {
            return arrows.TargetableActors;
        }

        public List<CombatActor> GetRandomTargets(List<CombatActor> possibleTargets, CombatActor randomTarget)
        {
            return possibleTargets;
        }
    }
}