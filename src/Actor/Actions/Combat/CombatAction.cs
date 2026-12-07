using System.Collections.Generic;
using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.Targeting;

namespace MonsterCounty.Actor.Actions.Combat
{
	[GlobalClass]
	public abstract partial class CombatAction : ControllerAction<List<CombatActor>, CombatActor, Targets>
	{
		[Export] public string Name;
		
		public override List<CombatActor> Do(CombatActor source, Targets targets)
		{
			if (!source.CombatController.IsAlive) return [source];
			if (targets == null) return null;
			List<CombatActor> dead = [];
			foreach (CombatActor targetActor in targets.CombatActors)
			{
				if (!targetActor.CombatController.IsAlive) dead.Add(targetActor);
			}
			return dead;
		}
	}
}
