using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat;
using MonsterCounty.Combat.Attributes;
using MonsterCounty.Combat.ConflictPolicies;
using MonsterCounty.Combat.Effects;
using MonsterCounty.Utilities;

namespace MonsterCounty.Actor.Actions.Combat
{
    [GlobalClass]
    public partial class DefendAction : CombatAction
    {
        private static readonly Die ToDefend = new(1, 6);
        
        public override CombatActor Do(Target target)
        {
            GD.Print($"{Actor.Name} defending");
            NumericEffect evasionEffect = new(
                toHit: new Die(1000, 1),
                applicationTiming: EffectApplicationTiming.Immediate,
                duration: 1,
                persistent: false,
                attribute: NumericAttributeType.Evasion, 
                operation: Operation.Add,
                strength: ToDefend,
                stackingPolicy: StackingPolicy.Stack);
            Self.EffectInstances.Activate([evasionEffect], Self, Self);
            return base.Do(target);
        }
    }
}