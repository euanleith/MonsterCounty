using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Godot;
using Godot.Collections;
using static MonsterCounty.Utilities.ArrayUtilities;

namespace MonsterCounty.Utilities
{
	/// <summary>
	/// Dice contains an array of type Die.
	/// Dice can be added/subtracted from both other Dice and Die;
	/// - Adding/subtracting two dice of the same nSides returns a single Die with the same nSides and the
	///	  sum/difference of their nDice.
	/// - Adding two dice of different nSides produces a list containing both dice.
	/// - Subtracting two dice of different nSides just returns the first die.
	/// - Adding/subtracting two Dice objects produces a list containing the sum/difference of all Die objects in each
	/// </summary>
	/// <param name="array"></param>
	[GlobalClass]
	public partial class Dice(Array<Die> array) :
		Resource,
		IEqualityOperators<Dice, Dice, bool>,
		IAdditionOperators<Dice, Dice, Dice>,
		IAdditionOperators<Dice, Die, Dice>,
		ISubtractionOperators<Dice, Dice, Dice>,
		ISubtractionOperators<Dice, Die, Dice>
	{
		[Export]
		public Array<Die> Array { get; private set; } = array;

		public Dice() : this([new Die()]) { }
		
		public Dice(Die die): this([die]) { }

		public static bool operator ==(Dice left, Dice right)
		{
			return ReferenceEquals(left, right) ||
				   (left is not null && right is not null &&
					new HashSet<Die>(left.Array).SetEquals(right.Array)); // Array will never contain duplicates, so can compare sets
		}

		public static bool operator !=(Dice left, Dice right)
		{
			return !(left == right);
		}
		
		private static Dice Combine(Dice left, Dice right, Func<int, int, int> operation)
		{
			Array<Die> result = new(left.Array);
			foreach (var die in right.Array)
			{
				int index = IndexOf(result, elem => elem.NSides == die.NSides);
				if (index >= 0)
				{
					result[index] = new Die(operation(result[index].NDice, die.NDice), die.NSides);
				}
				else if (operation(0, die.NDice) == die.NDice) // if die should be added
				{
					result.Add(die);
				}
			}
			return new Dice(result);
		}
		
		internal static Dice Combine(Die left, Die right, Func<int, int, int> operation)
		{
			return left.NSides != right.NSides ?
				new Dice([left, right]) :
				new Dice([new Die(operation(left.NDice, right.NDice), left.NSides)]);
		}

		public static Dice operator +(Dice left, Dice right) 
			=> Combine(left, right, (a, b) => a + b);

		public static Dice operator +(Dice left, Die right)
			=> Combine(left, new Dice([right]), (a, b) => a + b);
		
		public static Dice operator -(Dice left, Dice right)
			=> Combine(left, right, (a, b) => a - b);
		
		public static Dice operator -(Dice left, Die right)
		=> Combine(left, new Dice([right]), (a, b) => a - b);

		public int Roll()
		{
			return Array.Sum(die => die.Roll());
		}

		public override string ToString()
		{
			return Array.ToString();
		}
	}
}
