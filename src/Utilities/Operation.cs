using System;
using System.Numerics;

namespace MonsterCounty.Utilities
{
	/// <summary>
	/// It would typically be cleaner to define these as separate classes which extend Resource,
	/// but this approach (enum + switch) is cleaner in the editor.
	/// </summary>
	public enum Operation
	{
		Add,
		Subtract
	}

	public static class OperationUtilities
	{
		public static T ApplyOperation<T>(Operation operation, T x, T y)
			where T :
				IAdditionOperators<T, T, T>,
				ISubtractionOperators<T, T, T>
		{
			return operation switch
			{
				Operation.Subtract => x - y,
				_ => x + y
			};
		}

		public static Operation ReverseOperation(Operation operation)
		{
			return operation switch
			{
				Operation.Add => Operation.Subtract,
				Operation.Subtract => Operation.Add,
				_ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unsupported operation")
			};
		}
	}
}
