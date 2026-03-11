using System;

namespace CoroutineLibrary
{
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
}