using System;
using System.Collections;

namespace CoroutineLibrary
{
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
        private CoroutineEnumerator _Enumerator;
        /// <summary>
        /// 是否已结束
        /// </summary>
        public bool Finish { get; private set; }

        public Coroutine(IEnumerable enumerable, DateTime startTime)
        {
            _Enumerator = new CoroutineEnumerator(enumerable);
            _Wait = new WaitForTime_S(startTime);
            OwnerThreadID = -1;
        }

        public void Reset(IEnumerable enumerable, DateTime startTime)
        {
            Name = null;
            Finish = false;
            OwnerThreadID = -1;
            _Enumerator?.Dispose();
            _Enumerator = new CoroutineEnumerator(enumerable);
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
                    _Enumerator = new CoroutineEnumerator(enumerable, _Enumerator);
                    _Wait = new WaitForFrame_S(1);
                }
            }
            else if(_Enumerator.ToNextNode(out CoroutineEnumerator nextNode))
            {
                _Enumerator = nextNode;
                _Wait = new WaitForFrame_S(1);
            }
            else
            {
                _Enumerator.Dispose();
                Finish = true;
            }
        }
    }
}