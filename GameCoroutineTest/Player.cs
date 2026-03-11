using System;

namespace GameCoroutineTest
{
    /// <summary>
    /// 玩家类，负责玩家的位置和状态管理
    /// </summary>
    class Player
    {
        /// <summary>
        /// 玩家的X坐标
        /// </summary>
        public float X { get; private set; }

        /// <summary>
        /// 玩家的Y坐标
        /// </summary>
        public float Y { get; private set; }

        /// <summary>
        /// 技能是否在冷却中
        /// </summary>
        public bool IsSkillInCooldown { get; set; }

        /// <summary>
        /// 构造函数，初始化玩家位置
        /// </summary>
        public Player()
        {
            ResetPosition();
            IsSkillInCooldown = false;
        }

        /// <summary>
        /// 重置玩家位置到初始位置
        /// </summary>
        public void ResetPosition()
        {
            X = 1;
            Y = 1;
        }

        /// <summary>
        /// 向上移动玩家
        /// </summary>
        public void MoveUp()
        {
            if (Y > 0)
                Y--;
        }

        /// <summary>
        /// 向左移动玩家
        /// </summary>
        public void MoveLeft()
        {
            if (X > 0)
                X--;
        }

        /// <summary>
        /// 向下移动玩家
        /// </summary>
        public void MoveDown()
        {
            if (Y < 9)
                Y++;
        }

        /// <summary>
        /// 向右移动玩家
        /// </summary>
        public void MoveRight()
        {
            if (X < 19)
                X++;
        }

        /// <summary>
        /// 更新玩家状态
        /// </summary>
        public void Update()
        {
            // 玩家状态更新
        }
    }
}