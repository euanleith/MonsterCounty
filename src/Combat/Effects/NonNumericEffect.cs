using Godot;
using MonsterCounty.Combat.ConflictPolicies;

namespace MonsterCounty.Combat.Effects
{
    public abstract partial class NonNumericEffect : Effect
    {
        [Export] public ReplacementPolicy ReplacementPolicy;
        
        public override bool ShouldReplace() => ReplacementPolicy == ReplacementPolicy.Replace;
        public override bool ShouldIgnore() => ReplacementPolicy == ReplacementPolicy.Ignore;
    }
}