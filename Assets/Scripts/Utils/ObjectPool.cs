using System.Collections.Generic;
using UnityEngine;

namespace VirtualCharacter.Utils
{
    /// <summary>
    /// 对象池 - 复用对象以减少GC和提升性能
    /// 适用于频繁创建销毁的对象（如动画帧、UI元素等）
    /// </summary>
    /// <typeparam name="T">对象类型</typeparam>
    public class ObjectPool<T> where T : class, new()
    {
        private readonly Stack<T> _pool = new Stack<T>();
        private readonly System.Func<T> _createFunc;
        private readonly System.Action<T> _onGet;
        private readonly System.Action<T> _onRelease;
        private readonly int _maxSize;

        /// <summary>
        /// 构造对象池
        /// </summary>
        /// <param name="createFunc">对象创建函数（可选）</param>
        /// <param name="onGet">对象获取时的回调（可选）</param>
        /// <param name="onRelease">对象释放时的回调（可选）</param>
        /// <param name="maxSize">池最大容量（默认100）</param>
        public ObjectPool(
            System.Func<T> createFunc = null,
            System.Action<T> onGet = null,
            System.Action<T> onRelease = null,
            int maxSize = 100)
        {
            _createFunc = createFunc ?? (() => new T());
            _onGet = onGet;
            _onRelease = onRelease;
            _maxSize = maxSize;
        }

        /// <summary>
        /// 从池中获取对象
        /// </summary>
        public T Get()
        {
            T obj;
            
            if (_pool.Count > 0)
            {
                obj = _pool.Pop();
            }
            else
            {
                obj = _createFunc();
            }

            _onGet?.Invoke(obj);
            return obj;
        }

        /// <summary>
        /// 将对象归还到池中
        /// </summary>
        public void Release(T obj)
        {
            if (obj == null)
            {
                Debug.LogWarning("[ObjectPool] 尝试释放空对象");
                return;
            }

            _onRelease?.Invoke(obj);

            if (_pool.Count < _maxSize)
            {
                _pool.Push(obj);
            }
        }

        /// <summary>
        /// 清空对象池
        /// </summary>
        public void Clear()
        {
            _pool.Clear();
        }

        /// <summary>
        /// 获取当前池中对象数量
        /// </summary>
        public int Count => _pool.Count;
    }

    /// <summary>
    /// GameObject对象池 - Unity专用
    /// </summary>
    public class GameObjectPool
    {
        private readonly GameObject _prefab;
        private readonly Transform _parent;
        private readonly Stack<GameObject> _pool = new Stack<GameObject>();
        private readonly int _maxSize;

        public GameObjectPool(GameObject prefab, Transform parent = null, int initialSize = 10, int maxSize = 100)
        {
            _prefab = prefab;
            _parent = parent;
            _maxSize = maxSize;

            // 预创建对象
            for (int i = 0; i < initialSize; i++)
            {
                var obj = CreateNewObject();
                obj.SetActive(false);
                _pool.Push(obj);
            }
        }

        private GameObject CreateNewObject()
        {
            var obj = Object.Instantiate(_prefab, _parent);
            return obj;
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            GameObject obj;

            if (_pool.Count > 0)
            {
                obj = _pool.Pop();
            }
            else
            {
                obj = CreateNewObject();
            }

            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);

            return obj;
        }

        public void Release(GameObject obj)
        {
            if (obj == null) return;

            obj.SetActive(false);

            if (_pool.Count < _maxSize)
            {
                _pool.Push(obj);
            }
            else
            {
                Object.Destroy(obj);
            }
        }

        public void Clear()
        {
            while (_pool.Count > 0)
            {
                var obj = _pool.Pop();
                Object.Destroy(obj);
            }
        }
    }
}
