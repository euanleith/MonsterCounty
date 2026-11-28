using System.Numerics;
using MonsterCounty.Utilities;
using static MonsterCounty.Utilities.OperationUtilities;

namespace MonsterCounty.Combat.Attributes
{
	public interface INumericModifiable
	{
		void Apply(Dice strength, Operation operation);
	}
	
	public abstract partial class NumericAttribute<T> : Attribute<T>, INumericModifiable
		where T :
			IEqualityOperators<T, T, bool>,
			IAdditionOperators<T, T, T>,
			ISubtractionOperators<T, T, T>
	{
		public void Apply(Dice strength, Operation operation)
		{
			CurrentValue = ApplyOperation(operation, CurrentValue, Convert(strength));
		}
		
		protected abstract T Convert(Dice strength);
	}
}
