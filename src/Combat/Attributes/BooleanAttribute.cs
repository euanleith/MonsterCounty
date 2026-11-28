namespace MonsterCounty.Combat.Attributes
{
    public interface IBooleanModifiable
    {
        void Apply();
    }
    
    public partial class BooleanAttribute : Attribute<bool>, IBooleanModifiable
    {
        public void Apply()
        {
            CurrentValue = true;
        }
    }
}