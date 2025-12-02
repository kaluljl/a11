using System;
using System.Collections.Generic;
using UnityEngine;

namespace VirtualCharacter.Core
{
    /// <summary>
    /// 事件管理器 - 全局事件分发系统
    /// 使用观察者模式实现模块间解耦通信
    /// </summary>
    public class EventManager
    {
        private static EventManager _instance;
        public static EventManager Instance => _instance ??= new EventManager();

        // 存储事件与回调的映射关系
        private readonly Dictionary<string, Delegate> _eventDictionary = new Dictionary<string, Delegate>();
        private readonly object _lockObject = new object();

        /// <summary>
        /// 初始化事件系统
        /// </summary>
        public void Initialize()
        {
            Debug.Log("[EventManager] 事件系统初始化完成");
        }

        /// <summary>
        /// 注册事件监听
        /// </summary>
        /// <typeparam name="T">事件参数类型</typeparam>
        /// <param name="eventName">事件名称</param>
        /// <param name="callback">回调函数</param>
        public void AddListener<T>(string eventName, Action<T> callback)
        {
            lock (_lockObject)
            {
                if (_eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
                {
                    _eventDictionary[eventName] = Delegate.Combine(existingDelegate, callback);
                }
                else
                {
                    _eventDictionary[eventName] = callback;
                }
            }
        }

        /// <summary>
        /// 注册无参事件监听
        /// </summary>
        public void AddListener(string eventName, Action callback)
        {
            lock (_lockObject)
            {
                if (_eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
                {
                    _eventDictionary[eventName] = Delegate.Combine(existingDelegate, callback);
                }
                else
                {
                    _eventDictionary[eventName] = callback;
                }
            }
        }

        /// <summary>
        /// 移除事件监听
        /// </summary>
        public void RemoveListener<T>(string eventName, Action<T> callback)
        {
            lock (_lockObject)
            {
                if (_eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
                {
                    var newDelegate = Delegate.Remove(existingDelegate, callback);
                    if (newDelegate == null)
                    {
                        _eventDictionary.Remove(eventName);
                    }
                    else
                    {
                        _eventDictionary[eventName] = newDelegate;
                    }
                }
            }
        }

        /// <summary>
        /// 移除无参事件监听
        /// </summary>
        public void RemoveListener(string eventName, Action callback)
        {
            lock (_lockObject)
            {
                if (_eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
                {
                    var newDelegate = Delegate.Remove(existingDelegate, callback);
                    if (newDelegate == null)
                    {
                        _eventDictionary.Remove(eventName);
                    }
                    else
                    {
                        _eventDictionary[eventName] = newDelegate;
                    }
                }
            }
        }

        /// <summary>
        /// 触发事件
        /// </summary>
        public void TriggerEvent<T>(string eventName, T eventData)
        {
            if (_eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
            {
                var callback = existingDelegate as Action<T>;
                callback?.Invoke(eventData);
            }
        }

        /// <summary>
        /// 触发无参事件
        /// </summary>
        public void TriggerEvent(string eventName)
        {
            if (_eventDictionary.TryGetValue(eventName, out Delegate existingDelegate))
            {
                var callback = existingDelegate as Action;
                callback?.Invoke();
            }
        }

        /// <summary>
        /// 清空所有事件监听
        /// </summary>
        public void Clear()
        {
            lock (_lockObject)
            {
                _eventDictionary.Clear();
            }
        }
    }
}
