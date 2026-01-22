using MiniPool.Synchronization;

namespace MiniPool
{
    internal class Program
    {
        static void Main()
        {
            var ctx = new SyncContext(workerCount: 4);

            ThreadPool.QueueUserWorkItem(_ =>
            {
                for (int i = 0; i < 50; i++)
                {
                    ctx.Post(() =>
                    {
                        Console.WriteLine($"Task A on thread: {Thread.CurrentThread.ManagedThreadId}");

                        ctx.Post(() =>
                        {
                            Console.WriteLine($"Nested A on thread: {Thread.CurrentThread.ManagedThreadId}");
                        });
                    });
                }
            });

            Console.WriteLine("Press any key to post more tasks...");
            Console.ReadKey();

            for (int i = 0; i < 50; i++)
            {
                ctx.Post(() =>
                {
                    Console.WriteLine($"Task B on thread: {Thread.CurrentThread.ManagedThreadId}");

                    ctx.Post(() =>
                    {
                        Console.WriteLine($"Nested B on thread: {Thread.CurrentThread.ManagedThreadId}");
                    });
                });
            }

            Console.WriteLine("Press any key to stop...");
            Console.ReadKey();
            
            ctx.Dispose();

            Console.WriteLine("Finished");
            Console.ReadKey();
        }
    }
}