using System.Collections.Generic;
using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat;
using MonsterCounty.Combat.Attributes;
using MonsterCounty.Combat.ConflictPolicies;
using MonsterCounty.Combat.Effects;
using MonsterCounty.Combat.Targeting;
using MonsterCounty.Utilities;

namespace MonsterCounty.Actor.Actions.Combat
{
    [GlobalClass]
    public partial class DefendAction : CombatAction
    {
        private static readonly Die ToDefend = new(1, 6);
        private string _name = "Defend";

        public override void CustomInit(CombatActor actor)
        {
            base.CustomInit(actor);
            Name = _name;
        }

        public override List<CombatActor> Do(CombatActor source, Targets targets)
        {
            GD.Print($"{source.Name} defending");
            NumericEffect evasionEffect = new(
                toHit: new Die(1000, 1),
                applicationTiming: EffectApplicationTiming.Immediate,
                duration: 1,
                persistent: false,
                attribute: NumericAttributeType.Evasion, 
                operation: Operation.Add,
                strength: ToDefend,
                stackingPolicy: StackingPolicy.Stack);
            CombatController combatController = source.CombatController;
            combatController.EffectInstances.Activate([evasionEffect], combatController, combatController);
            return base.Do(source, targets);
        }
    }
}