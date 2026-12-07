using System.Collections.Generic;
using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Combat.TurnResults;
using MonsterCounty.Combat.Targeting;
using MonsterCounty.Combat.UI;

namespace MonsterCounty.Actor.Controllers
{
    public partial class PlayerCombatController : CombatController
    {
        protected override void LoadActions()
        {
            Actions = [
                new DefendAction(),
                new RunAction()
            ];
            base.LoadActions();
        }
        
        public override TurnResult StartTurn()
        {
            base.StartTurn();
            if (Party.HoldingTheLine != null) return new RunResult();
            CombatUi.Instance.Get().NextPlayer(Actor as CombatPlayer);
            return new WaitForInputResult();
        }
		
        public override TurnResult ResolveTurn(CombatActor source, CombatAction action, Targets targets)
        {
            List<CombatActor> actorsToDie = action.Do(source, targets);
            if (actorsToDie is not null && actorsToDie.Count > 0) return new ActorsToDieResult(actorsToDie);
            if (Party.HoldingTheLine == this) return new RunResult();
            return new PassResult();
        }
    }
}