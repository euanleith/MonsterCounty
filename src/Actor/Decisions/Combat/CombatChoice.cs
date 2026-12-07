using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.Combat;
using MonsterCounty.Combat.Targeting;

namespace MonsterCounty.Actor.Decisions.Combat
{
    public class CombatChoice(CombatAction action, CombatPosition combatPosition, Targets targets) : Choice<CombatAction>(action)
    {
        public readonly CombatPosition CombatPosition = combatPosition;
        public readonly Targets Targets = targets;
    }
}