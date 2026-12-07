using System;

namespace MonsterCounty.Combat.Targeting.Pattern
{
    public static class TargetPatternBehaviourFactory
    {
        public static ITargetPatternBehaviour Create(TargetingPolicy targetingPolicy)
        {
            return targetingPolicy.Pattern switch // todo again, don't love that this has to be explicitly mapped here...
            {
                TargetPattern.Individual => new IndividualTargetPatternBehaviour(),
                TargetPattern.All => new AllTargetPatternBehaviour(),
                TargetPattern.Party => new PartyTargetPatternBehaviour(),
                _ => throw new NotImplementedException()
            };
        }
    }
}