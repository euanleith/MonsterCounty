using System.Linq;
using Godot;
using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;

namespace MonsterCounty.Actor.Decisions.Combat
{
    [GlobalClass]
    public partial class RandomCombatDecision : RandomDecision<ActionController<CombatActor, CombatActor, CombatAction, Target>, CombatActor, CombatActor, CombatAction, Target>
    {
        public override CombatChoice Choose(ActionController<CombatActor, CombatActor, CombatAction, Target> controller)
        {
            var combatController = controller as CombatController;
            var randAction = base.Choose(controller).Action;
            var combatPosition = combatController.CombatPosition;
            var randTarget = GetRandomTarget(combatController, randAction);
            return new CombatChoice(randAction, combatPosition, randTarget);
        }
        
        private Target GetRandomTarget(CombatController combatController, CombatAction action)
        {
            if (action.GetType() != typeof(TargetAction)) return null;
            var targets = ((TargetAction)action).Targets.GetPossibleTargets(
                combatController.Party.ToList(), combatController.Opponents.ToList());
            var target = targets[Rand.Next(targets.Count)];
            return new Target { CombatActor = target };
        }
    }
}