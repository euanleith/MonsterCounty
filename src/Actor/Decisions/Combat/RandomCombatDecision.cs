using System.Collections.Generic;
using System.Linq;
using Godot;
using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Targeting;

namespace MonsterCounty.Actor.Decisions.Combat
{
	[GlobalClass]
	public partial class RandomCombatDecision : RandomDecision<ActionController<List<CombatActor>, CombatActor, CombatAction, Targets>, List<CombatActor>, CombatActor, CombatAction, Targets>
	{
		public override CombatChoice Choose(ActionController<List<CombatActor>, CombatActor, CombatAction, Targets> controller)
		{
			var combatController = controller as CombatController;
			var randAction = base.Choose(controller).Action;
			var combatPosition = combatController.CombatPosition;
			var randTarget = GetRandomTarget(combatController, randAction);
			return new CombatChoice(randAction, combatPosition, randTarget);
		}
		
		private Targets GetRandomTarget(CombatController combatController, CombatAction action)
		{
			if (action.GetType() != typeof(TargetAction)) return null;
			var targets = ((TargetAction)action).TargetingPolicy.GetRandomTargets(
				combatController.Actor,
				combatController.Opponents.ToList(), 
				combatController.Party.ToList());
			return new Targets { CombatActors = targets };
		}
	}
}
