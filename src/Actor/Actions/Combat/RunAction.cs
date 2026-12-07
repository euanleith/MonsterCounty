using System.Collections.Generic;
using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;
using MonsterCounty.Combat.Attributes;
using MonsterCounty.Combat.Targeting;

namespace MonsterCounty.Actor.Actions.Combat
{
    [GlobalClass]
    public partial class RunAction : CombatAction
    {
        private string _name = "Run";

        public override void CustomInit(CombatActor actor)
        {
            base.CustomInit(actor);
            Name = _name;
        }
        
        public override List<CombatActor> Do(CombatActor source, Targets targets)
        {
            GD.Print($"{source.Name} holding the line");
            source.CombatController.Party.HoldingTheLine = source.CombatController;
            foreach (CombatActor opponent in source.CombatController.Opponents)
            {
                CombatController combatController = opponent.CombatController;
                if (combatController.IsAlive)
                {
                    GD.Print("setting focus for " + opponent.Name);
                    combatController.Focus = new CombatControllerAttribute(); // todo normally 'Self' would be applied/loaded here
                }
            }
            return base.Do(source, targets);
        }
    }
}