# DesignPatterns

This Unity toolkit provides command history, event subscriptions, observable values, a callback queue, and singleton base classes. If your scripts use a custom assembly definition, add a reference to `GameTools.DesignPatterns`.

## Publish events and observe values

Use `ObserverManager<TEventKey>` for game events such as a player taking damage. Events accept zero, one, or two arguments. Use the same key and argument types when subscribing and publishing. A component can subscribe in `OnEnable` and unsubscribe in `OnDisable` using the same callback.

```csharp
using GameTools.DesignPatterns.ObserverPattern;
using UnityEngine;

public sealed class DamageLog : MonoBehaviour
{
    private void OnEnable() =>
        ObserverManager<string>.Instance.AddListener<int>("damage", LogDamage);

    private void OnDisable() =>
        ObserverManager<string>.Instance.RemoveListener<int>("damage", LogDamage);

    private void LogDamage(int amount) => Debug.Log(amount);
}
```

Publish with `ObserverManager<string>.Instance.TriggerEvent<int>("damage", 10)`. If a damage listener publishes another event on the same manager, that call queues the event and returns. The remaining damage listeners run before the queued event. The outermost call drains the queue before returning.

To keep the current value available to readers, share one `ObservableValueManager<TKey>` instance between readers and writers. The listener below receives `100` when it subscribes and `80` on the next write. Every `SetValue` call notifies listeners, even when the value stays the same.

```csharp
using System;
using GameTools.DesignPatterns.ObserverPattern;
using UnityEngine;

var stats = new ObservableValueManager<string>();
Action<int> showHealth = hp => Debug.Log(hp);
stats.SetValue("health", 100);
stats.AddListener<int>("health", showHealth, notify: true);
stats.SetValue("health", 80);
stats.RemoveListener<int>("health", showHealth);
```

With `notify: true`, subscribing invokes the callback immediately if the key already has a value. With `defaultValue: 100`, subscribing always invokes the callback immediately, using the stored value if available or `100` otherwise. The fallback applies only to that callback.

Writes to existing entries share a queue within each value manager. If a health listener writes `60` while handling `80`, the remaining listeners receive `80` first. Reading health immediately after that nested write still returns `80` until the queued write runs. Initial callbacks requested by `AddListener` run immediately.

## Run callbacks in order

Submit callbacks to the same `EventDispatcherManager` to run them in order. An idle dispatcher starts immediately. If a callback submits more work, the dispatcher queues it until the current callback finishes. This example logs `A`, `B`, then `D`.

```csharp
using GameTools.DesignPatterns.EventDispatcher;
using UnityEngine;

var dispatcher = new EventDispatcherManager();
dispatcher.ExecuteEvent(() =>
{
    Debug.Log("A");
    dispatcher.ExecuteEvent(() => Debug.Log("C"));
    dispatcher.ExecuteEvent(() => Debug.Log("D"), clearPendingEvents: true);
    Debug.Log("B");
});
```

By default, the dispatcher keeps every queued callback. Passing `clearPendingEvents: true` replaces **all callbacks still waiting on that instance** with the new callback. The running callback finishes normally. Use separate dispatchers for updates that should be coalesced independently. `ObserverManager` already queues nested events and preserves each publication that has a matching entry.

## Execute commands

A `Command` takes a name, an execution delegate, and an undo delegate. With a nonzero capacity, `CommandStack.Add` records and executes the command. Calling `Clear()` discards the history and leaves the changes in place.

```csharp
using GameTools.DesignPatterns.CommandSystem;

int score = 0;
var history = new CommandStack(20);
history.Add(new Command(
    "Award points", () => score += 10, () => score -= 10));
history.Undo(); // score is 0
history.Redo(); // score is 10
```

Use a capacity of `-1` for unlimited history. A capacity of `0` skips both recording and execution. After an undo, call `ClearUnexecuteCommands()` to discard the remaining redo history. Adding a new command with nonzero capacity also discards that history.

## Access shared instances

Pass the derived class itself as the type argument, then access the shared instance through `Session.Instance`.

```csharp
using GameTools.DesignPatterns.Singletons;

public sealed class Session : Singleton<Session> { }
```

| Base class | Use case | Instance lifecycle |
|---|---|---|
| `Singleton<T>` | Plain C# object | First access creates the instance using its public parameterless constructor. |
| `MonoLazySingleton<T>` | Runtime component that persists across scenes | First access creates a GameObject and attaches the component. Components added manually are separate from the shared instance. |
| `MonoManualSingleton<T>` | Component configured in a scene or prefab | The component registers in `Awake`. Until then, `Instance` can be null. Implement `allowReplace` to control whether a duplicate can replace the registered instance, and `onlyDestroyClass` to choose whether to destroy just the component or its GameObject. |
