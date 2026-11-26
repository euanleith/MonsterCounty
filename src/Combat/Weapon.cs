using Godot;
using MonsterCounty.Combat.Effects;

namespace MonsterCounty.Combat
{
    [GlobalClass]
    public partial class Weapon : Resource
    {
        [Export] public string Name;
        [Export] public Effect[] Effects = [];
    }
}