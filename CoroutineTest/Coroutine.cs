using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CoroutineTest
{

    #region 自定义携程控制类型

    public interface ICoroutineWait
    {
        bool Wait();
    }
    //按时间等待
    public sealed class WaitForTime : ICoroutineWait
    {
        private DateTime _Time;
        public WaitForTime(double seconds)
        {
            _Time = DateTime.Now.AddSeconds(seconds);
        }
        public WaitForTime(DateTime time)
        {
            _Time = time;
        }
        public bool Wait()
        {
            return _Time > DateTime.Now;
        }
    }
    //按帧等待
    public sealed class WaitForEndOfFrame : ICoroutineWait
    {
        private long _Frame;
        public WaitForEndOfFrame(int frame)
        {
            _Frame = frame;
        }

        public bool Wait()
        {
            return _Frame-- > 0;
        }
    }
    //异步等待
    public sealed class WaitAsync : ICoroutineWait
    {
        private Task _Task;
        private Action<Task> _CompletedCallbackAction;
        public WaitAsync(Task task)
        {
            _Task = task;
        }
        public bool Wait()
        {
            bool wait = _Task != null && !_Task.IsCompleted;
            if(!wait)
            {
                _CompletedCallbackAction?.Invoke(_Task);
            }
            return wait;
        }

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
    public sealed class WaitAsync<T> : ICoroutineWait
    {
        private Task<T> _Task;
        private Action<Task<T>> _CompletedCallbackAction;
        public T Result => _Task.Result;
        public WaitAsync(Task<T> task)
        {
            _Task = task;
        }
        public bool Wait()
        {
            bool wait = _Task != null && !_Task.IsCompleted;
            if(!wait)
            {
                _CompletedCallbackAction?.Invoke(_Task);
            }
            return wait;
        }

        public WaitAsync<T> CompletedCallback(Action<Task<T>> action)
        {
            _CompletedCallbackAction = action;
            return this;
        }

        public static implicit operator WaitAsync<T>(Task<T> task)
        {
            return new WaitAsync<T>(task);
        }
    }
    #endregion

    /// <summary>
    /// 协程实现类
    /// 一个操作系统下可以执行多个进程，一个进程可执行多个线程，一个线程可以执行多个协程
    /// 我们知道多个线程相对独立，有自己的上下文，切换受系统控制；
    /// 而协程也相对独立，有自己的上下文，但是其切换由自己控制，由当前协程切换到其他协程由当前协程来控制。
    /// </summary>
    public class Coroutine
    {
        public string Name { get; set; }
        private ICoroutineWait _Wait;
        private IEnumerator _Enumerator;
        public bool Finish { get; private set; }
        public Coroutine(IEnumerable enumerable,DateTime startTime)
        {
            _Enumerator = enumerable.GetEnumerator();
            _Wait = new WaitForTime(startTime);
        }

        public void Update()
        {
            if(Finish || _Wait != null && _Wait.Wait())
                return;

            if(_Enumerator.MoveNext())
            {
                _Wait = _Enumerator.Current as ICoroutineWait;
            }
            else
            {
                Finish = true;
            }
        }
    }

    /// <summary>
    /// 协程对象基类
    /// </summary>
    public abstract class CoroutineObject
    {
        private static HashSet<CoroutineObject> CoroutineObjects = new HashSet<CoroutineObject>();
        protected CoroutineObject()
        {
            CoroutineObjects.Add(this);//收集子类对象
        }

        //释放资源
        public void Relese()
        {
            CoroutineObjects.Remove(this);
            Coroutines.Clear();
        }
        //独立更新,需要手动调用UpdateCoroutines
        public void Distinct()
        {
            CoroutineObjects.Remove(this);
        }

        //更新所有子类对象
        public static void UpdateObjects()
        {
            foreach(var obj in CoroutineObjects)
            {
                obj.UpdateCoroutines();//调用子类对象的更新方法
            }
        }



        #region 更新和创建协程

        private LinkedList<Coroutine> Coroutines = new LinkedList<Coroutine>();
        /// <summary>
        /// 更新协程
        /// </summary>
        protected void UpdateCoroutines()
        {
            LinkedListNode<Coroutine> node = Coroutines.First;
            while(node != null)
            {
                node.Value.Update();
                if(node.Value.Finish)
                {
                    var t = node;
                    node = node.Next;
                    Coroutines.Remove(t);
                }
                else
                {
                    node = node.Next;
                }

            }
        }

        //创建一个协程并自动添加到协程列表中
        public Coroutine StartCoroutine(IEnumerable enumerable,double waitSeconds = 0)
        {
            Coroutine coroutine = new Coroutine(enumerable,DateTime.Now.AddSeconds(waitSeconds));
            Coroutines.AddLast(coroutine);
            return coroutine;
        }

        //添加一个手动创建的协程
        public void AddCoroutine(Coroutine coroutine)
        {
            Coroutines.AddLast(coroutine);
        }

        //结束第一个匹配名字的协程，必须事先命名
        public void StopCoroutine(string name)
        {
            if(string.IsNullOrEmpty(name)) return;
            LinkedListNode<Coroutine> node = Coroutines.First;
            while(node != null)
            {
                if(node.Value.Name.Equals(name))
                {
                    Coroutines.Remove(node);
                    return;
                }
                node = node.Next;
            }
        }

        //结束所有协程
        public void StopAllCoroutine()
        {
            Coroutines.Clear();
        }

        #endregion


    }

    public class MyClass : CoroutineObject
    {
        public void Start()
        {
            StartCoroutine(Func());
            StartCoroutine(Func3());
        }

        IEnumerable Func()
        {
            Console.WriteLine("Func：开始执行协程。。。。");
            Console.WriteLine("Func：等待两秒。。。。");
            yield return new WaitForTime(2);
            Console.WriteLine("Func：两秒时间到，再等待100帧后结束。。。。");
            yield return new WaitForEndOfFrame(100);
            Console.WriteLine("Func：协程结束。。。。");
            Console.WriteLine("Func：创建循环协程，并在15秒后开始执行。。。。");
            //协程套协程
            StartCoroutine(Func1(),15);
        }

        IEnumerable Func1()
        {
            Console.WriteLine("Func1：开始循环协程,循环执行10次。。。");
            int count = 1;
            while(true)
            {
                Console.WriteLine("Func1：当前系统时间：{0},协程执行次数：{1}",DateTime.Now,count++);
                if(count > 10)
                {
                    Console.WriteLine("Func1：协程执行10次退出");
                    break;
                }
                yield return new WaitForTime(1);
            }
        }

        async Task<int> Func2()
        {
            var r = await Task.Run(() => { Thread.Sleep(10000); return 666; });
            return r;
        }

        IEnumerable Func3()
        {
            Console.WriteLine("Func3：等待异步执行。。。");
            yield return new WaitAsync<int>(Func2()).CompletedCallback(t =>
            {
                Console.WriteLine("Func3：拿到异步执行结果：{0}",t.Result);
            });

            Console.WriteLine("Func3：异步执行完成。。。");
        }

    }
}
