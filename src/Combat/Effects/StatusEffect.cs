using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Attributes;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Effects
{
    [GlobalClass]
    public partial class StatusEffect : Effect
    {
        [Export] private AttributeType _attribute;
        [Export] private Dice _toHit;
        [Export] private Dice _strength;
        [Export] private Operation _operation =  Operation.Subtract;
        
        public override void Apply(CombatController self, CombatController target)
        {
            if (_attribute != AttributeType.Health || RollToHit(target))
            {
                target.Get(_attribute).Apply(RollStrength(), _operation);
            }
        }
        
        private bool RollToHit(CombatController target)
        {
            int toHit = _toHit.Roll();
            int toDefend = target.RollToDefend();
            GD.Print($"{toHit} to hit, {toDefend} to defend");
            return toHit >= toDefend;
        }

        private int RollStrength()
        {
            int strength = _strength.Roll();
            GD.Print($"{strength} strength");
            return strength;
        }
    }
}