using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CoroutineTest
{

    /// <summary>
    /// 脱离开Unity引擎理解协程
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            MyClass test = new MyClass();
            test.Start();
            DateTime time = DateTime.Now;
            DateTime time1 = DateTime.Now;
            Random random = new Random();

            while (true)
            {
                //更新对象 大概60帧/s
                if (time1 < DateTime.Now)
                {
                    time1 = DateTime.Now.AddMilliseconds(17);
                    CoroutineObject.UpdateObjects(); //更新协程在游戏引擎里应该是由主控制类去调用，不需要用户自己调
                }

                //干别的事情
                if (time > DateTime.Now)
                {
                    Thread.Sleep(1);
                    continue;
                }

                Console.WriteLine("主循环：{0}",DateTime.Now);

                time = DateTime.Now.AddSeconds(random.Next(1, 6));
            }

        }
    }


    public class MyClass : CoroutineObject
    {
        public void Start()
        {
            StartCoroutine(Func());
            StartCoroutine(Func3());
        }

        IEnumerable Func()
        {
            Console.WriteLine("Func：开始执行协程。。。。");
            Console.WriteLine("Func：等待两秒。。。。");
            yield return new WaitForTime(2);
            Console.WriteLine("Func：两秒时间到，再等待100帧后结束。。。。");
            yield return new WaitForEndOfFrame(100);
            Console.WriteLine("Func：协程结束。。。。");
            Console.WriteLine("Func：创建循环协程，并在15秒后开始执行。。。。");
            //协程套协程
            StartCoroutine(Func1(),15);
        }

        IEnumerable Func1()
        {
            Console.WriteLine("Func1：开始循环协程,循环执行10次。。。");
            int count = 1;
            while(true)
            {
                Console.WriteLine("Func1：当前系统时间：{0},协程执行次数：{1}",DateTime.Now,count++);
                if(count > 10)
                {
                    Console.WriteLine("Func1：协程执行10次退出");
                    break;
                }
                yield return new WaitForTime(1);
            }
        }

        async Task<int> Func2()
        {
            var r = await Task.Run(() => { Thread.Sleep(10000); return 666; });
            return r;
        }

        IEnumerable Func3()
        {
            Console.WriteLine("Func3：等待异步执行。。。");
            yield return new WaitAsync<int>(Func2()).CompletedCallback(t =>
            {
                Console.WriteLine("Func3：拿到异步执行结果：{0}",t.Result);
            });

            Console.WriteLine("Func3：异步执行完成。。。");
        }

    }
}