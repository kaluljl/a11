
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
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    
    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    
    [DllImport("user32.dll")]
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
            Console.WriteLine("Usage: HotkeyService.exe <save_path>");
            return;
        }
        
        savePath = args[0];
        Console.WriteLine($"Hotkey service started. Save path: {savePath}");
        Console.WriteLine("Press F12 to take screenshot.");
        
        // 设置控制台关闭处理
        Console.CancelKeyPress += (s, e) => {
            e.Cancel = true;
            running = false;
        };
        
        // 注册热键 F12
        if (RegisterHotKey(IntPtr.Zero, HOTKEY_ID, MOD_NONE, VK_F12))
        {
            Console.WriteLine("F12 hotkey registered successfully.");
            
            try
            {
                // 消息循环
                MSG msg;
                while (running && GetMessage(out msg, IntPtr.Zero, 0, 0))
                {
                    if (msg.message == WM_HOTKEY && msg.wParam.ToInt32() == HOTKEY_ID)
                    {
                        Console.WriteLine("F12 pressed! Starting screenshot...");
                        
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
                Console.WriteLine("Hotkey unregistered.");
            }
        }
        else
        {
            Console.WriteLine("Failed to register F12 hotkey.");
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
            Console.WriteLine($"Screenshot error: {ex.Message}");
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
            string sizeText = $"{w} × {h}";
            using (Font font = new Font("Arial", 12, FontStyle.Bold))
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
        string hint = "拖动鼠标选择截图区域，ESC取消";
        using (Font font = new Font("Arial", 14, FontStyle.Bold))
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
                
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string filename = $"Screenshot_{timestamp}.png";
                string fullPath = Path.Combine(savePath, filename);
                
                bitmap.Save(fullPath, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {fullPath}");
                
                // 显示成功提示
                MessageBox.Show($"截图已保存到:\n{fullPath}", "截图成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Capture error: {ex.Message}");
            MessageBox.Show($"截图失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
