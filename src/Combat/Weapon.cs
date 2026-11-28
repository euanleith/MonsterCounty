using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Modifiers;

namespace MonsterCounty.Combat
{
	[GlobalClass]
	public partial class Weapon : Resource
	{
		[Export] public string Name;
		[Export] public Modifier[] Modifiers = [];

		public void ActivateModifiers(CombatController self, CombatController target)
		{
			foreach (Modifier modifier in Modifiers)
			{
				modifier.Activate(self, target);
			}
		}
	}
}
