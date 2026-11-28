using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;
using MonsterCounty.Combat.Attributes;

namespace MonsterCounty.Actor.Actions.Combat
{
    [GlobalClass]
    public partial class RunAction : CombatAction
    {
        public override CombatActor Do(Target target)
        {
            GD.Print($"{Actor.Name} holding the line");
            Self.Party.HoldingTheLine = Self;
            foreach (CombatActor opponent in Self.Opponents)
            {
                CombatController combatController = opponent.CombatController;
                if (combatController.IsAlive)
                {
                    GD.Print("setting focus for " + opponent.Name);
                    combatController.Focus = new CombatControllerAttribute(); // todo normally 'Self' would be applied/loaded here
                }
            }
            return base.Do(target);
        }
    }
}