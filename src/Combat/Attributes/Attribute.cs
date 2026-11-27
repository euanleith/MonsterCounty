using Godot;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Attributes
{
    [GlobalClass]
    public abstract partial class Attribute : Resource
    {
        public abstract void Reset();
        public abstract void Apply(Dice strength, Operation operation);
    }
}