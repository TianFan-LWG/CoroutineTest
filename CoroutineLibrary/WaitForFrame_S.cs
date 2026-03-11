using System;

namespace CoroutineLibrary
{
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
}