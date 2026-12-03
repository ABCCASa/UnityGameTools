using System;
using System.Collections.Generic;

namespace GameTools.DesignPatterns.ObserverPattern
{
    public class ObservableValueManager<TKey>
    {
        private class ValueHandler<TValue>
        {
            private event Action<TValue> actions;
            public bool isInit { get; private set; } = false;
            private TValue _value;
            private TValue Value
            {
                get => _value;
                set
                {
                    _value = value;
                    isInit = true;
                    actions?.Invoke(_value);
                }
            }
            public ValueHandler() { }
            public ValueHandler(TValue value) { Value = value; }

            public TValue GetValue(TValue defaultValue = default)
            {
                return isInit ? Value : defaultValue;
            }

            public void SetValue(TValue value)
            {
                Value = value;
            }

            /// <summary> 监听参数 </summary>
            /// <param name="action">回调事件</param>
            /// <param name="defaultValue">如果参数未初始化，使用默认参数 (默认参数不会被用于设置参数)</param>
            /// <returns>是否初始化</returns>
            public bool AddListener(Action<TValue> action, TValue defaultValue)
            {
                actions += action;
                action?.Invoke(isInit ? Value : defaultValue);
                return isInit;
            }

            /// <summary> 监听参数 </summary>
            /// <param name="action">回调事件</param>
            /// <param name="notify">如果参数已经初始化，立刻执行</param>
            /// <returns>是否初始化</returns>
            public bool AddListener(Action<TValue> action, bool notify)
            {
                actions += action;
                if (isInit && notify)
                {
                    action?.Invoke(Value);
                }
                return isInit;
            }

            public void RemoveListener(Action<TValue> action)
            {
                actions -= action;
            }

            public void RemoveAllListener()
            {
                actions = null;
            }
        }

        private Dictionary<(TKey, Type), object> parameters = new();
        private EventDispatcher.EventDispatcherManager eventDispatcher = new();

        public bool HasValue<TValue>(TKey key)
        {
            if (parameters.TryGetValue((key, typeof(TValue)), out object handler))
            {
                return ((ValueHandler<TValue>)handler).isInit;
            }
            return false;
        }

        public void SetValue<TValue>(TKey key, TValue value)
        {
            if (parameters.TryGetValue((key, typeof(TValue)), out object handler))
            {
                eventDispatcher.ExecuteEvent(() =>
                {
                    (handler as ValueHandler<TValue>)?.SetValue(value);
                });
            }
            else
            {
                parameters[(key, typeof(TValue))] = new ValueHandler<TValue>(value);
            }
        }

        public T GetValue<T>(TKey key, T defaultValue = default)
        {
            if (parameters.TryGetValue((key, typeof(T)), out object handler))
            {
                return ((ValueHandler<T>)handler).GetValue(defaultValue);
            }
            return defaultValue;
        }

        /// <summary>监听参数</summary>
        /// <param name="key">参数名称</param>
        /// <param name="action">回调事件</param>
        /// <param name="notify">如果参数已经初始化，立刻执行</param>
        /// <returns>是否初始化</returns>
        public bool AddListener<TValue>(TKey key, Action<TValue> action, bool notify)
        {
            ValueHandler<TValue> handler;
            if (parameters.TryGetValue((key, typeof(TValue)), out object h))
            {
                handler = (ValueHandler<TValue>)h;
            }
            else
            {
                handler = new ValueHandler<TValue>();
                parameters[(key, typeof(TValue))] = handler;
            }
            return handler.AddListener(action, notify);
        }

        /// <summary>监听参数</summary>
        /// <param name="key">参数名称</param>
        /// <param name="action">回调事件</param>
        /// <param name="defaultValue">如果参数未初始化，使用默认参数 (默认参数不会被用于设置参数)</param>
        /// <returns>是否初始化</returns>
        public bool AddListener<TValue>(TKey key, Action<TValue> action, TValue defaultValue)
        {
            ValueHandler<TValue> handler;
            if (parameters.TryGetValue((key, typeof(TValue)), out object h))
            {
                handler = (ValueHandler<TValue>)h;
            }
            else
            {
                handler = new ValueHandler<TValue>();
                parameters[(key, typeof(TValue))] = handler;
            }
            return handler.AddListener(action, defaultValue);
        }

        public void RemoveListener<TValue>(TKey key, Action<TValue> action)
        {
            if (parameters.TryGetValue((key, typeof(TValue)), out object handler))
            {
                ((ValueHandler<TValue>)handler).RemoveListener(action);
            }
        }

        public void RemoveAllListener<TValue>(TKey key)
        {
            if (parameters.TryGetValue((key, typeof(TValue)), out object handler))
            {
                ((ValueHandler<TValue>)handler).RemoveAllListener();
            }
        }

        public bool RemoveHandler<TValue>(TKey key)
        {
            return parameters.Remove((key, typeof(TValue)));
        }

        public void RemoveAllHandler()
        {
            parameters.Clear();
        }

    }
}