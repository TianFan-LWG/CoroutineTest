using System;
using System.Threading.Tasks;
using CoroutineLibrary;

namespace CoroutineTest
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("开始测试协程库功能...");

            // 测试1: 基本协程功能
            Console.WriteLine("\n测试1: 基本协程功能");
            await TestBasicCoroutine();

            // 测试2: 等待时间
            Console.WriteLine("\n测试2: 等待时间");
            await TestWaitForTime();

            // 测试3: 等待帧
            Console.WriteLine("\n测试3: 等待帧");
            await TestWaitForFrame();

            // 测试4: 异步等待
            Console.WriteLine("\n测试4: 异步等待");
            await TestWaitAsync();

            // 测试5: 协程助手
            Console.WriteLine("\n测试5: 协程助手");
            await TestCoroutineHelper();

            Console.WriteLine("\n所有测试完成！");
            Console.ReadLine();
        }

        static async Task TestBasicCoroutine()
        {
            var obj = new CoroutineObject();
            var state = new TestState();

            obj.StartCoroutine(BasicCoroutine(state));

            // 模拟帧更新
            int frame = 0;
            while (!state.Completed && frame < 100)
            {
                obj.UpdateCoroutines();
                await Task.Delay(10);
                frame++;
            }
        }

        static System.Collections.IEnumerable BasicCoroutine(TestState state)
        {
            Console.WriteLine("协程开始");
            yield return new WaitForFrame_S(5);
            Console.WriteLine("等待5帧后");
            yield return new WaitForTime_S(1);
            Console.WriteLine("等待1秒后");
            state.Completed = true;
            Console.WriteLine("协程结束");
        }

        static async Task TestWaitForTime()
        {
            var obj = new CoroutineObject();
            var state = new TestState();

            obj.StartCoroutine(TimeCoroutine(state));

            // 模拟帧更新
            int frame = 0;
            while (!state.Completed && frame < 100)
            {
                obj.UpdateCoroutines();
                await Task.Delay(100);
                frame++;
            }
        }

        static System.Collections.IEnumerable TimeCoroutine(TestState state)
        {
            Console.WriteLine($"当前时间: {DateTime.Now:HH:mm:ss.fff}");
            yield return new WaitForTime(1.5); // 等待1.5秒
            Console.WriteLine($"1.5秒后: {DateTime.Now:HH:mm:ss.fff}");
            state.Completed = true;
        }

        static async Task TestWaitForFrame()
        {
            var obj = new CoroutineObject();
            var state = new FrameTestState();

            obj.StartCoroutine(FrameCoroutine(state));

            // 模拟帧更新
            int frame = 0;
            while (!state.Completed && frame < 100)
            {
                obj.UpdateCoroutines();
                await Task.Delay(10);
                frame++;
            }

            Console.WriteLine($"总共执行了 {state.FrameCount} 帧");
        }

        static System.Collections.IEnumerable FrameCoroutine(FrameTestState state)
        {
            Console.WriteLine("开始帧计数");
            while (state.FrameCount < 10)
            {
                state.FrameCount++;
                yield return new WaitForFrame_S(1);
            }
            state.Completed = true;
            Console.WriteLine("帧计数结束");
        }

        static async Task TestWaitAsync()
        {
            var obj = new CoroutineObject();
            var state = new TestState();

            obj.StartCoroutine(AsyncCoroutine(state));

            // 模拟帧更新
            int frame = 0;
            while (!state.Completed && frame < 100)
            {
                obj.UpdateCoroutines();
                await Task.Delay(10);
                frame++;
            }
        }

        static System.Collections.IEnumerable AsyncCoroutine(TestState state)
        {
            Console.WriteLine("开始异步操作");
            var task = Task.Delay(2000).ContinueWith(_ => Console.WriteLine("异步操作完成"));
            yield return new WaitAsync(task);
            Console.WriteLine("协程继续执行");
            state.Completed = true;
        }

        static async Task TestCoroutineHelper()
        {
            var state = new TestState();

            CoroutineHelper.StartCoroutine(HelperCoroutine(state));

            // 模拟帧更新
            int frame = 0;
            while (!state.Completed && frame < 100)
            {
                CoroutineHelper.UpdateCoroutines();
                await Task.Delay(100);
                frame++;
            }
        }

        static System.Collections.IEnumerable HelperCoroutine(TestState state)
        {
            Console.WriteLine("使用CoroutineHelper启动协程");
            yield return new WaitForTime(1);
            Console.WriteLine("等待1秒后");
            yield return new WaitForFrame(3);
            Console.WriteLine("等待3帧后");
            state.Completed = true;
            Console.WriteLine("协程结束");
        }

        class TestState
        {
            public bool Completed { get; set; }
        }

        class FrameTestState : TestState
        {
            public int FrameCount { get; set; }
        }
    }
}