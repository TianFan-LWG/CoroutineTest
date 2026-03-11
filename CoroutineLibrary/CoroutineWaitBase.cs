using System;
using System.Collections.Concurrent;

namespace CoroutineLibrary
{
    public abstract class CoroutineWaitBase<T> : ICoroutineWait where T : class, ICoroutineWait, new()
    {
        protected static ConcurrentQueue<T> InstancePool = new ConcurrentQueue<T>();
        public static int PoolSize { get; set; } = 1024;
        protected CoroutineWaitBase() { }
        public abstract bool Wait();
        public abstract T Reset();
        public void Recycle()
        {
            if (InstancePool.Count < PoolSize)
                InstancePool.Enqueue(Reset());
        }
        protected static T Build(Action<T> action)
        {
            if (!InstancePool.TryDequeue(out var wait))
            {
                wait = new T();
            }

            action?.Invoke(wait);
            return wait;
        }

        public static void ClearPool()
        {
            while (InstancePool.TryDequeue(out _)) ;
        }
    }
}