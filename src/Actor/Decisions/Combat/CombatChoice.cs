using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.Combat;

namespace MonsterCounty.Actor.Decisions.Combat
{
    public class CombatChoice(CombatAction action, CombatPosition combatPosition, Target target) : Choice<CombatAction>(action)
    {
        public readonly CombatPosition CombatPosition = combatPosition;
        public readonly Target Target = target;
    }
}