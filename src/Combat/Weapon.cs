using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Effects;

namespace MonsterCounty.Combat
{
	[GlobalClass]
	public partial class Weapon : Resource
	{
		[Export] public string Name;
		[Export] public Effect[] Effects = [];

		public void ApplyEffects(CombatController target)
		{
			foreach (Effect effect in Effects)
			{
				effect.Apply(target);
			}
		}
	}
}
