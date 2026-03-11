using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace CoroutineLibrary
{
    /// <summary>
    /// 协程助手，或许只想启动一个协程不需要继承协程类，且会在不同线程启动
    /// </summary>
    public static class CoroutineHelper
    {
        private static ConcurrentDictionary<int, LinkedList<Coroutine>> _CoroutinesDictionary;
        private static ConcurrentQueue<Coroutine> _CoroutinePool;

        static CoroutineHelper()
        {
            _CoroutinesDictionary = new ConcurrentDictionary<int, LinkedList<Coroutine>>();
            _CoroutinePool = new ConcurrentQueue<Coroutine>();
        }

        public static Coroutine GetCoroutine(IEnumerable enumerable, DateTime startTime)
        {
            if (_CoroutinePool.TryDequeue(out var coroutine))
            {
                coroutine.Reset(enumerable, startTime);
            }
            else
            {
                coroutine = new Coroutine(enumerable, startTime);
            }
            return coroutine;
        }

        public static LinkedList<Coroutine> GetThreadCoroutines(int threadID)
        {
            LinkedList<Coroutine> coroutines;
            if (_CoroutinesDictionary.TryGetValue(threadID, out coroutines))
            {
                return coroutines;
            }

            return null;
        }

        /// <summary>
        /// 更新所有协程
        /// </summary>
        /// <param name="threadID">线程ID</param>
        public static void UpdateCoroutines(int threadID)
        {
            if (!_CoroutinesDictionary.TryGetValue(threadID, out var coroutines))
            {
                return;
            }
            LinkedListNode<Coroutine> node = coroutines.First;
            while (node != null)
            {
                node.Value.Update();
                if (node.Value.Finish)
                {
                    var t = node;
                    node = node.Next;
                    coroutines.Remove(t);
                    _CoroutinePool.Enqueue(t.Value);
                }
                else
                {
                    node = node.Next;
                }
            }
        }

        public static void UpdateCoroutines()
        {
            UpdateCoroutines(Thread.CurrentThread.ManagedThreadId);
        }

        public static void UpdateCoroutines(LinkedList<Coroutine> coroutines)
        {
            if (coroutines == null)
            {
                return;
            }
            LinkedListNode<Coroutine> node = coroutines.First;
            while (node != null)
            {
                node.Value.Update();
                if (node.Value.Finish)
                {
                    var t = node;
                    node = node.Next;
                    coroutines.Remove(t);
                    _CoroutinePool.Enqueue(t.Value);
                }
                else
                {
                    node = node.Next;
                }
            }
        }

        /// <summary>
        /// 创建一个协程并自动添加到协程列表中
        /// </summary>
        /// <param name="threadID">线程ID</param>
        /// <param name="enumerable">迭代器</param>
        /// <param name="waitSeconds">多少秒后开始执行</param>
        /// <param name="name">协程名字</param>
        /// <returns>协程实列</returns>
        public static Coroutine StartCoroutine(int threadID, IEnumerable enumerable, double waitSeconds = 0, string name = null)
        {
            if (!_CoroutinesDictionary.TryGetValue(threadID, out var coroutines))
            {
                coroutines = new LinkedList<Coroutine>();
                if (!_CoroutinesDictionary.TryAdd(threadID, coroutines))
                {
                    return null;
                }
            }
            Coroutine coroutine = GetCoroutine(enumerable, DateTime.Now.AddSeconds(waitSeconds));
            coroutine.Name = name;
            coroutine.OwnerThreadID = threadID;
            coroutines.AddLast(coroutine);
            return coroutine;
        }
        public static Coroutine StartCoroutine(int threadID, IEnumerable enumerable, DateTime startTime, string name = null)
        {
            if (!_CoroutinesDictionary.TryGetValue(threadID, out var coroutines))
            {
                coroutines = new LinkedList<Coroutine>();
                if (!_CoroutinesDictionary.TryAdd(threadID, coroutines))
                {
                    return null;
                }
            }
            Coroutine coroutine = GetCoroutine(enumerable, startTime);
            coroutine.Name = name;
            coroutine.OwnerThreadID = threadID;
            coroutines.AddLast(coroutine);
            return coroutine;
        }
        public static Coroutine StartCoroutine(int threadID, IEnumerable enumerable, string name = null)
        {
            return StartCoroutine(threadID, enumerable, DateTime.Now, name);
        }
        public static Coroutine StartCoroutine(int threadID, IEnumerable enumerable, TimeSpan waitTime, string name = null)
        {
            if (!_CoroutinesDictionary.TryGetValue(threadID, out var coroutines))
            {
                coroutines = new LinkedList<Coroutine>();
                if (!_CoroutinesDictionary.TryAdd(threadID, coroutines))
                {
                    return null;
                }
            }
            Coroutine coroutine = GetCoroutine(enumerable, DateTime.Now + waitTime);
            coroutine.Name = name;
            coroutine.OwnerThreadID = threadID;
            coroutines.AddLast(coroutine);
            return coroutine;
        }
        public static Coroutine StartCoroutine(IEnumerable enumerable, double waitSeconds = 0, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, enumerable, waitSeconds, name);
        }
        public static Coroutine StartCoroutine(IEnumerable enumerable, DateTime startTime, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, enumerable, startTime, name);
        }
        public static Coroutine StartCoroutine(IEnumerable enumerable, TimeSpan waitTime, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, enumerable, waitTime, name);
        }
        // action
        public static Coroutine StartCoroutine(int threadID, Action action, double waitSeconds = 0, string name = null)
        {
            return StartCoroutine(threadID, StartActionHelper(action), waitSeconds, name);
        }
        public static Coroutine StartCoroutine(Action action, double waitSeconds = 0, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, StartActionHelper(action), waitSeconds, name);
        }
        public static Coroutine StartCoroutine(int threadID, Action action, DateTime startTime, string name = null)
        {
            return StartCoroutine(threadID, StartActionHelper(action), startTime, name);
        }
        public static Coroutine StartCoroutine(Action action, DateTime startTime, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, StartActionHelper(action), startTime, name);
        }
        public static Coroutine StartCoroutine(int threadID, Action action, TimeSpan waitTime, string name = null)
        {
            return StartCoroutine(threadID, StartActionHelper(action), waitTime, name);
        }
        public static Coroutine StartCoroutine(Action action, TimeSpan waitTime, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, StartActionHelper(action), waitTime, name);
        }

        //action T

        public static Coroutine StartCoroutine<T>(int threadID, Action<T> action, T arg, double waitSeconds = 0, string name = null)
        {
            return StartCoroutine(threadID, StartActionHelper(action, arg), waitSeconds, name);
        }
        public static Coroutine StartCoroutine<T>(Action<T> action, T arg, double waitSeconds = 0, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, StartActionHelper(action, arg), waitSeconds, name);
        }
        public static Coroutine StartCoroutine<T>(int threadID, Action<T> action, T arg, DateTime startTime, string name = null)
        {
            return StartCoroutine(threadID, StartActionHelper(action, arg), startTime, name);
        }
        public static Coroutine StartCoroutine<T>(Action<T> action, T arg, DateTime startTime, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, StartActionHelper(action, arg), startTime, name);
        }
        public static Coroutine StartCoroutine<T>(int threadID, Action<T> action, T arg, TimeSpan waitTime, string name = null)
        {
            return StartCoroutine(threadID, StartActionHelper(action, arg), waitTime, name);
        }
        public static Coroutine StartCoroutine<T>(Action<T> action, T arg, TimeSpan waitTime, string name = null)
        {
            return StartCoroutine(Thread.CurrentThread.ManagedThreadId, StartActionHelper(action, arg), waitTime, name);
        }

        private static IEnumerable StartActionHelper(Action action)
        {
            yield return WaitForFrame.Build(1);
            action?.Invoke();
        }
        private static IEnumerable StartActionHelper<T>(Action<T> action, T arg)
        {
            yield return WaitForFrame.Build(1);
            action?.Invoke(arg);
        }

        /// <summary>
        /// 添加一个手动创建的协程
        /// </summary>
        /// <param name="threadID">线程ID</param>
        /// <param name="coroutine">协程实列</param>
        public static void AddCoroutine(int threadID, Coroutine coroutine)
        {
            if (!_CoroutinesDictionary.TryGetValue(threadID, out var coroutines))
            {
                coroutines = new LinkedList<Coroutine>();
                if (!_CoroutinesDictionary.TryAdd(threadID, coroutines))
                {
                    return;
                }
            }
            coroutines.AddLast(coroutine);
        }

        public static void AddCoroutine(Coroutine coroutine)
        {
            AddCoroutine(Thread.CurrentThread.ManagedThreadId, coroutine);
        }

        /// <summary>
        /// 结束第一个匹配名字的协程，必须事先命名
        /// </summary>
        /// <param name="threadID">线程ID</param>
        /// <param name="name">名字</param>
        public static Coroutine StopCoroutine(int threadID, string name)
        {
            if (string.IsNullOrEmpty(name)) return null;

            if (!_CoroutinesDictionary.TryGetValue(threadID, out var coroutines))
            {
                return null;
            }

            LinkedListNode<Coroutine> node = coroutines.First;
            while (node != null)
            {
                if (node.Value.Name.Equals(name))
                {
                    coroutines.Remove(node);
                    return node.Value;
                }
                node = node.Next;
            }

            return null;
        }

        public static Coroutine StopCoroutine(string name)
        {
            return StopCoroutine(Thread.CurrentThread.ManagedThreadId, name);
        }

        /// <summary>
        /// 结束所有协程,释放资源
        /// </summary>
        /// <param name="threadID">线程ID</param>
        public static void StopAllCoroutine(int threadID)
        {
            if (_CoroutinesDictionary.TryRemove(threadID, out var coroutines))
            {
                foreach (var coroutine in coroutines)
                {
                    _CoroutinePool.Enqueue(coroutine);
                }
                coroutines.Clear();
            }
        }

        public static void StopAllCoroutine()
        {
            StopAllCoroutine(Thread.CurrentThread.ManagedThreadId);
        }
    }
}