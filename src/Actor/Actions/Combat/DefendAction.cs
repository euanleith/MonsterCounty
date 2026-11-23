using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat;

namespace MonsterCounty.Actor.Actions.Combat
{
    [GlobalClass]
    public partial class DefendAction : CombatAction
    {
        public override CombatActor Do(Target target)
        {
            GD.Print($"{Actor.Name} defending");
            Self.IsDefending = true;
            return base.Do(target);
        }
    }
}