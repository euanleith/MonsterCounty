using MonsterCounty.Actor.Controllers;

namespace MonsterCounty.Combat.Attributes
{
    public interface ICombatControllerModifiable
    {
        void Apply(CombatController source);
    }
    
    public partial class CombatControllerAttribute : Attribute<CombatController>, ICombatControllerModifiable
    {
        public void Apply(CombatController combatController)
        {
            CurrentValue = combatController;
        }
    }
}