using System.Collections.Generic;
using Godot;
using MonsterCounty.Actor.Combat;

namespace MonsterCounty.Combat
{
    [GlobalClass]
    public partial class Targets : Resource
    {
        [Export] public bool Enemies;
        [Export] public bool Allies;
        
        public List<CombatActor> GetPossibleTargets(
            List<CombatActor> enemies, 
            List<CombatActor> allies, 
            bool alive = true) 
        {
            List<CombatActor> possibleTargetsList = [];
            if (Enemies) possibleTargetsList.AddRange(enemies);
            if (Allies) possibleTargetsList.AddRange(allies);
            if (alive) possibleTargetsList.RemoveAll(actor => !actor.CombatController.IsAlive);
            return possibleTargetsList;
        }

        public override string ToString()
        {
            return $"Enemies: {Enemies}, Allies: {Allies}";
        }
    }
}