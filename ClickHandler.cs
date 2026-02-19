using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Au.Types;
using System.Runtime.InteropServices;
using System.Reflection;

class ClickHandler
{
    // Try to call LibreAutomate Au.A methods via reflection. If not available, fallback to SendInput.
    static bool TryUseLibreAutomate(string methodName, params object[] args)
    {
        try
        {
            var aType = Type.GetType("Au.A, Au");
            if (aType == null) aType = Type.GetType("Au.A");
            if (aType == null) return false;
            MethodInfo mi = aType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            if (mi == null) return false;
            mi.Invoke(null, args);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static void ClickAt(int x, int y)
    {
        // Try LibreAutomate A.MouseMove and A.MouseClick()
        bool used = false;
        if (TryUseLibreAutomate("MouseMove", new object[] { x, y })) used = true;
        if (TryUseLibreAutomate("MouseClick", new object[] { })) used = true;
        if (!used)
        {
            // fallback
            SetCursorPos(x, y);
            mouse_event(MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, (uint)x, (uint)y, 0, UIntPtr.Zero);
        }
    }

    public static void ClickRect(RECT r)
    {
        int cx = (r.left + r.right) / 2;
        int cy = (r.top + r.bottom) / 2;
        ClickAt(cx, cy);
    }

    public static void DoubleClickRect(RECT r)
    {
        int cx = (r.left + r.right) / 2;
        int cy = (r.top + r.bottom) / 2;
        bool used = false;
        if (TryUseLibreAutomate("MouseMove", new object[] { cx, cy })) used = true;
        if (TryUseLibreAutomate("MouseClick", new object[] { 2 })) used = true;
        if (!used)
        {
            SetCursorPos(cx, cy);
            mouse_event(MOUSEEVENTF_LEFTDOWN, (uint)cx, (uint)cy, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_LEFTUP, (uint)cx, (uint)cy, 0, UIntPtr.Zero);
            System.Threading.Thread.Sleep(100);
            mouse_event(MOUSEEVENTF_LEFTDOWN, (uint)cx, (uint)cy, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_LEFTUP, (uint)cx, (uint)cy, 0, UIntPtr.Zero);
        }
    }

    public static void MoveToRect(RECT r)
    {
        int cx = (r.left + r.right) / 2;
        int cy = (r.top + r.bottom) / 2;
        if (!TryUseLibreAutomate("MouseMove", new object[] { cx, cy }))
        {
            SetCursorPos(cx, cy);
        }
    }

    // PInvoke fallback
    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
    public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, UIntPtr dwExtraInfo);

    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;
}
