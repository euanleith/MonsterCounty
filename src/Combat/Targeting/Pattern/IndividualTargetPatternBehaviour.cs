using System;
using System.Collections.Generic;
using System.Linq;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.UI;
using static MonsterCounty.Utilities.EnumerableUtilities;

namespace MonsterCounty.Combat.Targeting.Pattern
{
    public class IndividualTargetPatternBehaviour : ITargetPatternBehaviour
    {
        public List<CombatActor> Bind(Arrows arrows)
        {
            arrows.AddArrow(arrows.TargetableActors[0]);
            return [arrows.TargetableActors[0]];
        }

        public List<CombatActor> Navigate(Arrows arrows, int step)
        {
            Arrow arrow = arrows.List[0];
            if (!arrow.SelectedActor.CombatController.Party.IsPlayerParty()) step *= -1;
            CombatActor newActor = arrows.Navigate(arrow, step);
            return newActor is null ? arrows.SelectedActors : [newActor];
        }

        public List<CombatActor> SwitchParty(Arrows arrows, Party party)
        {
            Arrow arrow = arrows.List[0];
            int step = party.IsPlayerParty() ? 1 : -1;
            foreach (CombatPosition position in Iterate(arrows.SelectionPriority, step))
            {
                CombatActor actor = arrows.TargetableActors.FirstOrDefault(actor =>
                    actor.CombatController.CombatPosition == position &&
                    actor.CombatController.Party == party);
                if (actor is null) continue;
                arrow.Rebind(actor);
                break;
            }
            return arrows.SelectedActors;
        }

        public List<CombatActor> GetRandomTargets(List<CombatActor> possibleTargets, CombatActor randomTarget)
        {
            return [randomTarget];
        }
    }
}