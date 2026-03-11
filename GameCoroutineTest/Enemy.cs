using System;

namespace GameCoroutineTest
{
    /// <summary>
    /// 敌人类，负责敌人的位置和AI行为
    /// </summary>
    class Enemy
    {
        /// <summary>
        /// 敌人的X坐标
        /// </summary>
        public float X { get; private set; }

        /// <summary>
        /// 敌人的Y坐标
        /// </summary>
        public float Y { get; private set; }

        private Random _random;

        /// <summary>
        /// 构造函数，初始化敌人位置和随机数生成器
        /// </summary>
        public Enemy()
        {
            _random = new Random();
            ResetPosition();
        }

        /// <summary>
        /// 重置敌人位置到初始位置
        /// </summary>
        public void ResetPosition()
        {
            X = 18;
            Y = 8;
        }

        /// <summary>
        /// 随机移动敌人
        /// </summary>
        public void MoveRandom()
        {
            int direction = _random.Next(4);
            switch (direction)
            {
                case 0: // 上
                    if (Y > 0) Y--;
                    break;
                case 1: // 左
                    if (X > 0) X--;
                    break;
                case 2: // 下
                    if (Y < 9) Y++;
                    break;
                case 3: // 右
                    if (X < 19) X++;
                    break;
            }
        }

        /// <summary>
        /// 远离目标位置移动敌人
        /// </summary>
        /// <param name="targetX">目标X坐标</param>
        /// <param name="targetY">目标Y坐标</param>
        public void MoveAwayFrom(float targetX, float targetY)
        {
            // 计算远离目标的方向
            if (Math.Abs(X - targetX) > Math.Abs(Y - targetY))
            {
                if (X > targetX && X < 19)
                    X++;
                else if (X < targetX && X > 0)
                    X--;
            }
            else
            {
                if (Y > targetY && Y < 9)
                    Y++;
                else if (Y < targetY && Y > 0)
                    Y--;
            }
        }

        /// <summary>
        /// 更新敌人状态
        /// </summary>
        public void Update()
        {
            // 敌人状态更新
        }
    }
}