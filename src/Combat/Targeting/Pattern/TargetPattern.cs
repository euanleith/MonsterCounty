namespace MonsterCounty.Combat.Targeting.Pattern
{
    public enum TargetPattern
    {
        Individual,
        // todo how should focus work when shape isn't individual?
        //  i guess it should force the target to first try to hit the focused combatactor with an Individual combataction, and if there's none, try Party combataction which would hit the focused combatactor, then All
        All, 
        Party
    }
}