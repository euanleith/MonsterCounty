using System.Collections.Generic;
using System.Linq;
using Godot;
using MonsterCounty.Actor.Controllers;

namespace MonsterCounty.Combat.Effects
{
    public class EffectInstances
    {
        private readonly List<EffectInstance> _effectInstances = [];
        private IReadOnlyList<EffectInstance> List => _effectInstances;

        private void Add(EffectInstance effectInstance)
        {
            _effectInstances.Add(effectInstance);
            if (effectInstance.Effect.ApplicationTiming == EffectApplicationTiming.Immediate) effectInstance.Apply();
        }
        
        public void Activate(Effect[] effects, CombatController source, CombatController target)
        {
            foreach (Effect effect in effects)
            {
                if (!effect.RollToHit(target)) continue;
                GD.Print("Attempting to add " + effect.GetAttribute() + " effect to " + target.Actor.Name);
                List<EffectInstance> conflicts = GetConflictingEffectInstances(target, effect);
                bool hasConflicts = conflicts.Count != 0;
                if (effect.ShouldReplace())
                {
                    if (hasConflicts) GD.Print("Deactivating " + target.Actor.Name + "'s conflicting effect instances");
                    foreach (EffectInstance conflict in conflicts)
                    {
                        target.EffectInstances.Deactivate(conflict);
                    }
                }
                if (!hasConflicts || !effect.ShouldIgnore())
                {
                    GD.Print("Adding " + effect.GetAttribute() + " effect to " + target.Actor.Name);
                    target.EffectInstances.Add(new EffectInstance(effect, source, target));
                }
            }
        }

        /// <summary>
        /// Returns the effect instances in `combatController` which modify the same attribute as `effect`
        /// </summary>
        /// <param name="effect"></param>
        /// <param name="combatController"></param>
        /// <returns></returns>
        private static List<EffectInstance> GetConflictingEffectInstances(CombatController combatController, Effect effect)
        {
            return combatController.EffectInstances.List
                .Where(effectInstance => effectInstance.ModifiesSameAttribute(effect))
                .ToList();
        }
        
        public void Deactivate(EffectInstance effectInstance)
        {
            effectInstance.Effect.Deactivate(effectInstance);
            _effectInstances.Remove(effectInstance);
        }
        
        public void Tick()
        {
            foreach (EffectInstance effectInstance in _effectInstances.ToList())
            {
                if (effectInstance.StillActive)
                {
                    effectInstance.Apply();
                }
                else
                {
                    Deactivate(effectInstance);
                }
            }
        }
    }
}