using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;

namespace MonsterCounty.Actor.Actions.Combat
{
	[GlobalClass]
	public partial class TargetAction : CombatAction
	{
		[Export] public Targets Targets = new();
		
		public override CombatActor Do(Target target)
		{
			CombatController targetController = target.CombatActor.CombatController;
			if (Self.Focus.CurrentValue != null)
			{
				GD.Print($"{Actor.Name} attempted to target {targetController.Actor.Name}," +
						 $" but was focused on {Self.Focus.CurrentValue.Actor.Name}");
				targetController = Self.Focus.CurrentValue;
				target.CombatActor = targetController.Actor;
			}
			else GD.Print($"{Actor.Name} targeting {targetController.Actor.Name}");
			Self.EffectInstances.Activate(Self.Weapon.Effects, Self, targetController);
			return base.Do(target);
		}
	}
}
