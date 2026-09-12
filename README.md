# CoroutineLibrary

CoroutineLibrary是一个轻量级的C#协程库，用于在.NET项目中实现异步操作和状态管理。它提供了一套简洁而强大的API，使开发者能够轻松地创建和管理协程，实现各种异步场景。

## 功能特性

- **轻量级设计**：核心代码简洁，易于理解和集成
- **多种等待类型**：支持按时间等待、按帧等待、异步操作等待等
- **对象池机制**：使用对象池减少GC压力，提高性能
- **线程安全**：支持多线程环境下的协程管理
- **灵活的状态管理**：提供CoroutineWaitState系列类，支持带参数、带返回值的复杂状态等待场景
- **嵌套协程支持**：协程中可以yield return子IEnumerable，子协程执行完毕后自动返回父协程继续执行
- **易于集成**：可以轻松集成到任何.NET项目中

## 项目结构

```
CoroutineTest/
├── CoroutineLibrary/         # 协程库核心实现
│   ├── ICoroutineWait.cs     # 协程等待接口
│   ├── CoroutineWaitBase.cs  # 等待基类（带对象池）
│   ├── WaitForTime_S.cs      # 简易版时间等待
│   ├── WaitForTime.cs        # 回收版时间等待
│   ├── WaitForFrame_S.cs     # 简易版帧等待
│   ├── WaitForFrame.cs       # 回收版帧等待
│   ├── WaitAsync.cs          # 异步操作等待
│   ├── WaitFunc_S.cs         # 简易版函数等待
│   ├── WaitFunc.cs           # 回收版函数等待
│   ├── CoroutineWaitState.cs # 状态等待
│   ├── CoroutineWaitStateAR.cs # 带参数/返回值的状态等待
│   ├── CoroutineEnumerator.cs # 协程迭代器代理（支持嵌套IEnumerable切换）
│   ├── Coroutine.cs          # 协程实现
│   ├── CoroutineObject.cs    # 协程对象基类
│   └── CoroutineHelper.cs    # 协程助手类
├── CoroutineTest/            # 基础测试项目
├── GameCoroutineTest/        # 游戏场景模拟测试
└── README.md                 # 项目说明文档
```

## 核心类说明

### 1. ICoroutineWait
所有等待类型的基础接口，定义了等待逻辑。

### 2. CoroutineWaitBase<T>
等待类型的基类，实现了对象池机制，用于回收和复用等待对象。

### 3. 等待类型
- **WaitForTime**：按时间等待，支持对象池回收
- **WaitForFrame**：按帧等待，支持对象池回收
- **WaitAsync**：等待异步操作完成
- **WaitFunc**：等待函数返回false
- **CoroutineWaitState**：等待状态解锁
- **CoroutineWaitStateA<TArg>**：等待状态解锁并携带参数
- **CoroutineWaitStateR<TResult>**：等待状态解锁并获取返回值
- **CoroutineWaitStateAR<TArg, TResult>**：等待状态解锁，携带参数并获取返回值

### 4. CoroutineEnumerator
协程迭代器代理，包装IEnumerator并以链表节点的方式管理嵌套的IEnumerable。当子IEnumerable执行完毕后，自动切换回父协程继续执行，并负责释放迭代器资源。

### 5. Coroutine
协程的核心实现，管理协程的状态和执行。

### 6. CoroutineObject
协程对象基类，提供协程的管理功能，如启动、停止协程等。

### 7. CoroutineHelper
协程助手类，提供静态方法来启动和管理协程，无需继承CoroutineObject。

## 使用示例

### 基本使用

```csharp
// 使用CoroutineObject
var obj = new CoroutineObject();
obj.StartCoroutine(MyCoroutine());

// 在游戏主循环中更新
while (true)
{
    obj.UpdateCoroutines();
    // 其他游戏逻辑
}

// 协程方法
IEnumerable MyCoroutine()
{
    Console.WriteLine("协程开始");
    yield return WaitForTime.Build(1.0); // 等待1秒
    Console.WriteLine("等待1秒后");
    yield return WaitForFrame.Build(5); // 等待5帧
    Console.WriteLine("等待5帧后");
    Console.WriteLine("协程结束");
}
```

### 使用CoroutineHelper

```csharp
// 启动协程
CoroutineHelper.StartCoroutine(MyCoroutine());

// 在游戏主循环中更新
while (true)
{
    CoroutineHelper.UpdateCoroutines();
    // 其他游戏逻辑
}
```

### 使用CoroutineWaitState

```csharp
IEnumerable MyCoroutine()
{
    var waitState = new CoroutineWaitState();
    waitState.Lock();

    // 在另一个线程中解锁
    Task.Run(() =>
    {
        Thread.Sleep(2000);
        waitState.Release();
    });

    // 等待解锁
    yield return waitState;
    Console.WriteLine("状态已解锁");
}
```

### 嵌套协程（连续切换IEnumerable）

```csharp
IEnumerable ChildCoroutine()
{
    Console.WriteLine("子协程开始");
    yield return WaitForTime.Build(1.0);
    Console.WriteLine("子协程结束");
}

IEnumerable ParentCoroutine()
{
    Console.WriteLine("父协程开始");
    yield return ChildCoroutine(); // 子协程执行完毕后，自动回到父协程继续执行
    Console.WriteLine("回到父协程继续执行");
}
```

### 使用CoroutineWaitStateA/CoroutineWaitStateAR

```csharp
IEnumerable MyCoroutine()
{
    // 带参数的状态等待：创建后立即Lock并携带参数
    var waitStateA = new CoroutineWaitStateA<string>();
    waitStateA.Lock(" hello ");

    // 在另一个线程中使用附带的参数进行处理，完成后解锁
    Task.Run(() =>
    {
        Thread.Sleep(2000);
        Console.WriteLine($"处理参数: {waitStateA.Arg}");
        waitStateA.Release();
    });

    yield return waitStateA;
    Console.WriteLine("参数处理完成");

    // 带参数和返回值的状态等待：创建后立即Lock并携带参数
    var waitStateAR = new CoroutineWaitStateAR<string, int>();
    waitStateAR.Lock("world");

    // 在另一个线程中使用附带的参数，调用Release返回结果
    Task.Run(() =>
    {
        Thread.Sleep(2000);
        int result = waitStateAR.Arg.Length * 7; // 使用Arg进行计算
        waitStateAR.Release(result);
    });

    yield return waitStateAR;
    Console.WriteLine($"参数: {waitStateAR.Arg}，返回值: {waitStateAR.Result}");
}
```

## 性能优化

1. **使用回收版等待对象**：优先使用WaitForTime.Build()、WaitForFrame.Build()等方法创建等待对象，而不是直接new，以减少GC压力。

2. **合理设置对象池大小**：可以通过CoroutineWaitBase<T>.PoolSize属性设置对象池大小，根据实际使用情况调整。

3. **避免长时间运行的协程**：尽量将长任务拆分为多个短协程，以避免单个协程占用过多时间。

4. **及时停止不需要的协程**：使用StopCoroutine或StopAllCoroutine方法停止不需要的协程，释放资源。

## 应用场景

- **游戏开发**：用于处理游戏中的异步操作，如角色移动、技能冷却、场景加载等
- **UI动画**：实现平滑的UI动画效果
- **网络请求**：处理异步网络请求，等待请求完成后继续执行
- **后台任务**：处理需要分帧执行的后台任务，避免卡顿
- **状态管理**：管理复杂的状态转换和等待场景

## 安装

1. 将CoroutineLibrary项目添加到解决方案中
2. 在需要使用协程的项目中添加对CoroutineLibrary的引用
3. 导入命名空间：`using CoroutineLibrary;`

## 测试项目

- **CoroutineTest**：基础功能测试，验证协程库的核心功能
- **GameCoroutineTest**：游戏场景模拟，展示协程在游戏中的应用

## 贡献

欢迎提交Issue和Pull Request，帮助改进这个协程库。

## 许可证

本项目采用MIT许可证，详见LICENSE文件。