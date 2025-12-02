using System;
using System.IO;
using UnityEngine;

namespace VirtualCharacter.Core
{
    /// <summary>
    /// 数据管理器 - 负责数据持久化、加密存储、跨设备同步
    /// </summary>
    public class DataManager
    {
        private static DataManager _instance;
        public static DataManager Instance => _instance ??= new DataManager();

        private const string DATA_FOLDER = "SaveData";
        private string _dataPath;

        /// <summary>
        /// 初始化数据管理系统
        /// </summary>
        public void Initialize()
        {
            // 设置数据存储路径
            _dataPath = Path.Combine(Application.persistentDataPath, DATA_FOLDER);
            
            // 创建数据目录（如果不存在）
            if (!Directory.Exists(_dataPath))
            {
                Directory.CreateDirectory(_dataPath);
            }

            Debug.Log($"[DataManager] 数据系统初始化完成，存储路径: {_dataPath}");
        }

        /// <summary>
        /// 保存数据到本地
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">要保存的数据</param>
        /// <param name="fileName">文件名</param>
        /// <param name="encrypt">是否加密（默认true，遵循安全要求）</param>
        public void Save<T>(T data, string fileName, bool encrypt = true)
        {
            try
            {
                string filePath = Path.Combine(_dataPath, fileName + ".json");
                string jsonData = JsonUtility.ToJson(data, true);

                // 如果需要加密，使用AES加密（TODO: 实现加密逻辑）
                if (encrypt)
                {
                    jsonData = EncryptData(jsonData);
                }

                File.WriteAllText(filePath, jsonData);
                Debug.Log($"[DataManager] 数据保存成功: {fileName}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManager] 保存数据失败 ({fileName}): {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 从本地加载数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="fileName">文件名</param>
        /// <param name="decrypt">是否解密</param>
        /// <returns>加载的数据，失败返回default(T)</returns>
        public T Load<T>(string fileName, bool decrypt = true)
        {
            try
            {
                string filePath = Path.Combine(_dataPath, fileName + ".json");
                
                if (!File.Exists(filePath))
                {
                    Debug.LogWarning($"[DataManager] 数据文件不存在: {fileName}");
                    return default(T);
                }

                string jsonData = File.ReadAllText(filePath);

                // 如果需要解密
                if (decrypt)
                {
                    jsonData = DecryptData(jsonData);
                }

                T data = JsonUtility.FromJson<T>(jsonData);
                Debug.Log($"[DataManager] 数据加载成功: {fileName}");
                return data;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManager] 加载数据失败 ({fileName}): {ex.Message}\n{ex.StackTrace}");
                return default(T);
            }
        }

        /// <summary>
        /// 删除指定数据文件
        /// </summary>
        public void Delete(string fileName)
        {
            try
            {
                string filePath = Path.Combine(_dataPath, fileName + ".json");
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Debug.Log($"[DataManager] 数据删除成功: {fileName}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManager] 删除数据失败 ({fileName}): {ex.Message}");
            }
        }

        /// <summary>
        /// 保存所有数据
        /// </summary>
        public void SaveAll()
        {
            Debug.Log("[DataManager] 保存所有数据");
            // TODO: 实现保存所有模块数据的逻辑
        }

        /// <summary>
        /// 加密数据（占位实现，需要接入AES加密）
        /// </summary>
        private string EncryptData(string data)
        {
            // TODO: 实现AES加密逻辑，满足安全要求
            return data;
        }

        /// <summary>
        /// 解密数据（占位实现，需要接入AES解密）
        /// </summary>
        private string DecryptData(string data)
        {
            // TODO: 实现AES解密逻辑
            return data;
        }
    }
}
