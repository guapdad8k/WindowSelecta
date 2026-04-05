using System;
using System.Runtime.InteropServices;
using System.Text;

public class ScreenJumper
{
    // api imports
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRect(IntPtr hwnd, out RECT lpRect);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern int GetWindowTextLength(IntPtr hWnd);

    private const uint MONITOR_DEFAULTTONEAREST = 2;

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }


    public void SwitchToOtherScreen(bool changeFocus, bool moveCursor)
    {
        IntPtr currentWindow = GetForegroundWindow();
        IntPtr currentMonitor = MonitorFromWindow(currentWindow, MONITOR_DEFAULTTONEAREST);
        EnumWindows((hWnd, lParam) =>
        {
            if (IsWindowVisible(hWnd) && GetWindowTextLength(hWnd) > 0)
            {
                IntPtr windowMonitor = MonitorFromWindow(hWnd, MONITOR_DEFAULTTONEAREST);
                if (windowMonitor != currentMonitor && windowMonitor != IntPtr.Zero)
                {
                    if (changeFocus)
                    {
                        SetForegroundWindow(hWnd);
                    }
                    if (moveCursor)
                    {
                        CenterCursorOnWindow(hWnd);
                    }

                    return false; 
                }
            }
            return true; 
        }, IntPtr.Zero);
    }

    private void CenterCursorOnWindow(IntPtr hWnd)
    {
        if (GetWindowRect(hWnd, out RECT rect))
        {
            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;

            int centerX = rect.Left + (width / 2);
            int centerY = rect.Top + (height / 2); // this should be the center of any res 

            SetCursorPos(centerX, centerY);
        }
    }
}