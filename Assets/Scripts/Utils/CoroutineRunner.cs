using UnityEngine;
using System.Collections;

namespace VirtualCharacter.Utils
{
    /// <summary>
    /// 协程运行器 - 在非MonoBehaviour类中运行协程
    /// </summary>
    public class CoroutineRunner : MonoBehaviour
    {
        private static CoroutineRunner _instance;

        public static CoroutineRunner Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("CoroutineRunner");
                    _instance = go.AddComponent<CoroutineRunner>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        /// <summary>
        /// 启动协程
        /// </summary>
        public static Coroutine Run(IEnumerator coroutine)
        {
            return Instance.StartCoroutine(coroutine);
        }

        /// <summary>
        /// 停止协程
        /// </summary>
        public static void Stop(Coroutine coroutine)
        {
            if (coroutine != null && _instance != null)
            {
                Instance.StopCoroutine(coroutine);
            }
        }
    }
}
