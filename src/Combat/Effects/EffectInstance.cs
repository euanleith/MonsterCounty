using MonsterCounty.Actor.Controllers;

namespace MonsterCounty.Combat.Effects
{
    public class EffectInstance
    (
        Effect effect,
        CombatController source,
        CombatController target)
    {
        public Effect Effect { get; } = effect;
        public CombatController Source { get; } = source;
        public CombatController Target { get; } = target;
        public int TicksElapsed;
        public bool StillActive => TicksElapsed < Effect.Duration || Effect.Duration < 0;

        public void Apply()
        {
            Effect.Apply(this);
            TicksElapsed++;
        }

        public bool ModifiesSameAttribute(Effect effect)
        {
            return effect.GetAttribute().Equals(Effect.GetAttribute());
        }
    }
}