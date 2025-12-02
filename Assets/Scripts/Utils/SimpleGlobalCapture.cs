using UnityEngine;
using System;
using System.IO;
using System.Diagnostics;

/// <summary>
/// 简单全局截图 - 创建独立的后台程序监听全局热键
/// </summary>
public class SimpleGlobalCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    private string savePath;
    private string hotkeyExePath;
    private Process hotkeyProcess;
    
    void Start()
    {
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // 创建全局热键监听程序
        CreateHotkeyListener();
        
        // 启动后台监听程序
        StartHotkeyListener();
        
        UnityEngine.Debug.Log("[简单全局截图] 截图功能已启动");
        UnityEngine.Debug.Log("[简单全局截图] 按 F12 截图（在任何地方都可用）");
        UnityEngine.Debug.Log($"[简单全局截图] 截图保存到: {savePath}");
    }
    
    void CreateHotkeyListener()
    {
        // 创建独立的C#控制台程序
        string programDir = Path.Combine(Application.dataPath, "..", "GlobalHotkeyListener");
        if (!Directory.Exists(programDir))
        {
            Directory.CreateDirectory(programDir);
        }
        
        string csCode = @"
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

class GlobalHotkeyListener
{
    [DllImport(""user32.dll"")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    
    [DllImport(""user32.dll"")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    
    [DllImport(""user32.dll"")]
    private static extern bool GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);
    
    [StructLayout(LayoutKind.Sequential)]
    public struct MSG
    {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public POINT pt;
    }
    
    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int x;
        public int y;
    }
    
    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_NONE = 0x0000;
    private const uint VK_F12 = 0x7B;
    private const int HOTKEY_ID = 1;
    
    private static string savePath;
    
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine(""Usage: GlobalHotkeyListener.exe <save_path>"");
            return;
        }
        
        savePath = args[0];
        Console.WriteLine($""Global hotkey listener started. Save path: {savePath}"");
        Console.WriteLine(""Press F12 anywhere to take screenshot. Press Ctrl+C to exit."");
        
        // 注册F12热键
        if (RegisterHotKey(IntPtr.Zero, HOTKEY_ID, MOD_NONE, VK_F12))
        {
            Console.WriteLine(""F12 hotkey registered successfully."");
            
            // 消息循环
            MSG msg;
            while (GetMessage(out msg, IntPtr.Zero, 0, 0))
            {
                if (msg.message == WM_HOTKEY && msg.wParam.ToInt32() == HOTKEY_ID)
                {
                    Console.WriteLine(""F12 pressed! Starting screenshot..."");
                    StartScreenshot();
                }
            }
            
            UnregisterHotKey(IntPtr.Zero, HOTKEY_ID);
        }
        else
        {
            Console.WriteLine(""Failed to register F12 hotkey. It may be in use by another application."");
        }
    }
    
    static void StartScreenshot()
    {
        try
        {
            // 创建截图窗体
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            var form = new ScreenshotForm(savePath);
            Application.Run(form);
        }
        catch (Exception ex)
        {
            Console.WriteLine($""Screenshot error: {ex.Message}"");
        }
    }
}

class ScreenshotForm : Form
{
    private Point startPoint;
    private Point endPoint;
    private bool selecting = false;
    private string savePath;
    
    public ScreenshotForm(string path)
    {
        savePath = path;
        
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        TopMost = true;
        BackColor = Color.Black;
        Opacity = 0.3;
        Cursor = Cursors.Cross;
        ShowInTaskbar = false;
        
        MouseDown += OnMouseDown;
        MouseMove += OnMouseMove;
        MouseUp += OnMouseUp;
        KeyDown += OnKeyDown;
        Paint += OnPaint;
    }
    
    private void OnMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            startPoint = e.Location;
            selecting = true;
        }
    }
    
    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (selecting)
        {
            endPoint = e.Location;
            Invalidate();
        }
    }
    
    private void OnMouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && selecting)
        {
            selecting = false;
            CaptureRegion();
            Close();
        }
    }
    
    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            Close();
        }
    }
    
    private void OnPaint(object sender, PaintEventArgs e)
    {
        if (selecting && startPoint != Point.Empty && endPoint != Point.Empty)
        {
            int x = Math.Min(startPoint.X, endPoint.X);
            int y = Math.Min(startPoint.Y, endPoint.Y);
            int w = Math.Abs(endPoint.X - startPoint.X);
            int h = Math.Abs(endPoint.Y - startPoint.Y);
            
            using (Pen pen = new Pen(Color.Lime, 2))
            {
                e.Graphics.DrawRectangle(pen, x, y, w, h);
            }
            
            string sizeText = $""{w} x {h}"";
            using (Font font = new Font(""Arial"", 12, FontStyle.Bold))
            using (Brush brush = new SolidBrush(Color.White))
            {
                e.Graphics.DrawString(sizeText, font, brush, x + w - 80, y + h + 5);
            }
        }
    }
    
    private void CaptureRegion()
    {
        if (startPoint == Point.Empty || endPoint == Point.Empty) return;
        
        int x = Math.Min(startPoint.X, endPoint.X);
        int y = Math.Min(startPoint.Y, endPoint.Y);
        int w = Math.Abs(endPoint.X - startPoint.X);
        int h = Math.Abs(endPoint.Y - startPoint.Y);
        
        if (w < 10 || h < 10) return;
        
        try
        {
            using (Bitmap bitmap = new Bitmap(w, h))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(x, y, 0, 0, new Size(w, h));
                }
                
                string timestamp = DateTime.Now.ToString(""yyyy-MM-dd_HH-mm-ss"");
                string filename = $""Screenshot_{timestamp}.png"";
                string fullPath = Path.Combine(savePath, filename);
                
                bitmap.Save(fullPath, ImageFormat.Png);
                Console.WriteLine($""Screenshot saved: {fullPath}"");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($""Capture error: {ex.Message}"");
        }
    }
}
";
        
        string csPath = Path.Combine(programDir, "GlobalHotkeyListener.cs");
        File.WriteAllText(csPath, csCode);
        
        // 编译程序
        hotkeyExePath = Path.Combine(programDir, "GlobalHotkeyListener.exe");
        CompileHotkeyListener(csPath, hotkeyExePath);
    }
    
    void CompileHotkeyListener(string csPath, string exePath)
    {
        try
        {
            ProcessStartInfo compileInfo = new ProcessStartInfo();
            compileInfo.FileName = "csc.exe";
            compileInfo.Arguments = $"/target:exe /reference:System.Drawing.dll /reference:System.Windows.Forms.dll \"{csPath}\" /out:\"{exePath}\"";
            compileInfo.WindowStyle = ProcessWindowStyle.Hidden;
            compileInfo.CreateNoWindow = true;
            compileInfo.UseShellExecute = false;
            compileInfo.RedirectStandardOutput = true;
            compileInfo.RedirectStandardError = true;
            
            Process compileProcess = Process.Start(compileInfo);
            compileProcess.WaitForExit();
            
            if (File.Exists(exePath))
            {
                UnityEngine.Debug.Log($"[简单全局截图] 热键监听程序编译成功: {exePath}");
            }
            else
            {
                string error = compileProcess.StandardError.ReadToEnd();
                UnityEngine.Debug.LogError($"[简单全局截图] 编译失败: {error}");
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[简单全局截图] 编译异常: {ex.Message}");
        }
    }
    
    void StartHotkeyListener()
    {
        if (!File.Exists(hotkeyExePath))
        {
            UnityEngine.Debug.LogError("[简单全局截图] 热键监听程序不存在，无法启动");
            return;
        }
        
        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = hotkeyExePath;
            startInfo.Arguments = $"\"{savePath}\"";
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.CreateNoWindow = true;
            
            hotkeyProcess = Process.Start(startInfo);
            UnityEngine.Debug.Log("[简单全局截图] 后台热键监听程序已启动");
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[简单全局截图] 启动失败: {ex.Message}");
        }
    }
    
    void OnDestroy()
    {
        if (hotkeyProcess != null && !hotkeyProcess.HasExited)
        {
            hotkeyProcess.Kill();
            UnityEngine.Debug.Log("[简单全局截图] 后台程序已停止");
        }
    }
    
    void OnApplicationQuit()
    {
        OnDestroy();
    }
}
