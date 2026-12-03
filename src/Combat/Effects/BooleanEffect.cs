using Godot;
using MonsterCounty.Combat.Attributes;

namespace MonsterCounty.Combat.Effects
{
    [GlobalClass]
    public partial class BooleanEffect : NonNumericEffect
    {
        [Export] private BooleanAttributeType _attribute;
        
        public override object GetAttribute() => _attribute;

        public override void Apply(EffectInstance effectInstance)
        {
            GD.Print("Applying " + _attribute);
            effectInstance.Target.GetBooleanAttribute(_attribute).Apply();
        }

        protected override void Revert(EffectInstance effectInstance)
        {
            effectInstance.Target.GetBooleanAttribute(_attribute).Clear();
        }
    }
}