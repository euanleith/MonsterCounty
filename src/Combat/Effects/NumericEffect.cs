using System.Collections.Generic;
using Godot;
using MonsterCounty.Combat.Attributes;
using MonsterCounty.Combat.ConflictPolicies;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Effects
{
    [GlobalClass]
    public partial class NumericEffect : Effect
    {
        [Export] private NumericAttributeType _attribute;
        [Export] private Operation _operation = Operation.Subtract;
        [Export] private Die _strength;
        [Export] public StackingPolicy StackingPolicy;
        
        public NumericEffect() { }
        
        public NumericEffect(
            Die toHit, 
            EffectApplicationTiming applicationTiming, 
            int duration, 
            bool persistent,
            NumericAttributeType attribute, 
            Operation operation, 
            Die strength,
            StackingPolicy stackingPolicy
        ) : base(toHit, applicationTiming, duration, persistent) {
            _attribute = attribute;
            _operation = operation;
            _strength = strength;
            StackingPolicy = stackingPolicy;
        }

        private Dice _strengthDice;
        private Dice StrengthDice => _strengthDice ??= new Dice(_strength);
        private readonly List<object> _appliedValues = [];
        
        public override object GetAttribute() => _attribute;
        public override bool ShouldReplace() => StackingPolicy == StackingPolicy.Replace;
        public override bool ShouldIgnore() => StackingPolicy == StackingPolicy.Ignore;

        public override void Apply(EffectInstance effectInstance)
        {
            object appliedValue = effectInstance.Target.GetNumericAttribute(_attribute).Apply(StrengthDice, _operation);
            _appliedValues.Add(appliedValue);
            GD.Print(_operation + " " + appliedValue + " " + GetAttribute());
        }
        
        protected override void Revert(EffectInstance effectInstance)
        {
            foreach (object appliedValue in _appliedValues)
            {
                effectInstance.Target.GetNumericAttribute(_attribute).Revert(appliedValue, _operation);
            }
        }
    }
}