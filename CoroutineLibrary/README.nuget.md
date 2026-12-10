# CoroutineLibrary

CoroutineLibrary is a lightweight C# coroutine library for implementing asynchronous operations and state management in .NET projects. It provides a concise yet powerful API that makes it easy to create and manage coroutines for a wide range of asynchronous scenarios.

## Features

- **Lightweight design**: the core code is concise and easy to understand and integrate
- **Multiple wait types**: supports time-based waits, frame-based waits, asynchronous operation waits, and more
- **Object pooling**: reduces GC pressure and improves performance by reusing wait objects
- **Thread safety**: supports coroutine management in multithreaded environments
- **Flexible state management**: the CoroutineWaitState family supports advanced state-wait scenarios with arguments and return values
- **Nested coroutine support**: a coroutine can `yield return` a child `IEnumerable`; when the child finishes, execution automatically returns to the parent coroutine
- **Easy integration**: can be integrated into any .NET project

## Core Classes

### 1. ICoroutineWait

The base interface for all wait types, defining the waiting logic.

### 2. CoroutineWaitBase<T>

The base class for wait types, implementing object pooling to recycle and reuse wait objects.

### 3. Wait Types

- **WaitForTime**: waits for a period of time, with object-pool recycling
- **WaitForFrame**: waits for a number of frames, with object-pool recycling
- **WaitAsync**: waits for an asynchronous operation to complete
- **WaitFunc**: waits until a function returns `false`
- **CoroutineWaitState**: waits for a state to be unlocked
- **CoroutineWaitStateA<TArg>**: waits for a state to be unlocked and carries an argument
- **CoroutineWaitStateR<TResult>**: waits for a state to be unlocked and retrieves a return value
- **CoroutineWaitStateAR<TArg, TResult>**: waits for a state to be unlocked, carries an argument, and retrieves a return value

### 4. CoroutineEnumerator

A coroutine iterator proxy that wraps an `IEnumerator` and manages nested `IEnumerable` instances as linked-list nodes. When a child `IEnumerable` finishes, execution automatically switches back to the parent coroutine, and iterator resources are disposed properly.

### 5. Coroutine

The core implementation of a coroutine, managing coroutine state and execution.

### 6. CoroutineObject

The coroutine object base class, providing coroutine management functions such as starting and stopping coroutines.

### 7. CoroutineHelper

A helper class that provides static methods to start and manage coroutines without inheriting from `CoroutineObject`.

## Usage Examples

### Basic Usage

```csharp
// Use CoroutineObject
var obj = new CoroutineObject();
obj.StartCoroutine(MyCoroutine());

// Update in the game main loop
while (true)
{
    obj.UpdateCoroutines();
    // Other game logic
}

// Coroutine method
IEnumerable MyCoroutine()
{
    Console.WriteLine("Coroutine started");
    yield return WaitForTime.Build(1.0); // Wait for 1 second
    Console.WriteLine("After waiting 1 second");
    yield return WaitForFrame.Build(5); // Wait for 5 frames
    Console.WriteLine("After waiting 5 frames");
    Console.WriteLine("Coroutine finished");
}
```

### Using CoroutineHelper

```csharp
// Start a coroutine
CoroutineHelper.StartCoroutine(MyCoroutine());

// Update in the game main loop
while (true)
{
    CoroutineHelper.UpdateCoroutines();
    // Other game logic
}
```

### Using CoroutineWaitState

```csharp
IEnumerable MyCoroutine()
{
    var waitState = new CoroutineWaitState();
    waitState.Lock();

    // Unlock from another thread
    Task.Run(() =>
    {
        Thread.Sleep(2000);
        waitState.Release();
    });

    // Wait until unlocked
    yield return waitState;
    Console.WriteLine("State unlocked");
}
```

### Nested Coroutines (Switching Between IEnumerable Instances)

```csharp
IEnumerable ChildCoroutine()
{
    Console.WriteLine("Child coroutine started");
    yield return WaitForTime.Build(1.0);
    Console.WriteLine("Child coroutine finished");
}

IEnumerable ParentCoroutine()
{
    Console.WriteLine("Parent coroutine started");
    yield return ChildCoroutine(); // When the child finishes, the parent resumes automatically
    Console.WriteLine("Parent coroutine continues");
}
```

### Using CoroutineWaitStateA / CoroutineWaitStateAR

```csharp
IEnumerable MyCoroutine()
{
    // State wait with an argument: lock immediately and carry the argument
    var waitStateA = new CoroutineWaitStateA<string>();
    waitStateA.Lock(" hello ");

    // Process the attached argument on another thread, then unlock
    Task.Run(() =>
    {
        Thread.Sleep(2000);
        Console.WriteLine($"Processing argument: {waitStateA.Arg}");
        waitStateA.Release();
    });

    yield return waitStateA;
    Console.WriteLine("Argument processing completed");

    // State wait with an argument and a return value: lock immediately and carry the argument
    var waitStateAR = new CoroutineWaitStateAR<string, int>();
    waitStateAR.Lock("world");

    // Use the argument on another thread and call Release with the result
    Task.Run(() =>
    {
        Thread.Sleep(2000);
        int result = waitStateAR.Arg.Length * 7; // Compute using Arg
        waitStateAR.Release(result);
    });

    yield return waitStateAR;
    Console.WriteLine($"Argument: {waitStateAR.Arg}, result: {waitStateAR.Result}");
}
```

## Performance Optimization

1. **Use recycled wait objects**: prefer creating wait objects with `WaitForTime.Build()`, `WaitForFrame.Build()`, and similar methods instead of using `new` directly, to reduce GC pressure.

2. **Configure the object pool size appropriately**: set `CoroutineWaitBase<T>.PoolSize` according to actual usage.

3. **Avoid long-running coroutines**: split long tasks into multiple short coroutines so that a single coroutine does not occupy too much time.

4. **Stop unneeded coroutines promptly**: use `StopCoroutine` or `StopAllCoroutine` to stop coroutines that are no longer needed and release resources.

## Application Scenarios

- **Game development**: asynchronous operations in games, such as character movement, skill cooldowns, and scene loading
- **UI animation**: smooth UI animation effects
- **Network requests**: wait for asynchronous network requests to complete before continuing
- **Background tasks**: run background work across frames to avoid stuttering
- **State management**: manage complex state transitions and wait scenarios
