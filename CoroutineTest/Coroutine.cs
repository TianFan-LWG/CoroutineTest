using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PressureTest
{
    #region 自定义协程控制类型

    public interface ICoroutineWait
    {
        bool Wait();
    }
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

    /// <summary>
    /// 按时间等待,简易版
    /// </summary>
    public sealed class WaitForTime_S : ICoroutineWait
    {
        private DateTime _Time;
        public WaitForTime_S(double seconds)
        {
            _Time = DateTime.Now.AddSeconds(seconds);
        }

        public WaitForTime_S(DateTime time)
        {
            _Time = time;
        }

        public bool Wait()
        {
            return _Time > DateTime.Now;
        }
    }
    /// <summary>
    /// 按时间等待,回收版
    /// </summary>
    public sealed class WaitForTime : CoroutineWaitBase<WaitForTime>
    {
        private DateTime _Time;
        public WaitForTime()
        {

        }
        public WaitForTime(double seconds)
        {
            _Time = DateTime.Now.AddSeconds(seconds);
        }

        public WaitForTime(DateTime time)
        {
            _Time = time;
        }

        public override bool Wait()
        {
            if (_Time > DateTime.Now)
            {
                return true;
            }
            Recycle();
            return false;
        }

        public override WaitForTime Reset()
        {
            _Time = DateTime.MaxValue;
            return this;
        }

        public static WaitForTime Build(double seconds) => Build(DateTime.Now.AddSeconds(seconds));
        public static WaitForTime Build(DateTime time) => Build(w => w._Time = time);
    }

    /// <summary>
    /// 按帧等待,简易版
    /// </summary>
    public sealed class WaitForFrame_S : ICoroutineWait
    {
        private long _Frame;
        public WaitForFrame_S(int frame)
        {
            _Frame = frame;
        }

        public bool Wait()
        {
            return _Frame-- > 0;
        }
    }
    /// <summary>
    /// 按帧等待,回收版
    /// </summary>
    public sealed class WaitForFrame : CoroutineWaitBase<WaitForFrame>
    {
        private long _Frame;
        public WaitForFrame() { }
        public WaitForFrame(int frame)
        {
            _Frame = frame;
        }

        public override bool Wait()
        {
            if (_Frame-- > 0)
            {
                return true;
            }
            Recycle();
            return false;
        }

        public override WaitForFrame Reset()
        {
            _Frame = 0;
            return this;
        }
        public static WaitForFrame Build(int frame) => Build(w => w._Frame = frame);
    }

    /// <summary>
    /// 异步等待,普通回收版
    /// </summary>
    public sealed class WaitAsync : CoroutineWaitBase<WaitAsync>
    {
        private Task _Task;
        private Action<Task> _CompletedCallbackAction;

        public WaitAsync() { }
        public WaitAsync(Task task)
        {
            _Task = task;
        }

        public override bool Wait()
        {
            bool wait = _Task != null && !_Task.IsCompleted;
            if (!wait)
            {
                _CompletedCallbackAction?.Invoke(_Task);
                Recycle();
            }
            return wait;
        }

        public override WaitAsync Reset()
        {
            _Task = null;
            _CompletedCallbackAction = null;
            return this;
        }
        public static WaitAsync Build(Task task) => Build(w => w._Task = task);
        public WaitAsync CompletedCallback(Action<Task> action)
        {
            _CompletedCallbackAction = action;
            return this;
        }

        public static implicit operator WaitAsync(Task task)
        {
            return new WaitAsync(task);
        }
    }
    /// <summary>
    /// 异步等待,泛型回收版
    /// </summary>
    /// <typeparam name="T">异步返回值类型</typeparam>
    public sealed class WaitAsync<T> : CoroutineWaitBase<WaitAsync<T>>
    {
        private Task<T> _Task;
        private Action<Task<T>> _CompletedCallbackAction;
        public T Result => _Task.Result;

        public WaitAsync() { }
        public WaitAsync(Task<T> task)
        {
            _Task = task;
        }

        public override bool Wait()
        {
            bool wait = _Task != null && !_Task.IsCompleted;
            if (!wait)
            {
                _CompletedCallbackAction?.Invoke(_Task);
                Recycle();
            }
            return wait;
        }

        public override WaitAsync<T> Reset()
        {
            _Task = null;
            _CompletedCallbackAction = null;
            return this;
        }
        public static WaitAsync<T> Build(Task<T> task) => Build(w => w._Task = task);
        public WaitAsync<T> CompletedCallback(Action<Task<T>> action)
        {
            _CompletedCallbackAction = action;//需要协程结束时触发而不是异步完成时触发
            //_Task.ContinueWith(func);
            return this;
        }

        public static implicit operator WaitAsync<T>(Task<T> task)
        {
            return new WaitAsync<T>(task);
        }
    }

    /// <summary>
    /// 等待一个引用方法，直到返回为false
    /// </summary>
    public sealed class WaitFunc_S : ICoroutineWait
    {
        private readonly Func<bool> _func;
        public WaitFunc_S(Func<bool> func)
        {
            _func = func;
        }

        public bool Wait()
        {
            return _func();
        }
    }

    /// <summary>
    /// 等待一个引用方法，直到返回为false
    /// </summary>
    public sealed class WaitFunc : CoroutineWaitBase<WaitFunc>
    {
        private Func<bool> _func;
        static bool DefFunc() => false;
        public WaitFunc(Func<bool> func)
        {
            _func = func;
        }

        public WaitFunc()
        {
            _func = DefFunc;
        }

        public override bool Wait()
        {
            if (_func())
            {
                return true;
            }
            Recycle();
            return false;
        }

        public override WaitFunc Reset()
        {
            _func = DefFunc;
            return this;
        }
        public static WaitFunc Build(Func<bool> func) => Build(w => w._func = func);
    }

    /// <summary>
    /// 协程状态类，一致等待到解锁
    /// </summary>
    public class CoroutineWaitState : ICoroutineWait
    {
        private bool _isLock;
        private readonly DateTime _timeOut;
        public bool IsTimeOut { get; private set; }
        public CoroutineWaitState(DateTime timeOut)
        {
            _timeOut = timeOut;
        }

        public CoroutineWaitState() : this(DateTime.MaxValue)
        {
        }

        public CoroutineWaitState(TimeSpan timeOut) : this(DateTime.Now + timeOut)
        {
        }

        public void Lock()
        {
            _isLock = true;
        }

        public void Release()
        {
            _isLock = false;
        }

        public bool Wait()
        {
            if (DateTime.Now > _timeOut)
            {
                _isLock = false;
                IsTimeOut = true;
            }

            return _isLock;
        }
    }
    public class CoroutineWaitState<TArg> : ICoroutineWait
    {
        private bool _isLock;
        private readonly DateTime _timeOut;
        public bool IsTimeOut { get; private set; }
        public TArg Arg { get; private set; }
        public CoroutineWaitState(DateTime timeOut)
        {
            _timeOut = timeOut;
        }

        public CoroutineWaitState() : this(DateTime.MaxValue)
        {
        }

        public CoroutineWaitState(TimeSpan timeOut) : this(DateTime.Now + timeOut)
        {
        }

        public void Lock(TArg arg)
        {
            _isLock = true;
            Arg = arg;
        }

        public void Release()
        {
            _isLock = false;
        }

        public bool Wait()
        {
            if (DateTime.Now > _timeOut)
            {
                _isLock = false;
                IsTimeOut = true;
            }

            return _isLock;
        }
    }
    public class CoroutineWaitStateR<TResult> : ICoroutineWait
    {
        private bool _isLock;
        public TResult Data { get; private set; }
        private readonly DateTime _timeOut;
        public bool IsTimeOut { get; private set; }
        public CoroutineWaitStateR(DateTime timeOut)
        {
            _timeOut = timeOut;
        }

        public CoroutineWaitStateR() : this(DateTime.MaxValue)
        {
        }

        public CoroutineWaitStateR(TimeSpan timeOut) : this(DateTime.Now + timeOut)
        {
        }

        public void Lock()
        {
            _isLock = true;
            Data = default(TResult);
        }

        public void Release(TResult data)
        {
            Data = data;
            _isLock = false;
        }

        public bool Wait()
        {
            if (DateTime.Now > _timeOut)
            {
                _isLock = false;
                IsTimeOut = true;
            }

            return _isLock;
        }
    }

    public class CoroutineWaitStateR<TArg, TResult> : ICoroutineWait
    {
        private bool _isLock;
        public TArg Arg { get; private set; }
        public TResult Data { get; private set; }
        private readonly DateTime _timeOut;
        public bool IsTimeOut { get; private set; }
        public CoroutineWaitStateR(DateTime timeOut)
        {
            _timeOut = timeOut;
        }

        public CoroutineWaitStateR() : this(DateTime.MaxValue)
        {
        }

        public CoroutineWaitStateR(TimeSpan timeOut) : this(DateTime.Now + timeOut)
        {
        }

        public void Lock(TArg arg)
        {
            _isLock = true;
            Data = default(TResult);
            Arg = arg;
        }

        public void Release(TResult data)
        {
            Data = data;
            _isLock = false;
        }

        public bool Wait()
        {
            if (DateTime.Now > _timeOut)
            {
                _isLock = false;
                IsTimeOut = true;
            }

            return _isLock;
        }
    }

    #endregion 自定义协程控制类型

    /// <summary>
    /// 协程实现类
    /// 一个操作系统下可以执行多个进程，一个进程可执行多个线程，一个线程可以执行多个协程
    /// 多个线程相对独立，有自己的上下文，切换受系统控制；
    /// 而协程也相对独立，有自己的上下文，但是其切换由自己控制，由当前协程切换到其他协程由当前协程来控制。
    /// </summary>
    public class Coroutine
    {
        /// <summary>
        /// 名字
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 所属线程ID
        /// </summary>
        public int OwnerThreadID { get; set; }
        private ICoroutineWait _Wait;
        private IEnumerator _Enumerator;
        /// <summary>
        /// 是否已结束
        /// </summary>
        public bool Finish { get; private set; }

        public Coroutine(IEnumerable enumerable, DateTime startTime)
        {
            _Enumerator = enumerable.GetEnumerator();
            _Wait = new WaitForTime_S(startTime);
            OwnerThreadID = -1;
        }

        public void Reset(IEnumerable enumerable, DateTime startTime)
        {
            Name = null;
            Finish = false;
            OwnerThreadID = -1;
            _Enumerator = enumerable.GetEnumerator();
            _Wait = new WaitForTime_S(startTime);
        }

        public void Update()
        {
            if (Finish || _Wait != null && _Wait.Wait())
                return;

            if (_Enumerator.MoveNext())
            {
                _Wait = _Enumerator.Current as ICoroutineWait;
                if (_Wait == null && _Enumerator.Current is IEnumerable enumerable)
                {
                    _Enumerator = enumerable.GetEnumerator();
                    _Wait = new WaitForFrame_S(1);
                }
            }
            else
            {
                Finish = true;
            }
        }
    }

    /// <summary>
    /// 协程对象基类
    /// (单线程,所有CoroutineObject对象必须在调用UpdateObjects()的线程下，除了独立更新对象)
    /// </summary>
    public class CoroutineObject
    {
        /// <summary>
        /// 释放资源
        /// </summary>
        public void Relese()
        {
            _Coroutines.Clear();
        }

        #region 更新和创建协程

        protected LinkedList<Coroutine> _Coroutines = new LinkedList<Coroutine>();

        /// <summary>
        /// 更新所有协程
        /// </summary>
        protected virtual void UpdateCoroutines()
        {
            LinkedListNode<Coroutine> node = _Coroutines.First;
            while (node != null)
            {
                node.Value.Update();
                if (node.Value.Finish)
                {
                    var t = node;
                    node = node.Next;
                    //修复协程对象自身调用Relese后移除出错
                    if (_Coroutines.Count > 0)
                    {
                        _Coroutines.Remove(t);
                    }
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
        /// <param name="enumerable">迭代器</param>
        /// <param name="waitSeconds">多少秒后开始执行</param>
        /// <returns></returns>
        public Coroutine StartCoroutine(IEnumerable enumerable, double waitSeconds = 0)
        {
            Coroutine coroutine = new Coroutine(enumerable, DateTime.Now.AddSeconds(waitSeconds));
            _Coroutines.AddLast(coroutine);
            return coroutine;
        }

        /// <summary>
        /// 添加一个手动创建的协程
        /// </summary>
        /// <param name="coroutine">协程实列</param>
        public virtual void AddCoroutine(Coroutine coroutine)
        {
            _Coroutines.AddLast(coroutine);
        }

        /// <summary>
        /// 结束第一个匹配名字的协程，必须事先命名
        /// </summary>
        /// <param name="name">名字</param>
        public virtual Coroutine StopCoroutine(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            LinkedListNode<Coroutine> node = _Coroutines.First;
            while (node != null)
            {
                if (node.Value.Name == name)
                {
                    _Coroutines.Remove(node);
                    return node.Value;
                }
                node = node.Next;
            }

            return null;
        }

        /// <summary>
        /// 结束所有协程
        /// </summary>
        public virtual void StopAllCoroutine()
        {
            _Coroutines.Clear();
        }

        #endregion 更新和创建协程
    }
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