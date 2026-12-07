using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Combat.TurnResults;
using MonsterCounty.Combat;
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
		
        public override TurnResult ResolveTurn(CombatActor source, CombatAction action, Target target)
        {
            CombatActor actorToDie = action.Do(source, target);
            if (actorToDie != null) return new ActorToDieResult(actorToDie);
            if (Party.HoldingTheLine == this) return new RunResult();
            return new PassResult();
        }
    }
}