using Godot;
using MonsterCounty.Actor.Actions.Combat;

namespace MonsterCounty.Combat
{
	[GlobalClass]
	public partial class Weapon : Resource
	{
		[Export] public string Name;
		[Export] public TargetAction[] Actions = [];
	}
}
