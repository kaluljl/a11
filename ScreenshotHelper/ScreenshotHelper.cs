
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

class ScreenshotHelper
{
    private static Point startPoint;
    private static Point endPoint;
    private static bool selecting = false;
    private static Form overlayForm;
    private static string savePath;
    
    static void Main(string[] args)
    {
        if (args.Length == 0) return;
        savePath = args[0];
        
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        
        ShowOverlay();
        Application.Run();
    }
    
    static void ShowOverlay()
    {
        overlayForm = new Form();
        overlayForm.FormBorderStyle = FormBorderStyle.None;
        overlayForm.WindowState = FormWindowState.Maximized;
        overlayForm.TopMost = true;
        overlayForm.BackColor = Color.Black;
        overlayForm.Opacity = 0.3;
        overlayForm.Cursor = Cursors.Cross;
        overlayForm.ShowInTaskbar = false;
        
        overlayForm.MouseDown += (s, e) => {
            if (e.Button == MouseButtons.Left) {
                startPoint = e.Location;
                selecting = true;
            }
        };
        
        overlayForm.MouseMove += (s, e) => {
            if (selecting) {
                endPoint = e.Location;
                overlayForm.Invalidate();
            }
        };
        
        overlayForm.MouseUp += (s, e) => {
            if (e.Button == MouseButtons.Left && selecting) {
                selecting = false;
                CaptureRegion();
                overlayForm.Close();
            }
        };
        
        overlayForm.KeyDown += (s, e) => {
            if (e.KeyCode == Keys.Escape) {
                overlayForm.Close();
            }
        };
        
        overlayForm.Paint += (s, e) => {
            if (selecting && startPoint != Point.Empty && endPoint != Point.Empty) {
                int x = Math.Min(startPoint.X, endPoint.X);
                int y = Math.Min(startPoint.Y, endPoint.Y);
                int w = Math.Abs(endPoint.X - startPoint.X);
                int h = Math.Abs(endPoint.Y - startPoint.Y);
                
                using (Pen pen = new Pen(Color.Lime, 2)) {
                    e.Graphics.DrawRectangle(pen, x, y, w, h);
                }
                
                string sizeText = $"{w} x {h}";
                using (Font font = new Font("Arial", 12, FontStyle.Bold)) {
                    using (Brush brush = new SolidBrush(Color.White)) {
                        e.Graphics.DrawString(sizeText, font, brush, x + w - 80, y + h + 5);
                    }
                }
            }
        };
        
        overlayForm.Show();
    }
    
    static void CaptureRegion()
    {
        if (startPoint == Point.Empty || endPoint == Point.Empty) return;
        
        int x = Math.Min(startPoint.X, endPoint.X);
        int y = Math.Min(startPoint.Y, endPoint.Y);
        int w = Math.Abs(endPoint.X - startPoint.X);
        int h = Math.Abs(endPoint.Y - startPoint.Y);
        
        if (w < 10 || h < 10) return;
        
        try {
            using (Bitmap bitmap = new Bitmap(w, h)) {
                using (Graphics g = Graphics.FromImage(bitmap)) {
                    g.CopyFromScreen(x, y, 0, 0, new Size(w, h));
                }
                
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string filename = $"Screenshot_{timestamp}.png";
                string fullPath = Path.Combine(savePath, filename);
                
                bitmap.Save(fullPath, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {fullPath}");
            }
        } catch (Exception ex) {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
