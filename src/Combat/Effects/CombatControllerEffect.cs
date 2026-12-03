using Godot;
using MonsterCounty.Combat.Attributes;

namespace MonsterCounty.Combat.Effects
{
    [GlobalClass]
    public partial class CombatControllerEffect : NonNumericEffect
    {
        [Export] private CombatControllerAttributeType _attribute;
        
        public override object GetAttribute() => _attribute;

        public override void Apply(EffectInstance effectInstance)
        {
            GD.Print(_attribute + " on " + effectInstance.Source.Actor.Name);
            effectInstance.Target.GetCombatControllerAttribute(_attribute).Apply(effectInstance.Source);
        }
        
        protected override void Revert(EffectInstance effectInstance)
        {
            effectInstance.Target.GetCombatControllerAttribute(_attribute).Apply(null);
        }
    }
}