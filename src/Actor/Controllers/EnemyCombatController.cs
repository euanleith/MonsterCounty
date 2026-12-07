using System;
using System.Collections.Generic;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Combat.TurnResults;

namespace MonsterCounty.Actor.Controllers
{
	public partial class EnemyCombatController : CombatController
	{
		public override TurnResult StartTurn()
		{
			base.StartTurn();
			List<CombatActor> actorsToDie = TakeTurn(Actor);
			return actorsToDie is null || actorsToDie.Count == 0 ? 
				new PassResult() : 
				new ActorsToDieResult(actorsToDie);
		}
	}
}
