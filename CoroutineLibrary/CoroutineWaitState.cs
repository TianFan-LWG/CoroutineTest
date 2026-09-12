using System;

namespace CoroutineLibrary
{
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
}