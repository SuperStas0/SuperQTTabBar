using System;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    sealed class MaximizeGuard
    {
        const int activationTime = 50;

        readonly Control owner;
        readonly IntPtr hwnd;
        bool wasZoomed;
        bool pending;
        int activated;

        public MaximizeGuard(Control owner, IntPtr hwnd)
        {
            this.owner = owner;
            this.hwnd = hwnd;
            wasZoomed = PInvoke.IsZoomed(hwnd);
            activated = Environment.TickCount - activationTime - 1;
        }

        public void onActivate(bool active)
        {
            if (active)
            {
                activated = Environment.TickCount;
            }
        }

        public void onPositionChanged()
        {
            if (PInvoke.IsZoomed(hwnd))
            {
                wasZoomed = true;
                return;
            }
            if (!wasZoomed || pending)
            {
                return;
            }
            var settled = PInvoke.GetForegroundWindow() == hwnd && Environment.TickCount - activated > activationTime;
            if (settled || PInvoke.IsIconic(hwnd) || !owner.IsHandleCreated)
            {
                wasZoomed = false;
                return;
            }
            pending = true;
            owner.BeginInvoke(new MethodInvoker(maximize));
        }

        void maximize()
        {
            pending = false;
            if (!PInvoke.IsWindow(hwnd) || PInvoke.IsZoomed(hwnd))
            {
                return;
            }
            if (PInvoke.IsIconic(hwnd))
            {
                wasZoomed = false;
                return;
            }
            PInvoke.ShowWindow(hwnd, SHOWWINDOW.SHOWMAXIMIZED);
        }
    }
}
