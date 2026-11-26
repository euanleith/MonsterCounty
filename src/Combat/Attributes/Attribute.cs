using System;
using Godot;
using MonsterCounty.Utilities;
using static MonsterCounty.Utilities.OperationUtilities;

namespace MonsterCounty.Combat.Attributes
{
    [GlobalClass]
    public partial class Attribute : Resource
    {
        [Export] public int MaxValue;

        private int _currentValue;
        public int CurrentValue
        {
            get => _currentValue;
            private set
            {
                if (_currentValue == value) return;
                _currentValue = value >= MaxValue ? MaxValue : value;
                Changed?.Invoke(_currentValue);
            }
        }
        public new event Action<int> Changed;
        
        public void Load(int maxValue, int currentValue)
        {
            MaxValue = maxValue;
            CurrentValue = currentValue;
        }
        
        public void Reset()
        {
            CurrentValue = MaxValue;
        }

        public void Apply(int strength, Operation operation)
        {
            CurrentValue = ApplyOperation(operation, CurrentValue, strength);
        }
    }
}