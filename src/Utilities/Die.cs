using System.Numerics;
using Godot;

namespace MonsterCounty.Utilities
{
    [GlobalClass]
        public partial class Die :
        Resource,
        IAdditionOperators<Die, Die, Dice>,
        ISubtractionOperators<Die, Die, Dice>
    {
        [Export] public int NDice { get; set; } = 1;
        [Export] public int NSides { get; set; } = 1;
        
        public Die() { }

        public Die(int nDice, int nSides)
        {
            NDice = nDice;
            NSides = nSides;
        }
        
        public static Dice operator +(Die left, Die right)
            => Dice.Combine(left, right, (a, b) => a + b);

        public static Dice operator -(Die left, Die right)
            => Dice.Combine(left, right, (a, b) => a - b);
        
        public override string ToString()
        {
            return NDice + "d" + NSides;
        }
        
        public int Roll()
        {
            return Roll(NDice, NSides);
        }

        public static int Roll(int nDice, int nSides)
        {
            int res = 0;
            for (int i = 0; i < nDice; i++)
            {
                res += GD.RandRange(1, nSides);
            }
            return res;
        }
    }
}