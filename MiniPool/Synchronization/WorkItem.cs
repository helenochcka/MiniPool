namespace MiniPool.Synchronization
{
    internal readonly struct WorkItem
    {
        public readonly Action Action;

        public WorkItem(Action action)
        {
            Action = action ?? throw new ArgumentNullException(nameof(action));
        }
    }
}