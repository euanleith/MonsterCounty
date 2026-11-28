using System.Collections.Generic;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.World;
using MonsterCounty.Combat;
using MonsterCounty.Combat.Attributes;
using static MonsterCounty.Utilities.SceneUtilities;

namespace MonsterCounty.State
{
	public struct CombatActorState
	{
		public readonly string[] ActionResourcePaths;
		public readonly string WorldPath;
		public readonly CombatPosition CombatPosition;
		public readonly Weapon Weapon;
		public readonly IntAttribute Health;
		public readonly DiceAttribute Evasion;
		public readonly CombatControllerAttribute Focus;
		public readonly BooleanAttribute IsStunned;

		public CombatActorState(CombatActor combatActor, WorldActor worldActor=null) : this()
		{
			var combatController = combatActor.CombatController;
			ActionResourcePaths = new string[combatController.Actions.Count];
			for (var i = 0; i < combatController.Actions.Count; i++)
			{
				string resourcePath = combatController.Actions[i].ResourcePath;
				ActionResourcePaths[i] = resourcePath != "" ?
					resourcePath :
					combatController.Actions[i].GetMeta(META_INSTANCE_RESOURCE_PATH).AsString();
			}
			if (worldActor != null) WorldPath = GetNodeId(worldActor);
			CombatPosition = combatController.CombatPosition;
			Weapon = combatController.Weapon;
			Health = combatController.Health;
			Evasion = combatController.Evasion;
			Focus = combatController.Focus;
			IsStunned = combatController.IsStunned;
		}
	}
}
