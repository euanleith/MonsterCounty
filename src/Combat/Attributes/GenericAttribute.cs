using System;
using System.Numerics;
using Godot;
using MonsterCounty.Utilities;
using static MonsterCounty.Utilities.OperationUtilities;

namespace MonsterCounty.Combat.Attributes
{
	public abstract partial class GenericAttribute<T> : Attribute
		where T :
			IEqualityOperators<T, T, bool>,
			IAdditionOperators<T, T, T>,
			ISubtractionOperators<T, T, T>
	{
		// concrete subclasses override BaseValue so that;
		// 1. we can use [Export]
		// 2. we can use GenericAttribute.BaseValue
		public virtual T BaseValue { get; protected set; }

		private T _currentValue;
		public T CurrentValue
		{
			get => _currentValue;
			set
			{
				if (_currentValue == value) return;
				_currentValue = value;
				Changed?.Invoke(_currentValue);
			}
		}
		public new event Action<T> Changed;
		
		public override void Reset()
		{
			CurrentValue = BaseValue;
		}
		
		public override void Apply(Dice strength, Operation operation)
		{
			CurrentValue = ApplyOperation(operation, CurrentValue, Convert(strength));
		}
		
		protected abstract T Convert(Dice strength);
	}
}
