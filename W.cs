using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace Cyre
{
    public class W : Window
    {
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int s);
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr d);
        [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr d, ref ˢB i, uint u, out IntPtr b, IntPtr s, uint o);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr d);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr d, IntPtr o);
        [DllImport("user32.dll")] static extern IntPtr BeginDeferWindowPos(int n);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr CreateWindowEx(int e, string c, string t, int s, int x, int y, int w, int h, IntPtr p, IntPtr m, IntPtr i, IntPtr v);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr DefWindowProc(IntPtr h, int m, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] static extern IntPtr DeferWindowPos(IntPtr i, IntPtr h, IntPtr a, int x, int y, int w, int t, uint f);
        [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr h);
        [DllImport("user32.dll")] static extern bool EndDeferWindowPos(IntPtr i);
        [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr h, ref ˢM i);
        [DllImport("user32.dll")] static extern bool GetCursorPos(out ˢP p);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out ˢR r);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll")] static extern IntPtr LoadCursor(IntPtr i, IntPtr c);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, int f);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern ushort RegisterClassEx(ref ˢWC c);
        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int t, uint f);
        [DllImport("user32.dll")] static extern bool UpdateLayeredWindow(IntPtr h, IntPtr d, ref ˢP p, ref ˢP s, IntPtr m, ref ˢP o, uint k, ref uint b, uint f);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string a, string i);
        [StructLayout(LayoutKind.Sequential)] struct ˢR { public int l, t, r, b; public int W => r - l; public int H => b - t; }
        [StructLayout(LayoutKind.Sequential)] struct ˢWP { readonly IntPtr h, ha; public int x, y, cx, cy; public uint f; }
        [StructLayout(LayoutKind.Sequential)] struct ˢM { public int c; ˢR m; public ˢR w; readonly uint d; }
        [StructLayout(LayoutKind.Sequential)] struct ˢP { public int x, y; }
        [StructLayout(LayoutKind.Sequential)] struct ˢB { public uint s; public int w, h; public ushort p, bc; readonly uint c, i; readonly int x, y; readonly uint u, ci, b; }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct ˢWC { public uint c; readonly uint s; public IntPtr p; readonly int ce, we; public IntPtr h; readonly IntPtr i; public IntPtr ic; readonly IntPtr b; readonly string m; public string n; readonly IntPtr hi; }

        IntPtr ᵛh, ᵛd; GE[] ᵛg; int ᵛr, ᵛz; int[] ᵛp, ᵛq; Color ᵛc;
        static bool ᵛcr(Window w) => w.ResizeMode == ResizeMode.CanResize || w.ResizeMode == ResizeMode.CanResizeWithGrip;

        static DependencyProperty ΔR(string n, object v, ValidateValueCallback p = null) => DependencyProperty.Register(n, v.GetType(), typeof(W), new PropertyMetadata(v, (s, a) =>
        {
            W O = (W)s;
            if (a.NewValue is double && O.ᵛg != null) O.ᵛg[0].ᵛw = 0;
            O.UG();
        }), p);
        static readonly DependencyProperty ΔA = ΔR("ΩA", SystemColors.ActiveBorderColor), ΔI = ΔR("ΩI", SystemColors.InactiveBorderColor), ΔS = ΔR("ΩS", 18.0, V => (double)V >= 0.0 && (double)V <= 64.0);

        public Color ΩA { get => (Color)GetValue(ΔA); set => SetValue(ΔA, value); }
        public Color ΩI { get => (Color)GetValue(ΔI); set => SetValue(ΔI, value); }
        public double ΩS { get => (double)GetValue(ΔS); set => SetValue(ΔS, value); }

        static readonly MouseButtonEventHandler SCH = (s, a) =>
        {
            Window w = GetWindow((DependencyObject)s);
            if (w == null) return;
            IntPtr h = (PresentationSource.FromVisual(w) as HwndSource)?.Handle ?? IntPtr.Zero;
            if (h == IntPtr.Zero) return;
            a.Handled = true;
            if (a.ClickCount < 2) { ReleaseCapture(); SendMessage(h, 161, (IntPtr)2, IntPtr.Zero); }
            else if (w.WindowState == WindowState.Maximized || ᵛcr(w))
                SendMessage(h, 274, (IntPtr)(w.WindowState == WindowState.Maximized ? 61728 : 61488), IntPtr.Zero);
        };

        public static readonly DependencyProperty ΩCProperty = DependencyProperty.RegisterAttached("ΩC", typeof(bool), typeof(W), new PropertyMetadata(false, (s, a) =>
        {
            if (!(s is UIElement u)) return;
            u.MouseLeftButtonDown -= SCH;
            u.MouseRightButtonUp -= SCH;
            if ((bool)a.NewValue) { u.MouseLeftButtonDown += SCH; u.MouseRightButtonUp += SCH; }
        }));
        public static void SetΩC(DependencyObject d, bool v) => d.SetValue(ΩCProperty, v);
        public static bool GetΩC(DependencyObject d) => (bool)d.GetValue(ΩCProperty);

        void B(RoutedCommand c, Action<Window> a) => CommandBindings.Add(new CommandBinding(c, (s, _) => a(this), (_, e) => e.CanExecute = true));

        public W()
        {
            WindowStyle = WindowStyle.None;
            SourceInitialized += delegate
            {
                if (!(PresentationSource.FromVisual(this) is HwndSource s) || (ᵛh = s.Handle) == IntPtr.Zero) return;
                s.AddHook(WP);
                SetWindowLong(ᵛh, -16, FS(GetWindowLong(ᵛh, -16)));
                SetWindowPos(ᵛh, IntPtr.Zero, 0, 0, 0, 0, 55);
                int v = 1;
                DwmSetWindowAttribute(ᵛh, 2, ref v, 4);
                SetWindowTheme(ᵛh, string.Empty, string.Empty);
                DwmSetWindowAttribute(ᵛh, 33, ref v, 4);
                v = -2;
                DwmSetWindowAttribute(ᵛh, 34, ref v, 4);
                ᵛg = new[] { new GE(this, 0), new GE(this, 1), new GE(this, 2), new GE(this, 3) };
                UG();
            };
            Closed += delegate
            {
                ᵛr += 2;
                HwndSource.FromHwnd(ᵛh)?.RemoveHook(WP);
                if (ᵛg != null)
                    foreach (GE g in ᵛg)
                    {
                        if (g.ᵛhw == IntPtr.Zero) continue;
                        DestroyWindow(g.ᵛhw);
                        g.ᵛhw = IntPtr.Zero; g.ᵛb = false;
                    }
                if (ᵛd != IntPtr.Zero) DeleteDC(ᵛd);
                ᵛg = null; ᵛp = ᵛq = null; ᵛh = ᵛd = IntPtr.Zero;
            };
            void E(object s, EventArgs a) { UG(); }
            Activated += E; Deactivated += E; StateChanged += E;
            IsVisibleChanged += delegate { UG(); };
            B(SystemCommands.MinimizeWindowCommand, SystemCommands.MinimizeWindow);
            B(SystemCommands.MaximizeWindowCommand, SystemCommands.MaximizeWindow);
            B(SystemCommands.RestoreWindowCommand, SystemCommands.RestoreWindow);
            B(SystemCommands.CloseWindowCommand, SystemCommands.CloseWindow);
        }

        IntPtr WP(IntPtr h, int m, IntPtr w, IntPtr l, ref bool b)
        {
            switch (m)
            {
                case 131:
                    b = true;
                    if (l != IntPtr.Zero && IsZoomed(h))
                    {
                        ˢM mi = new ˢM { c = 40 };
                        if (GetMonitorInfo(MonitorFromWindow(h, 2), ref mi)) Marshal.StructureToPtr(mi.w, l, false);
                    }
                    return IntPtr.Zero;
                case 133: b = true; return IntPtr.Zero;
                case 134: b = true; return (IntPtr)1;
                case 124 when w.ToInt32() == -16 && l != IntPtr.Zero: Marshal.WriteInt32(l, 4, FS(Marshal.ReadInt32(l, 4))); break;
                case 274:
                    int c = w.ToInt32() & 65520;
                    if (c == 61472 || c == 61488 || c == 61728 && (IsIconic(h) || IsZoomed(h))) RS(true);
                    else if (c == 61440 || c == 61456) RS(false);
                    break;
                case 5:
                    int z = w.ToInt32();
                    if (z == 1 || z == 2) RS(true);
                    else if (z == 0)
                    {
                        if ((ᵛr & 1) == 0) UG();
                        else if (SystemParameters.MinimizeAnimation)
                        {
                            _ = RD();
                            async Task RD()
                            {
                                int r = ᵛr += 2;
                                await Task.Delay(200);
                                if (ᵛg == null || r != ᵛr) return;
                                ᵛr &= ~1;
                                UG();
                            }
                        }
                        else RS(false);
                    }
                    break;
                case 24:
                    if (w == IntPtr.Zero) DP(true); else UG();
                    break;
                case 70:
                    if (l == IntPtr.Zero || ᵛg == null || (ᵛr & 1) != 0) break;
                    ˢWP p = Marshal.PtrToStructure<ˢWP>(l);
                    if ((p.f & 128) != 0) { DP(true); break; }
                    if (!GetWindowRect(h, out ˢR o)) break;
                    if ((p.f & 2) == 0) { o.r += p.x - o.l; o.b += p.y - o.t; o.l = p.x; o.t = p.y; }
                    if ((p.f & 1) == 0) { o.r = o.l + p.cx; o.b = o.t + p.cy; }
                    if (o.W > 0 && o.H > 0) UG(o);
                    break;
                case 71: UG(); break;
                case 126:
                case 736:
                    if (ᵛg != null) ᵛg[0].ᵛw = 0;
                    UG();
                    break;
            }
            return IntPtr.Zero;
        }

        void RS(bool b) { ᵛr = (ᵛr + 2 & ~1) | (b ? 1 : 0); if (b) DP(true); else UG(); }
        int FS(int s) { s = (s | 13107200) & ~458752; return s | (ResizeMode == ResizeMode.CanMinimize ? 131072 : ResizeMode == ResizeMode.NoResize ? 0 : 458752); }

        int[] GP(int z, Color c)
        {
            if (ᵛp != null && ᵛz == z && ᵛc == c) return ᵛp;
            int[] p = new int[z * (z + 1)];
            int P(double d) => (d = 1 - d / (z + 1)) <= 0 ? 0 : (int)Math.Round(c.A * d * d) is int a ? a << 24 | c.R * a / 255 << 16 | c.G * a / 255 << 8 | c.B * a / 255 : 0;
            for (int x = 0; x < z; x++) p[x] = P(x + 1);
            for (int y = 0; y < z; y++) for (int x = 0; x <= y; x++) p[z + y * z + x] = p[z + x * z + y] = P(Math.Sqrt((x + 1) * (x + 1) + (y + 1) * (y + 1)));
            ᵛz = z; ᵛc = c; return ᵛp = p;
        }

        void UG(ˢR? r = null)
        {
            ˢR R = r.GetValueOrDefault();
            if (ᵛg == null || (ᵛr & 1) != 0 || ᵛh == IntPtr.Zero || ΩS <= 0.0 || !IsWindowVisible(ᵛh) || IsIconic(ᵛh) || IsZoomed(ᵛh) || (!r.HasValue && !GetWindowRect(ᵛh, out R)) || R.W <= 0 || R.H <= 0) { DP(true); return; }
            GE g = ᵛg[0];
            int d = g.ᵛw > 0 ? g.ᵛw : Math.Max(1, (int)Math.Round(ΩS * VisualTreeHelper.GetDpi(this).DpiScaleX));
            Color c = IsActive ? ΩA : ΩI;
            bool s = g.ᵛb && g.ᵛx == R.l - d && g.ᵛy == R.t - d && g.ᵛw == d && g.ᵛh == R.H + d * 2 && ᵛg[1].ᵛw == R.W && g.ᵛpc == c && IsWindowVisible(g.ᵛhw);
            for (int i = 1; s && i < ᵛg.Length; i++) s = ᵛg[i].ᵛb && IsWindowVisible(ᵛg[i].ᵛhw);
            if (s) return;
            ᵛg[0].U(R.l - d, R.t - d, d, R.H + d * 2, c);
            ᵛg[1].U(R.l, R.t - d, R.W, d, c);
            ᵛg[2].U(R.r, R.t - d, d, R.H + d * 2, c);
            ᵛg[3].U(R.l, R.b, R.W, d, c);
            DP(false);
        }

        void DP(bool h)
        {
            if (ᵛg == null) return;
            if (h)
            {
                foreach (GE g in ᵛg) SetWindowPos(g.ᵛhw, IntPtr.Zero, 0, 0, 0, 0, 1687);
                return;
            }
            IntPtr d = BeginDeferWindowPos(ᵛg.Length), P = ᵛh;
            if (d != IntPtr.Zero)
            {
                foreach (GE g in ᵛg)
                {
                    d = DeferWindowPos(d, g.ᵛhw, P, g.ᵛx, g.ᵛy, g.ᵛw, g.ᵛh, 1616);
                    if (d == IntPtr.Zero) break;
                    P = g.ᵛhw;
                }
                if (d != IntPtr.Zero && EndDeferWindowPos(d)) return;
            }
            P = ᵛh;
            foreach (GE g in ᵛg)
            {
                SetWindowPos(g.ᵛhw, P, g.ᵛx, g.ᵛy, g.ᵛw, g.ᵛh, 1616);
                P = g.ᵛhw;
            }
        }

        sealed class GE
        {
            [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate IntPtr ᵛd(IntPtr H, int M, IntPtr W, IntPtr L);
            static readonly IntPtr ᵛi = Marshal.GetHINSTANCE(typeof(GE).Module);
            static readonly string ᵛc = $"{typeof(GE).FullName}.{ᵛi}.{AppDomain.CurrentDomain.Id}";
            static readonly ᵛd WP = (h, m, w, l) =>
            {
                if (ᵛdg == null || !ᵛdg.TryGetValue(h, out GE g)) return DefWindowProc(h, m, w, l);
                switch (m)
                {
                    case 132:
                        if (!ᵛcr(g.ᵛo) || !GetCursorPos(out ˢP P)) return (IntPtr)18;
                        int X = P.x - g.ᵛx, Y = P.y - g.ᵛy;
                        int T = (g.ᵛs & 1) == 0 ? g.ᵛw : g.ᵛh;
                        switch (g.ᵛs)
                        {
                            case 0: return (IntPtr)(Y < T ? 13 : Y >= g.ᵛh - T ? 16 : 10);
                            case 1: return (IntPtr)(X < T ? 13 : X >= g.ᵛw - T ? 14 : 12);
                            case 2: return (IntPtr)(Y < T ? 14 : Y >= g.ᵛh - T ? 17 : 11);
                            default: return (IntPtr)(X < T ? 16 : X >= g.ᵛw - T ? 17 : 15);
                        }
                    case 161: case 163: SetForegroundWindow(g.ᵛo.ᵛh); ReleaseCapture(); return SendMessage(g.ᵛo.ᵛh, m, w, l);
                    case 33: return (IntPtr)3;
                    case 20: return (IntPtr)1;
                    case 130: ᵛdg.Remove(h); break;
                }
                return DefWindowProc(h, m, w, l);
            };
            [ThreadStatic] static Dictionary<IntPtr, GE> ᵛdg;
            readonly W ᵛo;
            readonly int ᵛs;
            public IntPtr ᵛhw;
            public int ᵛx, ᵛy, ᵛw, ᵛh;
            public bool ᵛb;
            public Color ᵛpc;

            static GE()
            {
                ˢWC wc = new ˢWC { c = (uint)Marshal.SizeOf<ˢWC>(), p = Marshal.GetFunctionPointerForDelegate(WP), h = ᵛi, n = ᵛc, ic = LoadCursor(IntPtr.Zero, (IntPtr)32512) };
                RegisterClassEx(ref wc);
            }

            public GE(W w, int s)
            {
                ᵛo = w; ᵛs = s;
                ᵛhw = CreateWindowEx(134742144, ᵛc, null, int.MinValue, 0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, ᵛi, IntPtr.Zero);
                if (ᵛhw != IntPtr.Zero) (ᵛdg ?? (ᵛdg = new Dictionary<IntPtr, GE>(4)))[ᵛhw] = this;
            }

            public void U(int x, int y, int w, int h, Color c)
            {
                if (ᵛhw == IntPtr.Zero || w <= 0 || h <= 0) return;
                ᵛx = x; ᵛy = y;
                if (ᵛb && w == ᵛw && h == ᵛh && c == ᵛpc) return;
                ᵛw = w; ᵛh = h; ᵛpc = c;
                int l;
                try { l = checked(w * h); }
                catch (OverflowException) { ᵛb = false; return; }
                int[] p = ᵛo.ᵛq;
                if (p == null || p.Length < l) p = ᵛo.ᵛq = new int[Math.Max(l, (p?.Length ?? 0) * 2)];
                int t = (ᵛs & 1) == 0 ? w : h;
                int[] q = ᵛo.GP(t, c);
                if ((ᵛs & 1) != 0)
                {
                    int k = 0;
                    for (int f = 0; f < h; f++)
                    {
                        int v = q[ᵛs == 1 ? t - f - 1 : f], e = k + w;
                        while (k < e) p[k++] = v;
                    }
                }
                else
                {
                    bool b = ᵛs == 0;
                    int i = t * w;
                    for (int f = 0; f < w; f++) p[i + f] = q[b ? t - f - 1 : f];
                    for (int f = 0; f < t; f++)
                    {
                        int a = f * w, A = (h - f - 1) * w;
                        for (int ff = 0; ff < w; ff++)
                            p[a + ff] = p[A + ff] = q[t + (t - f - 1) * t + (b ? t - ff - 1 : ff)];
                    }
                    for (int f = t + 1; f < h - t; f++) Array.Copy(p, i, p, f * w, w);
                }
                ᵛb = false;
                IntPtr m = ᵛo.ᵛd;
                if (m == IntPtr.Zero && (m = ᵛo.ᵛd = CreateCompatibleDC(IntPtr.Zero)) == IntPtr.Zero) return;
                ˢB bi = new ˢB { s = 40, w = w, h = -h, p = 1, bc = 32 };
                IntPtr ib = IntPtr.Zero, o = IntPtr.Zero;
                try
                {
                    ib = CreateDIBSection(IntPtr.Zero, ref bi, 0, out IntPtr B, IntPtr.Zero, 0);
                    if (ib == IntPtr.Zero || B == IntPtr.Zero) return;
                    o = SelectObject(m, ib);
                    if (o == IntPtr.Zero || o == (IntPtr)(-1)) return;
                    Marshal.Copy(p, 0, B, l);
                    ˢP D = new ˢP { x = x, y = y }, S = new ˢP(), Z = new ˢP { x = w, y = h };
                    uint F = 33488896;
                    ᵛb = UpdateLayeredWindow(ᵛhw, IntPtr.Zero, ref D, ref Z, m, ref S, 0, ref F, 2);
                }
                finally
                {
                    _ = o != IntPtr.Zero && o != (IntPtr)(-1) ? SelectObject(m, o) : IntPtr.Zero;
                    _ = ib != IntPtr.Zero && DeleteObject(ib);
                }
            }
        }
    }
}
