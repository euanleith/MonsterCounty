namespace MonsterCounty.Utilities
{
    /// <summary>
    /// It would typically be cleaner to define these as separate classes which extend Resource,
    /// but this approach (enum + switch) is cleaner in the editor.
    /// </summary>
    public enum Operation
    {
        Add,
        Subtract
    }

    public static class OperationUtilities
    {
        public static int ApplyOperation(Operation operation, int x, int y)
        {
            return operation switch
            {
                Operation.Subtract => x - y,
                _ => x + y
            };
        }
    }
}