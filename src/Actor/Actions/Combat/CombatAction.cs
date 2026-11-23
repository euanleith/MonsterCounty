using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;

namespace MonsterCounty.Actor.Actions.Combat
{
	[GlobalClass]
	public abstract partial class CombatAction : ControllerAction<CombatActor, CombatActor, Target>
	{
		[Export] public string Name;
		[Export] public Targets Targets = new();
		
		protected CombatController Self;

		public override void CustomInit(CombatActor actor)
		{
			base.CustomInit(actor);
			Self = actor.CombatController;
		}
		
		public override CombatActor Do(Target target)
		{
			if (Self.CurrentHealth <= 0) return Actor;
			if (target == null) return null;
			if (target.CombatActor.CombatController.CurrentHealth <= 0) return target.CombatActor;
			return null;
		}
	}
}
