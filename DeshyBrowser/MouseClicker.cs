using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace DeshyBrowser{
    

    public static class MouseClicker
    {
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        private const uint INPUT_MOUSE = 0;
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public MOUSEINPUT mi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        // 在「指定基準控制項」的客戶座標 (x,y) 進行點擊
        public static void ClickAtClient(Control basis, int x, int y)
        {
            // 將 basis 的客戶座標轉為螢幕座標
            Point screen = basis.PointToScreen(new Point(x, y));
            
            SetCursorPos(screen.X, screen.Y);

            var inputs = new[]
            {
            new INPUT { type = INPUT_MOUSE, mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_LEFTDOWN } },
            new INPUT { type = INPUT_MOUSE, mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_LEFTUP   } }
        };
            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        // 點擊某個控制項的正中心（常用）
        public static void ClickControlCenter(Control ctl)
        {
            var center = new Point(ctl.Width / 2, ctl.Height / 2);
            ClickAtClient(ctl, center.X, center.Y);
        }
    }

}
