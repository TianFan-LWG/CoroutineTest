using System;

namespace CoroutineLibrary
{
    public class CoroutineWaitStateR<TResult> : ICoroutineWait
    {
        private bool _isLock;
        public TResult Result { get; private set; }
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
            Result = default(TResult);
        }

        public void Release(TResult result)
        {
            Result = result;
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
        public TResult Result { get; private set; }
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
            Result = default(TResult);
            Arg = arg;
        }

        public void Release(TResult result)
        {
            Result = result;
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