using System;
using System.Collections.Generic;
using System.Linq;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.UI;

namespace MonsterCounty.Combat.Targeting.Pattern
{
    public class PartyTargetPatternBehaviour : ITargetPatternBehaviour
    {
        public List<CombatActor> Bind(Arrows arrows)
        {
            Party party = arrows.TargetableActors[0].CombatController.Party; // defaults to first party
            foreach (var actor in arrows.TargetableActors.Where(actor => actor.CombatController.Party == party))
            {
                arrows.AddArrow(actor);
            }
            return arrows.TargetableActors;
        }

        public List<CombatActor> Navigate(Arrows arrows, int step)
        {
            Party party = arrows.TargetableActors[0].CombatController.Party;
            return arrows.TargetableActors.Where(actor => actor.CombatController.Party == party).ToList();
        }

        public List<CombatActor> SwitchParty(Arrows arrows, Party party)
        {
            party = arrows.List[0].SelectedActor.CombatController.Party;
            arrows.Clear();
            List<CombatActor> otherParty = arrows.TargetableActors.Where(actor => actor.CombatController.Party != party).ToList();
            foreach (CombatActor actor in otherParty)
            {
                arrows.AddArrow(actor);
            }
            return otherParty;
        }

        public List<CombatActor> GetRandomTargets(List<CombatActor> possibleTargets, CombatActor randomTarget)
        {
            return possibleTargets.Where(target =>
                target.CombatController.Party == randomTarget.CombatController.Party).ToList();
        }
    }
}