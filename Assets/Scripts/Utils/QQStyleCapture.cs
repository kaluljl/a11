using UnityEngine;
using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

/// <summary>
/// QQ风格截图 - 模仿QQ的全局热键实现方式
/// 使用独立的Windows服务程序监听全局热键
/// </summary>
public class QQStyleCapture : MonoBehaviour
{
    [Header("截图设置")]
    [Tooltip("截图保存文件夹")]
    public string screenshotFolder = "Screenshots";
    
    [Tooltip("截图热键组合")]
    public string hotkeyDescription = "F12";
    
    private string savePath;
    private string servicePath;
    private Process serviceProcess;
    
    void Start()
    {
        savePath = Path.Combine(Application.dataPath, "..", screenshotFolder);
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        
        // 创建独立的热键服务程序
        CreateHotkeyService();
        
        // 启动热键服务
        StartHotkeyService();
        
        UnityEngine.Debug.Log("[QQ风格截图] 截图功能已启动");
        UnityEngine.Debug.Log("[QQ风格截图] 按 F12 截图（全局热键）");
        UnityEngine.Debug.Log($"[QQ风格截图] 截图保存到: {savePath}");
    }
    
    void CreateHotkeyService()
    {
        // 创建独立的热键监听服务
        string serviceDir = Path.Combine(Application.dataPath, "..", "ScreenshotService");
        if (!Directory.Exists(serviceDir))
        {
            Directory.CreateDirectory(serviceDir);
        }
        
        servicePath = Path.Combine(serviceDir, "HotkeyService.exe");
        
        // 创建VBS脚本来编译C#代码（避免csc.exe路径问题）
        string vbsPath = Path.Combine(serviceDir, "compile.vbs");
        string csPath = Path.Combine(serviceDir, "HotkeyService.cs");
        
        // C#热键服务源代码
        string csCode = @"
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

class HotkeyService
{
    // Windows API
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
    
    // 常量
    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_NONE = 0x0000;
    private const uint VK_F12 = 0x7B;
    private const int HOTKEY_ID = 1;
    
    private static string savePath;
    private static bool running = true;
    
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine(""Usage: HotkeyService.exe <save_path>"");
            return;
        }
        
        savePath = args[0];
        Console.WriteLine($""Hotkey service started. Save path: {savePath}"");
        Console.WriteLine(""Press F12 to take screenshot."");
        
        // 设置控制台关闭处理
        Console.CancelKeyPress += (s, e) => {
            e.Cancel = true;
            running = false;
        };
        
        // 注册热键 F12
        if (RegisterHotKey(IntPtr.Zero, HOTKEY_ID, MOD_NONE, VK_F12))
        {
            Console.WriteLine(""F12 hotkey registered successfully."");
            
            try
            {
                // 消息循环
                MSG msg;
                while (running && GetMessage(out msg, IntPtr.Zero, 0, 0))
                {
                    if (msg.message == WM_HOTKEY && msg.wParam.ToInt32() == HOTKEY_ID)
                    {
                        Console.WriteLine(""F12 pressed! Starting screenshot..."");
                        
                        // 在新线程中启动截图，避免阻塞消息循环
                        Thread screenshotThread = new Thread(StartScreenshot);
                        screenshotThread.SetApartmentState(ApartmentState.STA);
                        screenshotThread.Start();
                    }
                }
            }
            finally
            {
                UnregisterHotKey(IntPtr.Zero, HOTKEY_ID);
                Console.WriteLine(""Hotkey unregistered."");
            }
        }
        else
        {
            Console.WriteLine(""Failed to register F12 hotkey."");
        }
    }
    
    static void StartScreenshot()
    {
        try
        {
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
        
        // 窗体设置
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        TopMost = true;
        BackColor = Color.Black;
        Opacity = 0.3;
        Cursor = Cursors.Cross;
        ShowInTaskbar = false;
        KeyPreview = true;
        
        // 事件绑定
        MouseDown += OnMouseDown;
        MouseMove += OnMouseMove;
        MouseUp += OnMouseUp;
        KeyDown += OnKeyDown;
        Paint += OnPaint;
        
        // 显示提示
        Load += (s, e) => {
            // 可以在这里添加提示文字
        };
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
            
            // 绘制选择框
            using (Pen pen = new Pen(Color.Red, 2))
            {
                e.Graphics.DrawRectangle(pen, x, y, w, h);
            }
            
            // 显示尺寸
            string sizeText = $""{w} × {h}"";
            using (Font font = new Font(""Arial"", 12, FontStyle.Bold))
            using (Brush brush = new SolidBrush(Color.White))
            using (Brush shadowBrush = new SolidBrush(Color.Black))
            {
                // 文字阴影
                e.Graphics.DrawString(sizeText, font, shadowBrush, x + w - 79, y + h + 6);
                // 文字
                e.Graphics.DrawString(sizeText, font, brush, x + w - 80, y + h + 5);
            }
        }
        
        // 绘制提示文字
        string hint = ""拖动鼠标选择截图区域，ESC取消"";
        using (Font font = new Font(""Arial"", 14, FontStyle.Bold))
        using (Brush brush = new SolidBrush(Color.White))
        using (Brush shadowBrush = new SolidBrush(Color.Black))
        {
            // 居中显示
            SizeF textSize = e.Graphics.MeasureString(hint, font);
            float x = (Width - textSize.Width) / 2;
            float y = 30;
            
            // 阴影
            e.Graphics.DrawString(hint, font, shadowBrush, x + 1, y + 1);
            // 文字
            e.Graphics.DrawString(hint, font, brush, x, y);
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
                
                // 显示成功提示
                MessageBox.Show($""截图已保存到:\n{fullPath}"", ""截图成功"", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($""Capture error: {ex.Message}"");
            MessageBox.Show($""截图失败: {ex.Message}"", ""错误"", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
";
        
        // VBS编译脚本
        string vbsCode = @"
Set objShell = CreateObject(""WScript.Shell"")
Set objFSO = CreateObject(""Scripting.FileSystemObject"")

' 查找.NET Framework的csc.exe
cscPath = """"
dotnetPaths = Array( _
    ""C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"", _
    ""C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"", _
    ""C:\Program Files\dotnet\sdk\*\Roslyn\bincore\csc.exe"", _
    ""C:\Program Files (x86)\Microsoft Visual Studio\*\*\MSBuild\*\Bin\Roslyn\csc.exe"" _
)

For Each path In dotnetPaths
    If objFSO.FileExists(path) Then
        cscPath = path
        Exit For
    End If
Next

If cscPath = """" Then
    ' 尝试通过PATH环境变量找到csc
    Set objExec = objShell.Exec(""where csc.exe"")
    Do While Not objExec.StdOut.AtEndOfStream
        cscPath = Trim(objExec.StdOut.ReadLine())
        If objFSO.FileExists(cscPath) Then Exit Do
    Loop
End If

If cscPath <> """" Then
    ' 编译C#代码
    csFile = objFSO.GetParentFolderName(WScript.ScriptFullName) & ""\HotkeyService.cs""
    exeFile = objFSO.GetParentFolderName(WScript.ScriptFullName) & ""\HotkeyService.exe""
    
    cmd = """""""" & cscPath & """""""" & "" /target:winexe /reference:System.Drawing.dll /reference:System.Windows.Forms.dll """""""" & csFile & """""""" /out:"""""""" & exeFile & """"""""
    
    Set objExec = objShell.Exec(cmd)
    objExec.StdIn.Close
    
    Do While objExec.Status = 0
        WScript.Sleep 100
    Loop
    
    If objFSO.FileExists(exeFile) Then
        WScript.Echo ""Compilation successful: "" & exeFile
    Else
        WScript.Echo ""Compilation failed""
    End If
Else
    WScript.Echo ""C# compiler not found""
End If
";
        
        // 写入文件
        File.WriteAllText(csPath, csCode);
        File.WriteAllText(vbsPath, vbsCode);
        
        // 执行编译
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "cscript.exe";
            psi.Arguments = $"//NoLogo \"{vbsPath}\"";
            psi.WindowStyle = ProcessWindowStyle.Hidden;
            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            
            Process compileProcess = Process.Start(psi);
            compileProcess.WaitForExit();
            
            string output = compileProcess.StandardOutput.ReadToEnd();
            
            if (File.Exists(servicePath))
            {
                UnityEngine.Debug.Log($"[QQ风格截图] 热键服务编译成功: {servicePath}");
            }
            else
            {
                UnityEngine.Debug.LogWarning($"[QQ风格截图] 编译失败: {output}");
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[QQ风格截图] 编译异常: {ex.Message}");
        }
    }
    
    void StartHotkeyService()
    {
        if (!File.Exists(servicePath))
        {
            UnityEngine.Debug.LogError("[QQ风格截图] 热键服务不存在，无法启动");
            return;
        }
        
        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = servicePath;
            startInfo.Arguments = $"\"{savePath}\"";
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.CreateNoWindow = true;
            
            serviceProcess = Process.Start(startInfo);
            UnityEngine.Debug.Log("[QQ风格截图] 热键服务已启动 - F12");
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"[QQ风格截图] 服务启动失败: {ex.Message}");
        }
    }
    
    void OnDestroy()
    {
        if (serviceProcess != null && !serviceProcess.HasExited)
        {
            serviceProcess.Kill();
            UnityEngine.Debug.Log("[QQ风格截图] 热键服务已停止");
        }
    }
    
    void OnApplicationQuit()
    {
        OnDestroy();
    }
}
