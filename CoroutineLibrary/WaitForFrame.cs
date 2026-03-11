using System;

namespace CoroutineLibrary
{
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
}