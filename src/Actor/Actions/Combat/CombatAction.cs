using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat;

namespace MonsterCounty.Actor.Actions.Combat
{
	[GlobalClass]
	public abstract partial class CombatAction : ControllerAction<CombatActor, CombatActor, Target>
	{
		[Export] public string Name;
		
		public override CombatActor Do(CombatActor source, Target target)
		{
			if (!source.CombatController.IsAlive) return source;
			if (target == null) return null;
			if (!target.CombatActor.CombatController.IsAlive) return target.CombatActor;
			return null;
		}
	}
}
