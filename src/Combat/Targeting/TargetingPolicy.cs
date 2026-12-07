using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.Targeting.Pattern;

namespace MonsterCounty.Combat.Targeting
{
    [GlobalClass]
    public partial class TargetingPolicy : Resource
    {
        [Export] public TargetGroups Groups = TargetGroups.Opponents;
        [Export] public TargetPattern Pattern = TargetPattern.Individual;
        
        public List<CombatActor> GetPossibleTargets(
            CombatActor source,
            List<CombatActor> opponents, 
            List<CombatActor> allies, 
            bool alive = true) 
        {
            List<CombatActor> possibleTargetsList = [];
            if (Groups.HasFlag(TargetGroups.Opponents)) possibleTargetsList.AddRange(opponents);
            if (Groups.HasFlag(TargetGroups.Allies)) possibleTargetsList.AddRange(allies.Where(ally => !ally.Equals(source)));
            if (Groups.HasFlag(TargetGroups.Self)) possibleTargetsList.Add(source);
            if (alive) possibleTargetsList.RemoveAll(actor => !actor.CombatController.IsAlive);
            return possibleTargetsList;
        }

        public List<CombatActor> GetRandomTargets(
            CombatActor source,
            List<CombatActor> opponents, 
            List<CombatActor> allies, 
            bool alive = true)
        {
            List<CombatActor> possibleTargets = GetPossibleTargets(source, opponents, allies, alive);
            CombatActor randomTarget = possibleTargets[new Random().Next(possibleTargets.Count)];
            ITargetPatternBehaviour targetPatternBehaviour = TargetPatternBehaviourFactory.Create(this);
            return targetPatternBehaviour.GetRandomTargets(possibleTargets, randomTarget);
        }
    }
}