using System;

namespace MonsterCounty.Combat.Attributes
{
	public abstract partial class Attribute<T> : ConcreteAttribute
	{
		// concrete subclasses override BaseValue so that;
		// 1. we can use [Export]
		// 2. we can use GenericAttribute.BaseValue
		public virtual T BaseValue { get; protected set; }

		private bool _initialised;
		private T _currentValue;
		public T CurrentValue
		{
			get
			{
				if (!_initialised)
				{
					_currentValue = BaseValue;
					_initialised = true;
				}
				return _currentValue;
			}
			set
			{
				_currentValue = value;
				_initialised = true;
				Changed?.Invoke(_currentValue);
			}
		}

		public new event Action<T> Changed;
		
		public void Reset()
		{
			_initialised = false;
		}
	}
}
