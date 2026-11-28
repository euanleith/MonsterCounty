using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Attributes;

namespace MonsterCounty.Combat.Modifiers
{
    [GlobalClass]
    public partial class CombatControllerModifier : Modifier
    {
        [Export] private CombatControllerAttributeType _attribute;

        public override void Apply(CombatController self, CombatController target)
        {
            target.GetCombatControllerAttribute(_attribute).Apply(self);
        }
    }
}