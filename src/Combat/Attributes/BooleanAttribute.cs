namespace MonsterCounty.Combat.Attributes
{
    public interface IBooleanModifiable
    {
        void Apply();
        void Clear();
    }
    
    public partial class BooleanAttribute : Attribute<bool>, IBooleanModifiable
    {
        public void Apply()
        {
            CurrentValue = true;
        }

        public void Clear()
        {
            CurrentValue = false;
        }
    }
}