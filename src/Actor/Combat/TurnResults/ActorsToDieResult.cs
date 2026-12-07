using System.Collections.Generic;

namespace MonsterCounty.Actor.Combat.TurnResults
{
    public class ActorsToDieResult(List<CombatActor> actors) : TurnResult
    {
        public readonly List<CombatActor> Actors = actors;
    }
}