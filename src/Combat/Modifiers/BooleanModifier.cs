using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Attributes;

namespace MonsterCounty.Combat.Modifiers
{
    [GlobalClass]
    public partial class BooleanModifier : Modifier
    {
        [Export] private BooleanAttributeType _attribute;

        public override void Apply(CombatController self, CombatController target)
        {
            target.GetBooleanAttribute(_attribute).Apply();
        }
    }
}