using System;
using System.Collections.Generic;
namespace GameTools.DesignPatterns.ObserverPattern
{
    public class ObserverManager<TEventKey>
    {
        
        private interface IEventInfo { }
        private class EventInfo : IEventInfo { public Action action; }
        private class EventInfo<T1> : IEventInfo { public Action<T1> action; }
        private class EventInfo<T1, T2> : IEventInfo { public Action<T1, T2> action; }

        private EventDispatcher.EventDispatcherManager eventDispatcher = new();
        public static ObserverManager<TEventKey> Instance { get; private set; } = new();
        private Dictionary<(TEventKey, Type, Type), IEventInfo> eventHandlers = new();

        public (TEventKey, Type, Type) GetKey(TEventKey name)
        {
            return (name, null, null);
        }

        public void AddListener(TEventKey name, Action action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            var key = GetKey(name);
            if (eventHandlers.TryGetValue(key, out var handler))
            {
                ((EventInfo)handler).action += action;
            }
            else
            {
                EventInfo eventInfo = new EventInfo();
                eventInfo.action += action;
                eventHandlers.Add(key, eventInfo);
            }
        }

        public void RemoveListener(TEventKey name, Action action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            var key = GetKey(name);
            if (eventHandlers.ContainsKey(key))
            {
                EventInfo eventInfo = (EventInfo)eventHandlers[key];
                eventInfo.action -= action;
                if (eventInfo.action == null)
                {
                    eventHandlers.Remove(key);
                }
            }
        }

        public void TriggerEvent(TEventKey name)
        {
            var key = GetKey(name);
            if (eventHandlers.TryGetValue(key, out var handler))
            {
                eventDispatcher.ExecuteEvent(() =>
                {
                    ((EventInfo)handler).action?.Invoke();
                });
            }
        }

        public (TEventKey, Type, Type) GetKey<T1>(TEventKey name)
        {
            return (name, typeof(T1), null);
        }

        public void AddListener<T1>(TEventKey name, Action<T1> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            var key = GetKey<T1>(name);
            if (eventHandlers.TryGetValue(key, out var handler))
            {
                ((EventInfo<T1>)handler).action += action;
            }
            else
            {
                EventInfo<T1> eventInfo = new EventInfo<T1>();
                eventInfo.action += action;
                eventHandlers.Add(key, eventInfo);
            }
        }

        public void RemoveListener<T1>(TEventKey name, Action<T1> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            var key = GetKey<T1>(name);
            if (eventHandlers.ContainsKey(key))
            {
                EventInfo<T1> eventInfo = (EventInfo<T1>)eventHandlers[key];
                eventInfo.action -= action;
                if (eventInfo.action == null)
                {
                    eventHandlers.Remove(key);
                }
            }
        }

        public void TriggerEvent<T1>(TEventKey name, T1 t1)
        {
            var key = GetKey<T1>(name);
            if (eventHandlers.TryGetValue(key, out var handler))
            {
                eventDispatcher.ExecuteEvent(() =>
                {
                    ((EventInfo<T1>)handler).action?.Invoke(t1);
                });
            }
        }

        public (TEventKey, Type, Type) GetKey<T1, T2>(TEventKey name)
        {
            return (name, typeof(T1), typeof(T2));
        }

        public void AddListener<T1, T2>(TEventKey name, Action<T1, T2> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            var key = GetKey<T1, T2>(name);
            if (eventHandlers.TryGetValue(key, out var handler))
            {
                ((EventInfo<T1, T2>)handler).action += action;
            }
            else
            {
                EventInfo<T1, T2> eventInfo = new EventInfo<T1, T2>();
                eventInfo.action += action;
                eventHandlers.Add(key, eventInfo);
            }
        }

        public void RemoveListener<T1, T2>(TEventKey name, Action<T1, T2> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            var key = GetKey<T1, T2>(name);
            if (eventHandlers.ContainsKey(key))
            {
                EventInfo<T1, T2> eventInfo =(EventInfo<T1, T2>)eventHandlers[key];
                eventInfo.action -= action;
                if (eventInfo.action == null)
                {
                    eventHandlers.Remove(key);
                }
            }
        }
        public void TriggerEvent<T1, T2>(TEventKey name, T1 t1, T2 t2)
        {
            var key = GetKey<T1, T2>(name);
            if (eventHandlers.TryGetValue(key, out var handler))
            {
                eventDispatcher.ExecuteEvent(() =>
                {
                    ((EventInfo<T1, T2>)handler).action?.Invoke(t1, t2);
                });
            }
        }
    }
}