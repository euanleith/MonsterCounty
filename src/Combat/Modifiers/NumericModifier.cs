using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Attributes;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Modifiers
{
    [GlobalClass]
    public partial class NumericModifier : Modifier
    {
        [Export] private NumericAttributeType _attribute;
        [Export] private Operation _operation = Operation.Subtract;
        [Export] private Die _strength;

        private Dice _strengthDice;
        private Dice StrengthDice => _strengthDice ??= new Dice(_strength);

        public override void Apply(CombatController self, CombatController target)
        {
            target.GetNumericAttribute(_attribute).Apply(StrengthDice, _operation);
        }
    }
}