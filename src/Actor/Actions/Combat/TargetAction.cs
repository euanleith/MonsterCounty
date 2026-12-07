using System.Collections.Generic;
using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Effects;
using MonsterCounty.Combat.Targeting;

namespace MonsterCounty.Actor.Actions.Combat
{
	[GlobalClass]
	public partial class TargetAction : CombatAction
	{
		[Export] private Effect[] _effects = [];
		[Export] public TargetingPolicy TargetingPolicy;
		
		public override List<CombatActor> Do(CombatActor source, Targets targets)
		{
			CombatController sourceController = source.CombatController;
			foreach (CombatActor targetActor in targets.CombatActors)
			{
				CombatController targetController = targetActor.CombatController;
				if (sourceController.Focus.CurrentValue != null)
				{
					GD.Print($"{source.Name} attempted to target {targetController.Actor.Name}," +
							 $" but was focused on {sourceController.Focus.CurrentValue.Actor.Name}");
					targetController = sourceController.Focus.CurrentValue;
					targets.CombatActors = [targetController.Actor];
				}
				else GD.Print($"{source.Name} targeting {targetController.Actor.Name}");
				sourceController.EffectInstances.Activate(_effects, sourceController, targetController);
			}
			return base.Do(source, targets);
		}
	}
}
