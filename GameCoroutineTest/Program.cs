using System;

namespace GameCoroutineTest
{
    /// <summary>
    /// 程序主类，负责启动游戏
    /// </summary>
    class Program
    {
        /// <summary>
        /// 程序入口点
        /// </summary>
        /// <param name="args">命令行参数</param>
        static void Main(string[] args)
        {
            Console.WriteLine("===== 游戏协程模拟 =====");
            Console.WriteLine("控制说明:");
            Console.WriteLine("WASD - 移动角色");
            Console.WriteLine("空格 - 使用技能");
            Console.WriteLine("L - 加载场景");
            Console.WriteLine("Q - 退出游戏");
            Console.WriteLine("=====================");
            Console.WriteLine();

            // 初始化游戏
            var game = new Game();
            game.Initialize();

            // 游戏主循环
            game.Run();

            Console.WriteLine("游戏结束！");
        }
    }
}