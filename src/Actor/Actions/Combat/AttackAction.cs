using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;
using MonsterCounty.Utilities;

namespace MonsterCounty.Actor.Actions.Combat
{
    [GlobalClass]
    public partial class AttackAction : CombatAction
    {
        public override CombatActor Do(Target target)
        {
            CombatController opponent = target.CombatActor.CombatController;
            if (Self.Focus != null)
            {
                GD.Print($"{Actor.Name} focused on {Self.Focus.Actor.Name}");
                opponent = Self.Focus;
                target.CombatActor = opponent.Actor;
            }
            GD.Print($"{Actor.Name} attacking {opponent.Actor.Name}");
            if (RollToHit(opponent)) opponent.CurrentHealth -= RollDamage();
            return base.Do(target);
        }

        private bool RollToHit(CombatController opponent)
        {
            int toHit = Dice.Roll(2, 6);
            int toDefend = opponent.RollToDefend();
            GD.Print($"{toHit} to hit, {toDefend} to defend");
            return toHit >= toDefend;
        }

        private int RollDamage()
        {
            int damage = Self.Weapon.Dice.Roll();
            GD.Print($"{damage} damage");
            return damage;
        }
    }
}