using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.Targeting;
using MonsterCounty.Combat.Targeting.Pattern;
using static MonsterCounty.Utilities.EnumerableUtilities;
using static MonsterCounty.Combat.Targeting.Pattern.TargetPatternBehaviourFactory;

namespace MonsterCounty.Combat.UI
{
    public class Arrows
    {
        private PackedScene _arrowScene;
        public readonly List<Arrow> List = [];
        private List<CombatActor> _actors;
        public List<CombatActor> SelectedActors => List.Select(arrow => arrow.SelectedActor).ToList();
        public List<CombatActor> TargetableActors => _actors.Where(actor => actor.CombatController.IsAlive).ToList();
        private ITargetPatternBehaviour _targetPatternBehaviour;
        
        public readonly CombatPosition[] SelectionPriority =
        [
            CombatPosition.Left,
            CombatPosition.Back, 
            CombatPosition.Front, 
            CombatPosition.Right
        ];
        
        // todo how to generalise this wrt static/dynamic uielement?
        public void Load() { }

        public List<CombatActor> Bind(PackedScene arrowScene, List<CombatActor> actors, TargetingPolicy targetingPolicy)
        {
            _arrowScene = arrowScene;
            _actors = actors;
            _targetPatternBehaviour = Create(targetingPolicy);
            return _targetPatternBehaviour.Bind(this);
        }

        public List<CombatActor> LoadAndBind(PackedScene arrowScene, List<CombatActor> actors, TargetingPolicy targetingPolicy)
        {
            Load();
            return Bind(arrowScene, actors, targetingPolicy);
        }
        
        public void AddArrow(CombatActor actor)
        {
            Arrow arrow = _arrowScene.Instantiate<Arrow>();
            actor.GetParent().AddChild(arrow);
            arrow.LoadAndBind(actor);
            List.Add(arrow);
        }
        
        private List<CombatActor> Navigate(int step)
        {
            return _targetPatternBehaviour.Navigate(this, step);
        }

        public CombatActor Navigate(Arrow arrow, int step)
        {
            CombatPosition selectedPosition = arrow.SelectedActor.CombatController.CombatPosition;
            int startIndex = Array.IndexOf(SelectionPriority, selectedPosition) + step;
            foreach (CombatPosition position in Iterate(SelectionPriority, startIndex, step))
            {
                CombatActor actor = TargetableActors.FirstOrDefault(actor =>
                    actor.CombatController.CombatPosition == position &&
                    actor.CombatController.Party == arrow.SelectedActor.CombatController.Party);
                if (actor is null) continue;
                arrow.Rebind(actor);
                return actor;
            }
            return null;
        }

        public List<CombatActor> Next() => Navigate(1);
        public List<CombatActor> Prev() => Navigate(-1);
        
        public List<CombatActor> SwitchParty(Party party)
        {
            return _targetPatternBehaviour.SwitchParty(this, party);
        }
        
        public void Clear()
        {
            foreach (Arrow arrow in List)
            {
                arrow.QueueFree();
            }
            List.Clear();
        }
    }
}