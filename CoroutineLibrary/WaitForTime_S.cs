using System;

namespace CoroutineLibrary
{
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
}