using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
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
            Task.Run(() =>
            {
                int id = Thread.CurrentThread.ManagedThreadId;
                var c = CoroutineHelper.StartCoroutine(id,Func1(id));
                while(!c.Finish && c.OwnerThreadID == id)
                {
                    CoroutineHelper.UpdateCoroutines(id);//自己维护自己线程的协程更新
                    Thread.Sleep(50);
                }
            });

            Thread td = new Thread((tid) =>
            {
                int id = (int)tid;
                var c = CoroutineHelper.StartCoroutine(id,Func1(id));
                var cs = CoroutineHelper.GetThreadCoroutines(id);
                while(!c.Finish && c.OwnerThreadID == id)
                {
                    CoroutineHelper.UpdateCoroutines(cs);//自己维护自己线程的协程更新
                    Thread.Sleep(10);
                }
            })
            { IsBackground = true };
            td.Start(td.ManagedThreadId);

            MyClass test = new MyClass();
            test.Start();
            DateTime time = DateTime.Now;
            DateTime time1 = DateTime.Now;
            Random random = new Random();

            while(true)
            {
                //更新对象 大概60帧/s
                if(time1 < DateTime.Now)
                {
                    time1 = DateTime.Now.AddMilliseconds(17);
                    CoroutineObject.UpdateObjects(); //更新协程在游戏引擎里应该是由主控制类去调用，不需要用户自己调
                }

                //干别的事情
                if(time > DateTime.Now)
                {
                    Thread.Sleep(1);
                    continue;
                }

                Console.WriteLine("主循环：{0}",DateTime.Now);

                time = DateTime.Now.AddSeconds(random.Next(1,6));
            }

            //test.Relese();
        }

        static IEnumerable Func1(int id)
        {
            int n = 100;
            Random random = new Random();
            while(n-- > 0)
            {
                yield return WaitForTime.Build(random.NextDouble() * 1.5);
                Console.WriteLine("线程{0}：{1}",id,n);
            }

        }
        static async IAsyncEnumerable<ICoroutineWait> Func2(int id)
        {
            int n = 100;
            Random random = new Random();
            while(n-- > 0)
            {
                Console.WriteLine("等============");
                await Task.Delay(60000);
                yield return WaitForTime.Build(random.NextDouble() * 1.5);
                Console.WriteLine("线程{0}：{1}",id,n);
            }

        }
    }


    public class MyClass : CoroutineObject
    {
        public void Start()
        {
            StartCoroutine(Func());
            StartCoroutine(Func3(),5);
        }

        IEnumerable Func()
        {
            Console.WriteLine("Func：开始执行协程。。。。");
            Console.WriteLine("Func：等待两秒。。。。");
            yield return new WaitForTime_S(2);
            Console.WriteLine("Func：两秒时间到，再等待100帧后结束。。。。");
            yield return WaitForFrame.Build(100);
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
                if (count > 10)
                {
                    Console.WriteLine("Func1：协程执行10次退出");
                    break;
                }
                yield return new WaitForTime(1);
                //yield return null;//无限循环
            }
        }

        async Task<int> Func2(int n)
        {
            var r = await Task.Run(() =>
            {
                Thread.Sleep(10000);
                return -1^(-1<<n);
            });
            return r;
        }

        IEnumerable Func3()
        {
            Console.WriteLine("Func3：等待异步执行。。。");
            //Thread.Sleep(10000);//耗时操作会堵死拥有线程所以放到异步等待里做
            //Console.WriteLine(-1 ^ (-1 << 5));
            yield return WaitAsync<int>
                .Build(Func2(5))
                .CompletedCallback(t =>
                {
                    Console.WriteLine("Func3：拿到异步执行结果：{0}",t.Result);
                });

            Console.WriteLine("Func3：异步执行完成。。。");
        }

    }
}