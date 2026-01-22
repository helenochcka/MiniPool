using System.Collections.Concurrent;

namespace MiniPool.Synchronization
{
    public sealed class SyncContext : SynchronizationContext, IDisposable
    {
        private readonly ConcurrentQueue<WorkItem> _queue = new();
        private readonly SemaphoreSlim _signal = new(0);
        private readonly Thread[] _threads;

        public SyncContext(int workerCount)
        {
            if (workerCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(workerCount));
            
            _threads = new Thread[workerCount];

            for (int i = 0; i < workerCount; i++)
            {
                _threads[i] = new Thread(ThreadBody)
                {
                    IsBackground = true,
                    Name = $"Worker#{i + 1}"
                };
                _threads[i].Start();
            }
        }

        public void Post(Action action)
        {
            _queue.Enqueue(new WorkItem(action));
            _signal.Release();
        }

        public override void Post(SendOrPostCallback d, object? state)
        {
            if (d == null) throw new ArgumentNullException(nameof(d));
            Post(() => d(state));
        }

        private void ThreadBody()
        {
            SetSynchronizationContext(this);

            Console.WriteLine(
                $"Started worker thread: {Thread.CurrentThread.ManagedThreadId}");

            while (true)
            {
                _signal.Wait();

                if (_queue.TryDequeue(out var item))
                {
                    if (ReferenceEquals(item.Action, _stopAction))
                        break;

                    item.Action();
                }
            }

            Console.WriteLine(
                $"Worker thread stopped: {Thread.CurrentThread.ManagedThreadId}");
        }

        private readonly Action _stopAction = () => { };
        public void Dispose()
        {
            for (int i = 0; i < _threads.Length; i++)
            {
                Post(_stopAction);
            }

            foreach (var thread in _threads)
            {
                thread.Join();
            }

            _signal.Dispose();
        }
    }
}
