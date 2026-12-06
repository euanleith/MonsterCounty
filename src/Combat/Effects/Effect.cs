using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Effects
{
    [GlobalClass]
    public abstract partial class Effect : Resource
    {
        [Export] private Die _toHit;
        [Export] public EffectApplicationTiming ApplicationTiming;
        [Export] public int Duration = 1; // < 0 = indefinite
        [Export] public bool Persistent;
        
        public Effect() { }

        public Effect(
            Die toHit, 
            EffectApplicationTiming applicationTiming, 
            int duration, 
            bool persistent
        ) {
            _toHit = toHit;
            ApplicationTiming = applicationTiming;
            Duration = duration;
            Persistent = persistent;
        }
        
        private Dice _hitDice;
        private Dice HitDice => _hitDice ??= new Dice(_toHit);

        public abstract void Apply(EffectInstance effectInstance);

        public void Deactivate(EffectInstance effectInstance)
        {
            string msg = "Deactivating " + effectInstance.Effect.GetAttribute();
            if (!Persistent) GD.Print(msg + ", reverting changes");
            else GD.Print(msg);
            if (!Persistent) Revert(effectInstance);
        }
        
        protected abstract void Revert(EffectInstance effectInstance);

        public abstract object GetAttribute();
        
        public abstract bool ShouldReplace();

        public abstract bool ShouldIgnore();
        
        public bool RollToHit(CombatController target)
        {
            int toHit = HitDice.Roll();
            int toDefend = target.RollToDefend();
            GD.Print($"{toHit} to hit, {toDefend} to defend");
            return toHit >= toDefend;
        }
    }
}