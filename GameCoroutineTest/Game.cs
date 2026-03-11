using System;
using System.Collections;
using CoroutineLibrary;

namespace GameCoroutineTest
{
    /// <summary>
    /// 游戏主类，负责游戏的初始化、运行和管理
    /// </summary>
    class Game : CoroutineObject
    {
        private Player _player;
        private Enemy _enemy;
        private bool _isRunning;
        private bool _isLoading;
        private int _frameCount;

        /// <summary>
        /// 初始化游戏
        /// </summary>
        public void Initialize()
        {
            _player = new Player();
            _enemy = new Enemy();
            _isRunning = true;
            _isLoading = false;
            _frameCount = 0;

            // 启动敌人AI
            StartCoroutine(EnemyAI());
        }

        /// <summary>
        /// 游戏主循环
        /// </summary>
        public void Run()
        {
            while (_isRunning)
            {
                // 处理输入
                HandleInput();

                // 更新游戏状态
                Update();

                // 渲染游戏
                Render();

                // 模拟帧间隔
                System.Threading.Thread.Sleep(100);
                _frameCount++;
            }
        }

        /// <summary>
        /// 处理键盘输入
        /// </summary>
        private void HandleInput()
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.W:
                        _player.MoveUp();
                        break;
                    case ConsoleKey.A:
                        _player.MoveLeft();
                        break;
                    case ConsoleKey.S:
                        _player.MoveDown();
                        break;
                    case ConsoleKey.D:
                        _player.MoveRight();
                        break;
                    case ConsoleKey.Spacebar:
                        if (!_player.IsSkillInCooldown)
                        {
                            StartCoroutine(UseSkill());
                        }
                        break;
                    case ConsoleKey.L:
                        if (!_isLoading)
                        {
                            StartCoroutine(LoadScene());
                        }
                        break;
                    case ConsoleKey.Q:
                        _isRunning = false;
                        break;
                }
            }
        }

        /// <summary>
        /// 更新游戏状态
        /// </summary>
        private void Update()
        {
            // 更新所有协程
            UpdateCoroutines();

            // 更新玩家状态
            _player.Update();

            // 更新敌人状态
            _enemy.Update();
        }

        /// <summary>
        /// 渲染游戏画面
        /// </summary>
        private void Render()
        {
            // 清屏
            Console.Clear();

            // 显示游戏信息
            Console.WriteLine("===== 游戏状态 =====");
            Console.WriteLine($"帧计数: {_frameCount}");
            Console.WriteLine($"玩家位置: ({_player.X}, {_player.Y})");
            Console.WriteLine($"敌人位置: ({_enemy.X}, {_enemy.Y})");
            Console.WriteLine($"技能冷却: {(_player.IsSkillInCooldown ? "冷却中" : "就绪")}");
            Console.WriteLine($"场景状态: {(_isLoading ? "加载中" : "正常")}");
            Console.WriteLine();

            // 显示控制说明
            Console.WriteLine("控制说明:");
            Console.WriteLine("WASD - 移动角色");
            Console.WriteLine("空格 - 使用技能");
            Console.WriteLine("L - 加载场景");
            Console.WriteLine("Q - 退出游戏");
            Console.WriteLine();

            // 渲染游戏世界
            RenderWorld();
        }

        /// <summary>
        /// 渲染游戏世界
        /// </summary>
        private void RenderWorld()
        {
            const int width = 20;
            const int height = 10;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (x == (int)_player.X && y == (int)_player.Y)
                    {
                        Console.Write("P");
                    }
                    else if (x == (int)_enemy.X && y == (int)_enemy.Y)
                    {
                        Console.Write("E");
                    }
                    else
                    {
                        Console.Write(".");
                    }
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// 使用技能的协程
        /// </summary>
        /// <returns>协程迭代器</returns>
        private System.Collections.IEnumerable UseSkill()
        {
            if(_player.IsSkillInCooldown)
            {
                Console.WriteLine("技能冷却中，无法使用！");
                yield break;
            }
            Console.WriteLine("使用技能！");
            _player.IsSkillInCooldown = true;

            // 技能效果
            yield return WaitForFrame.Build(1);
            Console.WriteLine("技能效果触发！");

            // 技能冷却
            yield return WaitForTime.Build(3.0);
            Console.WriteLine("技能冷却完成！");
            _player.IsSkillInCooldown = false;
        }

        /// <summary>
        /// 加载场景的协程
        /// </summary>
        /// <returns>协程迭代器</returns>
        private System.Collections.IEnumerable LoadScene()
        {
            _isLoading = true;
            Console.WriteLine("开始加载场景...");

            // 加载文件
            Console.WriteLine("开始加载文件...");
            var state = new CoroutineWaitStateR<bool>(TimeSpan.FromSeconds(10.0));
            state.Lock();
            StartCoroutine(LoadFile(state));
            yield return state;
            if (!state.Result || state.IsTimeOut)
            {
                Console.WriteLine("文件加载失败！");
                yield break;
            }
            Console.WriteLine("文件加载完成！");

            // 初始化场景
            Console.WriteLine("初始化场景...");
            yield return WaitForTime.Build(1.0);

            // 重置游戏状态
            _player.ResetPosition();
            _enemy.ResetPosition();

            Console.WriteLine("场景加载完成！");
            _isLoading = false;
        }

        /// <summary>
        /// 加载文件的协程
        /// </summary>
        /// <param name="state">等待状态对象，用于存储加载结果</param>
        /// <returns>协程迭代器</returns>
        private IEnumerable LoadFile(CoroutineWaitStateR<bool> state)
        {
            // 模拟加载过程
            for (int i = 0; i < 100; i += 10)
            {
                Console.WriteLine($"加载进度: {i}%");
                yield return WaitForTime.Build(0.5);
            }
            state.Release(true);
        }

        /// <summary>
        /// 敌人AI的协程
        /// </summary>
        /// <returns>协程迭代器</returns>
        private System.Collections.IEnumerable EnemyAI()
        {
            while (_isRunning)
            {
                // 巡逻
                yield return WaitForTime.Build(2.0);
                _enemy.MoveRandom();

                // 发现玩家
                if (Math.Abs(_enemy.X - _player.X) < 3 && Math.Abs(_enemy.Y - _player.Y) < 3)
                {
                    Console.WriteLine("敌人发现玩家！");
                    yield return WaitForFrame.Build(2);

                    // 攻击
                    Console.WriteLine("敌人发动攻击！");
                    yield return WaitForTime.Build(1.0);

                    // 撤退
                    Console.WriteLine("敌人撤退！");
                    _enemy.MoveAwayFrom(_player.X, _player.Y);
                    yield return WaitForTime.Build(1.5);
                }
            }
        }
    }
}