using System;
using Godot;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Attributes
{
    [GlobalClass]
    public partial class IntAttribute : NumericAttribute<int>
    {
        [Export] public override int BaseValue { get; protected set; }
        [Export] private int _maxValue = -1; // defaults to BaseValue
        [Export] private int _minValue;
        
        private int MaxValue
        {
            get => _maxValue < 0 ? BaseValue : _maxValue;
            set => _maxValue = value;
        }
        
        protected override int Convert(Dice dice)
        {
            return dice.Roll();
        }

        protected override int Apply(Dice strength, Operation operation)
        {
            int prevValue = CurrentValue;
            base.Apply(strength, operation);
            CurrentValue = Math.Clamp(CurrentValue, _minValue, MaxValue);
            return CurrentValue - prevValue;
        }
    }
}