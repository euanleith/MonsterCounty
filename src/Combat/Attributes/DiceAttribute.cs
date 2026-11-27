using Godot;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Attributes
{
	[GlobalClass]
	public partial class DiceAttribute : GenericAttribute<Dice>
	{
		[Export] public override Dice BaseValue
		{
			get => _internalBaseValue;
			protected set => _internalBaseValue = value;
		}

		// this is required to create a non-empty Dice when a new resource is created,
		// since Godot statically analyses the getter, so it can't be initialised dynamically
		private Dice _internalBaseValue = new(); 
		
		protected override Dice Convert(Dice dice)
		{
			return dice;
		}
	}
}
