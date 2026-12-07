using System.Collections.Generic;
using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.Targeting;

namespace MonsterCounty.Combat.UI
{
    public class CombatUiContext
    {
        public CombatUi Ui;
        public Party PlayerParty;
        public Party EnemyParty;
        public CombatPlayer CurrentPlayer;
        public TargetAction SelectedAction;
        public List<CombatActor> PossibleTargets;
        public Targets SelectedTargets;
    }
}