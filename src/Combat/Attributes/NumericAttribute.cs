using System.Numerics;
using MonsterCounty.Utilities;
using static MonsterCounty.Utilities.OperationUtilities;

namespace MonsterCounty.Combat.Attributes
{
	public interface INumericModifiable
	{
		object Apply(Dice strength, Operation operation); // todo using object... though it is strictly typed within NumericAttribute...
		void Revert(object value, Operation operation);
	}
	
	public abstract partial class NumericAttribute<T> : Attribute<T>, INumericModifiable
		where T :
			IEqualityOperators<T, T, bool>,
			IAdditionOperators<T, T, T>,
			ISubtractionOperators<T, T, T>
	{
		protected virtual T Apply(Dice strength, Operation operation)
		{
			T value = Convert(strength);
			CurrentValue = ApplyOperation(operation, CurrentValue, value);
			return value;
		}
		
		protected abstract T Convert(Dice strength);

		private void Revert(T value, Operation operation)
		{
			CurrentValue = ApplyOperation(
				ReverseOperation(operation),
				CurrentValue,
				value
			);
		}
		
		object INumericModifiable.Apply(Dice strength, Operation operation) => Apply(strength, operation);
		
		void INumericModifiable.Revert(object value, Operation operation) => Revert((T)value, operation);
	}
}
