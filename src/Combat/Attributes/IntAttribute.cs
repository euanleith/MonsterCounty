using Godot;
using MonsterCounty.Utilities;

namespace MonsterCounty.Combat.Attributes
{
    [GlobalClass]
    public partial class IntAttribute : NumericAttribute<int>
    {
        [Export] public override int BaseValue { get; protected set; }
        
        protected override int Convert(Dice dice)
        {
            return dice.Roll();
        }
    }
}