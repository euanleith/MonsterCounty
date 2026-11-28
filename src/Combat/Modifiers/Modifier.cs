using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Modifiers
{
    [GlobalClass]
    public abstract partial class Modifier : Resource
    {
        [Export] private Die _toHit;
        
        private Dice _hitDice;
        private Dice HitDice => _hitDice ??= new Dice(_toHit); 

        public void Activate(CombatController self, CombatController target)
        {
            if (!RollToHit(target)) return;
            Apply(self, target);
        }
        
        public abstract void Apply(CombatController self, CombatController target);
        
        protected bool RollToHit(CombatController target)
        {
            int toHit = HitDice.Roll();
            int toDefend = target.RollToDefend();
            GD.Print($"{toHit} to hit, {toDefend} to defend");
            return toHit >= toDefend;
        }
    }
}