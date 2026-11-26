using Godot;
using MonsterCounty.Actor.Controllers;

namespace MonsterCounty.Combat.Effects
{
    [GlobalClass]
    public abstract partial class Effect : Resource
    {
        public abstract void Apply(CombatController self, CombatController target);
    }
}