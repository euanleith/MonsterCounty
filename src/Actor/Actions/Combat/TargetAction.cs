using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;

namespace MonsterCounty.Actor.Actions.Combat
{
    [GlobalClass]
    public partial class TargetAction : CombatAction
    {
        [Export] public Targets Targets = new();
        
        public override CombatActor Do(Target target)
        {
            CombatController targetController = target.CombatActor.CombatController;
            if (Self.Focus != null)
            {
                GD.Print($"{Actor.Name} focused on {Self.Focus.Actor.Name}");
                targetController = Self.Focus;
                target.CombatActor = targetController.Actor;
            }
            GD.Print($"{Actor.Name} targeting {targetController.Actor.Name}");
            Actor.CombatController.ApplyEffects(targetController);
            return base.Do(target);
        }
    }
}