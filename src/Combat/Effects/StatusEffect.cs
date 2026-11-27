using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Attributes;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Effects
{
	[GlobalClass]
	public partial class StatusEffect : Effect
	{
		[Export] private AttributeType _attribute;
		[Export] private Die _toHit;
		[Export] private Die _strength;
		[Export] private Operation _operation =  Operation.Subtract;
		
		private Dice _hitDice;
		private Dice _strengthDice;

		private Dice HitDice => _hitDice ??= new Dice(_toHit); 
		private Dice StrengthDice => _strengthDice ??= new Dice(_strength);
		
		public override void Apply(CombatController target)
		{
			if (_attribute != AttributeType.Health || RollToHit(target))
			{
				GD.Print($"{_attribute} {_operation} {StrengthDice}");
				target.Get(_attribute).Apply(_strengthDice, _operation);
			}
		}
		
		private bool RollToHit(CombatController target)
		{
			int toHit = HitDice.Roll();
			int toDefend = target.RollToDefend();
			GD.Print($"{toHit} to hit, {toDefend} to defend");
			return toHit >= toDefend;
		}
	}
}
