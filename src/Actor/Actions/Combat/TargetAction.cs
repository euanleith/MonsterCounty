using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;
using MonsterCounty.Combat.Effects;

namespace MonsterCounty.Actor.Actions.Combat
{
	[GlobalClass]
	public partial class TargetAction : CombatAction
	{
		[Export] private Effect[] _effects = [];
		[Export] public Targets Targets;
		
		public override CombatActor Do(CombatActor source, Target target)
		{
			CombatController sourceController = source.CombatController;
			CombatController targetController = target.CombatActor.CombatController;
			if (sourceController.Focus.CurrentValue != null)
			{
				GD.Print($"{source.Name} attempted to target {targetController.Actor.Name}," +
						 $" but was focused on {sourceController.Focus.CurrentValue.Actor.Name}");
				targetController = sourceController.Focus.CurrentValue;
				target.CombatActor = targetController.Actor;
			}
			else GD.Print($"{source.Name} targeting {targetController.Actor.Name}");
			sourceController.EffectInstances.Activate(_effects, sourceController, targetController);
			return base.Do(source, target);
		}
	}
}
