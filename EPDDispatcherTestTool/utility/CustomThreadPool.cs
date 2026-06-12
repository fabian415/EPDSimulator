using System;
using System.Collections.Concurrent;
using System.Threading;

namespace EPDDispatcherTestTool.utility
{
    public class CustomThreadPool
    {
        private readonly int poolSize;
        private readonly BlockingCollection<Action> taskQueue = new BlockingCollection<Action>();
        private readonly Thread[] threads;

        public CustomThreadPool(int poolSize)
        {
            this.poolSize = poolSize;
            threads = new Thread[poolSize];

            for (int i = 0; i < poolSize; i++)
            {
                threads[i] = new Thread(Worker) { IsBackground = true };
                threads[i].Start();
            }
        }

        public void Execute(Action action)
        {
            taskQueue.Add(action);
        }

        private void Worker()
        {
            foreach (var action in taskQueue.GetConsumingEnumerable())
            {
                action.Invoke();
            }
        }

        public void Shutdown()
        {
            taskQueue.CompleteAdding();
            foreach (var thread in threads)
            {
                thread.Join();
            }
        }
    }
}
