using KAutoHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Scout_throug_the_fog__ROK_.Form1;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Scout_throug_the_fog__ROK_
{
    public partial class Form1 : Form
    {
        // Import thư viện user32.dll để đăng ký hotkey
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        // Import thư viện de lấy hinh dang app
        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        //Tham số Hotkey
        private const int HOTKEY_F6 = 1;
        private const int HOTKEY_F5 = 2;
        private const int MOD_NOREPEAT = 0x4000; // Chống lặp phím
        private const int MOD_ALT = 0x0001;      // Phím Alt
        private const int VK_F6 = 0x75;          // Mã phím F6
        private const int VK_F5 = 0x74;
        //Token cancel
        private CancellationTokenSource cts;
        // Import thư viện user32.dll để thao tác chuột và bàn phím
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);
        [DllImport("user32.dll")]
        private static extern void mouse_event(int dwFlags, int dx, int dy, int cButtons, int dwExtraInfo);

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);
        private const int MOUSEEVENTF_LEFTDOWN = 0x02;
        private const int MOUSEEVENTF_LEFTUP = 0x04;
        //
        public Form1()
        {
            InitializeComponent();
            RegisterAllHotKeys();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void RegisterAllHotKeys()
        {

            RegisterHotKey(this.Handle, HOTKEY_F6, MOD_ALT | MOD_NOREPEAT, VK_F6);
            RegisterHotKey(this.Handle, HOTKEY_F5, MOD_ALT | MOD_NOREPEAT, VK_F5);            
        }
        private void UnregisterAllHotKeys()
        {
            UnregisterHotKey(this.Handle, HOTKEY_F5);
            UnregisterHotKey(this.Handle, HOTKEY_F6);
        }
        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;
            if (m.Msg == WM_HOTKEY)
            {
                switch (m.WParam.ToInt32())
                {
                    case HOTKEY_F6:
                        button1.PerformClick(); // Thực hiện hành động khi Alt + F6
                        break;
                    case HOTKEY_F5:
                        button2.PerformClick(); // Thực hiện hành động khi Alt + F5
                        break;
                    default:
                        break;
                }
                return; // Ngừng xử lý phím mặc định
            }
            base.WndProc(ref m);
        }
        //Toa do Tests
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left, Top, Right, Bottom;
            public int Width => Right - Left;
            public int Height => Bottom - Top;
        }


        RECT rect;
        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            try
            {
                cts = new CancellationTokenSource();
                await Task.Run(() => Start(cts.Token));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gap Loi o vi tri 1: {ex.Message}");
            }
            finally
            {
                cts?.Dispose();
                button1.Enabled=true;
            }
        }
        private async Task Start(CancellationToken token)
        {
            try
            {
                int click = 0;
                var subBitmap_Scout = ImageScanOpenCV.GetImage("Click1.jpg");
                var subBitmap_On = ImageScanOpenCV.GetImage("Click2.jpg");
                var subBitmap_Off = ImageScanOpenCV.GetImage("Click3.jpg");
                while (!token.IsCancellationRequested)
                {
                    using (Bitmap Screen = (Bitmap)CaptureHelper.CaptureScreen())
                    {
                        var isScout= ImageScanOpenCV.FindOutPoint(Screen, subBitmap_Scout,0.6f);
                        var isOn= ImageScanOpenCV.FindOutPoint(Screen, subBitmap_On);
                        var isOff = ImageScanOpenCV.FindOutPoint(Screen, subBitmap_Off);
                        if (isScout != null || isOn!=null)
                        {
                            click++;
                            textBox1.Text = click.ToString();
                            SetCursorPos((isOn ?? isOff).Value.X,(isOn ?? isOff).Value.Y);
                            Thread.Sleep(300);
                            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);                           
                        }                      
                    }
                    Thread.Sleep(800);
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Loi o vi tri 2: {ex.Message}");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            cts =null;
        }
    }
}
