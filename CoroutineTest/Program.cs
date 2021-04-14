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

                Console.WriteLine("主循环：干别的事情。。。。。。");

                time = DateTime.Now.AddSeconds(random.Next(1, 6));
            }

        }
    }

}