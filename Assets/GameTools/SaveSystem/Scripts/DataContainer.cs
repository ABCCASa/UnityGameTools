using System;
using System.Collections.Generic;
using Unity.Serialization.Json;
using UnityEngine;

namespace GameTools.SaveSystem
{
    public partial class DataContainer
    {
        private static readonly Dictionary<string, DataContainer> containers = new();
        public static readonly DataContainer defaultContainer = Get("default");

        /// <summary> 获取或者创建container，并且进行密码一致性检查</summary>
        public static DataContainer Get(string path, string password = null)
        {
            path = Utilities.ValidAndNormalizePath(path);
            if (containers.TryGetValue(path, out var container))
            {
                if (container.password == password) return container;
                throw new InvalidOperationException($"The password for container: '{path}' is not consistent.");
            }
            container = new DataContainer(path, password);
            containers[path] = container;
            return container;
        }
        
        /// <summary> 在不使用密码的情况下获取已存在的container </summary>
        public static DataContainer GetExist(string path)
        { 
            path = Utilities.ValidAndNormalizePath(path);
            return containers.GetValueOrDefault(path);
        }

        public static void SaveAll()
        {
            foreach (var item in containers.Values)
            {
                try
                {
                    item.Save();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
        }
        
        static DataContainer()
        {
            Application.focusChanged += (hasFocus) =>
            {
                if (!hasFocus) SaveAll();
            };
            Application.quitting += SaveAll;
        }
    }

    public partial class DataContainer
    {
        private Dictionary<string, string> _cache;
        private Dictionary<string, string> cache
        {
            get
            {
                LoadToCache();
                return _cache;
            }
        }
        public bool isLoaded => _cache != null;
        public readonly string path;
        public readonly string password;
        public bool isDirty { get; private set; } = false;
        public ICollection<string> Keys => cache.Keys;
        public int Count => cache.Count;
        
        private DataContainer(string path, string password = null)
        {
            this.password = password;
            this.path = path;
        }
     
        public void LoadToCache()
        {
            if (_cache != null) return;
            _cache = SaveManager.Load<Dictionary<string, string>>(path, password);
            if (_cache == null) _cache = new();  // 防止load到null
        }

        public void Save(bool releaseCache = false)
        {
            if (isDirty && _cache != null)
            {
                SaveManager.Save(path, _cache, password);
                isDirty = false;
            }
            if (releaseCache) _cache = null;
        }

        public T Get<T>(string key, T defaultValue = default)
        {
            if (cache.TryGetValue(key, out string data))
            {
                return JsonSerialization.FromJson<T>(data);
            }
            return defaultValue;
        }

        public bool TryGet<T>(string key, out T value)
        {
            if (cache.TryGetValue(key, out string data))
            {
                value = JsonSerialization.FromJson<T>(data);
                return true;
            }
            value = default;
            return false;
        }
   
        public void Set<T>(string key, T data)
        {
            string jsonData = JsonSerialization.ToJson(data);
            if (cache.TryGetValue(key, out var oldData))
            {
                if (oldData == jsonData) return;
            }
            cache[key] = jsonData;
            isDirty = true;
        }
        
        public bool ContainsKey(string key) => cache.ContainsKey(key);
        public bool Remove(string key)
        {
            bool isRemoved = cache.Remove(key);
            if (isRemoved) { isDirty = true; }
            return isRemoved;
        }
        public void Clear()
        {
            if (cache.Count == 0) { return; }
            cache.Clear();
            isDirty = true;
        }
    }
}
