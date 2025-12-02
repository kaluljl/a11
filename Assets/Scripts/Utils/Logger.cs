using UnityEngine;
using System;
using System.IO;
using VirtualCharacter.Core;

namespace VirtualCharacter.Utils
{
    /// <summary>
    /// 日志管理器 - 统一的日志记录系统
    /// 支持日志分级、文件输出、异常追踪
    /// </summary>
    public static class Logger
    {
        private static string _logFilePath;
        private static bool _isInitialized = false;
        private static readonly object _lockObject = new object();

        /// <summary>
        /// 初始化日志系统
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized) return;

            lock (_lockObject)
            {
                if (_isInitialized) return;

                // 设置日志文件路径
                string logDirectory = Path.Combine(Application.persistentDataPath, "Logs");
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                _logFilePath = Path.Combine(logDirectory, $"AppLog_{timestamp}.log");

                _isInitialized = true;
                
                Info("Logger", "日志系统初始化完成");
            }
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        public static void Debug(string tag, string message)
        {
            LogMessage(LogLevel.Debug, tag, message);
        }

        /// <summary>
        /// 记录普通信息
        /// </summary>
        public static void Info(string tag, string message)
        {
            LogMessage(LogLevel.Info, tag, message);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        public static void Warning(string tag, string message)
        {
            LogMessage(LogLevel.Warning, tag, message);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        public static void Error(string tag, string message, Exception exception = null)
        {
            string fullMessage = exception != null 
                ? $"{message}\n异常详情: {exception.Message}\n堆栈跟踪:\n{exception.StackTrace}"
                : message;
            
            LogMessage(LogLevel.Error, tag, fullMessage);
        }

        /// <summary>
        /// 记录日志消息
        /// </summary>
        private static void LogMessage(LogLevel level, string tag, string message)
        {
            if (!_isInitialized)
            {
                Initialize();
            }

            var config = ConfigManager.Instance?.AppConfig;
            
            // 检查日志级别
            if (config != null && !config.EnableLogging)
            {
                return;
            }

            if (config != null && level < config.LogLevel)
            {
                return;
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string logEntry = $"[{timestamp}] [{level}] [{tag}] {message}";

            // 输出到Unity控制台
            switch (level)
            {
                case LogLevel.Debug:
                case LogLevel.Info:
                    UnityEngine.Debug.Log(logEntry);
                    break;
                case LogLevel.Warning:
                    UnityEngine.Debug.LogWarning(logEntry);
                    break;
                case LogLevel.Error:
                    UnityEngine.Debug.LogError(logEntry);
                    break;
            }

            // 写入日志文件
            WriteToFile(logEntry);
        }

        /// <summary>
        /// 将日志写入文件
        /// </summary>
        private static void WriteToFile(string logEntry)
        {
            try
            {
                lock (_lockObject)
                {
                    File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"[Logger] 写入日志文件失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清空历史日志文件（保留最近N天）
        /// </summary>
        public static void CleanOldLogs(int keepDays = 7)
        {
            try
            {
                string logDirectory = Path.Combine(Application.persistentDataPath, "Logs");
                if (!Directory.Exists(logDirectory)) return;

                var files = Directory.GetFiles(logDirectory, "*.log");
                var cutoffDate = DateTime.Now.AddDays(-keepDays);

                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        File.Delete(file);
                        UnityEngine.Debug.Log($"[Logger] 删除旧日志文件: {fileInfo.Name}");
                    }
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"[Logger] 清理旧日志失败: {ex.Message}");
            }
        }
    }
}
