using System;
using System.Threading.Tasks;

namespace CoroutineLibrary
{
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
}