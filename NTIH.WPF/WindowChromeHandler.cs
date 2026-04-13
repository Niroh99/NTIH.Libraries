using NTIH.WPF.Win32;
using NTIH.WPF.Win32.Enums;
using NTIH.WPF.Win32.Structs;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;

namespace NTIH.WPF
{
    public class WindowChromeHandler : DependencyObject
    {
        internal WindowChromeHandler(Window window)
        {
            _messageTable = new Dictionary<WindowMessage, MessageHandler>
            {
                { WindowMessage.SETTEXT, HandleSetTextOrIcon },
                { WindowMessage.SETICON, HandleSetTextOrIcon },
                { WindowMessage.NCACTIVATE, HandleNCActivate },
                { WindowMessage.NCCALCSIZE, HandleNCCalcSize },
                { WindowMessage.NCHITTEST, HandleNCHitTest },
                { WindowMessage.NCRBUTTONUP, HandleNCRButtonUp },
                { WindowMessage.SIZE, HandleSize },
                { WindowMessage.WINDOWPOSCHANGED, HandleWindowPosChanged }
            };

            Initialize(window);
        }

        #region Fields
        private const SWP _SwpFlags = SWP.FRAMECHANGED | SWP.NOSIZE | SWP.NOMOVE | SWP.NOZORDER | SWP.NOOWNERZORDER | SWP.NOACTIVATE;

        private readonly Dictionary<WindowMessage, MessageHandler> _messageTable;

        private Window _window;
        private IntPtr _hwnd;
        private HwndSource _hwndSource = null;
        private bool _isHooked = false;

        private WindowState _lastMenuState;

        /// <summary>
        /// Matrix of the HT values to return when responding to NC window messages.
        /// </summary>
        private static readonly HitTest[,] _HitTestBorders = new[,]
        {
            { HitTest.TOPLEFT,    HitTest.TOP,     HitTest.TOPRIGHT    },
            { HitTest.LEFT,       HitTest.CLIENT,  HitTest.RIGHT       },
            { HitTest.BOTTOMLEFT, HitTest.BOTTOM,  HitTest.BOTTOMRIGHT },
        };
        #endregion

        #region Initialzation
        private void Initialize(Window window)
        {
            UnsubscribeWindowEvents();

            _window = window;

            _hwnd = new WindowInteropHelper(_window).Handle;

            _window.Closed += Window_Closed;

            // Use whether we can get an HWND to determine if the Window has been loaded.
            if (_hwnd != IntPtr.Zero) ApplyCustomChrome();
            else _window.SourceInitialized += Window_SourceInitialized;
        }

        private void Window_SourceInitialized(object sender, EventArgs e)
        {
            UnsubscribeWindowEvents();

            _hwnd = new WindowInteropHelper(_window).Handle;

            _hwndSource = HwndSource.FromHwnd(_hwnd);

            ApplyCustomChrome();
        }

        private void UnsubscribeWindowEvents()
        {
            _window?.SourceInitialized -= Window_SourceInitialized;
        }

        private void RestoreStandardChromeState(bool isClosing)
        {
            VerifyAccess();

            if (_isHooked)
            {
                _hwndSource.RemoveHook(WndProc);
                _isHooked = false;
            }

            if (!isClosing && !_hwndSource.IsDisposed)
            {
                _window.InvalidateMeasure();
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            ChromelessWindowService.ClearWindowChromeHandler(_window);
            Detach();
        }

        internal void Detach()
        {
            UnsubscribeWindowEvents();

            RestoreStandardChromeState(true);
        }

        private void ApplyCustomChrome()
        {
            // Not yet hooked.
            if (_hwnd == IntPtr.Zero || _hwndSource.IsDisposed) return;

            if (!_isHooked)
            {
                _hwndSource.AddHook(WndProc);
                _isHooked = true;
            }

            // Force this the first time.
            UpdateSystemMenu(_window.WindowState);

            NativeMethods.SetWindowPos(_hwnd, IntPtr.Zero, 0, 0, 0, 0, _SwpFlags);
        }
        #endregion

        #region WindowProc and Message Handlers
        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            var message = (WindowMessage)msg;

            if (_messageTable.TryGetValue(message, out MessageHandler handler))
                return handler(message, wParam, lParam, out handled);

            return IntPtr.Zero;
        }

        private IntPtr HandleSetTextOrIcon(WindowMessage uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
        {
            bool modified = ModifyStyle(Win32.Enums.WindowStyle.VISIBLE, 0);

            // Setting the caption text and icon cause Windows to redraw the caption.
            // Letting the default WndProc handle the message without the WS_VISIBLE
            // style applied bypasses the redraw.
            IntPtr lRet = NativeMethods.DefWindowProc(_hwnd, uMsg, wParam, lParam);

            // Put back the style we removed.
            if (modified)
            {
                ModifyStyle(0, Win32.Enums.WindowStyle.VISIBLE);
            }
            handled = true;
            return lRet;
        }

        private IntPtr HandleNCActivate(WindowMessage uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
        {
            // Despite MSDN's documentation of lParam not being used,
            // calling DefWindowProc with lParam set to -1 causes Windows not to draw over the caption.

            // Directly call DefWindowProc with a custom parameter
            // which bypasses any other handling of the message.
            IntPtr lRet = NativeMethods.DefWindowProc(_hwnd, WindowMessage.NCACTIVATE, wParam, new IntPtr(-1));
            handled = true;
            return lRet;
        }

        private IntPtr HandleNCCalcSize(WindowMessage uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
        {
            // lParam is an [in, out] that can be either a RECT* (wParam == FALSE) or an NCCALCSIZE_PARAMS*.
            // Since the first field of NCCALCSIZE_PARAMS is a RECT and is the only field we care about
            // we can unconditionally treat it as a RECT.

            handled = true;

            CalculateNonClientArea(lParam);

            // Per MSDN for NCCALCSIZE, always return 0 when wParam == FALSE
            IntPtr retVal = IntPtr.Zero;

            if (wParam.ToInt32() != 0) // wParam == TRUE
            {
                retVal = new IntPtr(0);
            }

            return retVal;
        }

        private IntPtr HandleNCHitTest(WindowMessage uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
        {
            handled = true;

            var ht = DoNonClientHitTest(lParam);

            return new IntPtr((int)ht);
        }

        private IntPtr HandleNCRButtonUp(WindowMessage uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
        {
            NonClientRightMouseButtonUp(wParam, lParam);

            handled = false;
            return IntPtr.Zero;
        }

        private IntPtr HandleSize(WindowMessage uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
        {
            SizeChanged(wParam);

            // Still let the default WndProc handle this.
            handled = false;
            return IntPtr.Zero;
        }

        private IntPtr HandleWindowPosChanged(WindowMessage uMsg, IntPtr wParam, IntPtr lParam, out bool handled)
        {
            PositionChanged(lParam);

            // Still want to pass this to DefWndProc
            handled = false;
            return IntPtr.Zero;
        }
        #endregion

        #region private Methods
        /// <summary>Add and remove a native WindowStyle from the HWND.</summary>
        /// <param name="removeStyle">The styles to be removed.  These can be bitwise combined.</param>
        /// <param name="addStyle">The styles to be added.  These can be bitwise combined.</param>
        /// <returns>Whether the styles of the HWND were modified as a result of this call.</returns>
        private bool ModifyStyle(Win32.Enums.WindowStyle removeStyle, Win32.Enums.WindowStyle addStyle)
        {
            var dwStyle = (Win32.Enums.WindowStyle)NativeMethods.GetWindowLongPtr(_hwnd, (int)GWL.STYLE).ToInt32();

            var dwNewStyle = (dwStyle & ~removeStyle) | addStyle;

            if (dwStyle == dwNewStyle)
            {
                return false;
            }

            NativeMethods.SetWindowLongPtr(_hwnd, (int)GWL.STYLE, new IntPtr((int)dwNewStyle));
            return true;
        }

        /// <summary>
        /// Get the WindowState as the native HWND knows it to be.  This isn't necessarily the same as what Window thinks.
        /// </summary>
        private WindowState GetHwndState()
        {
            NativeMethods.GetWindowPlacement(_hwnd, out var windowPlacement);

            switch (windowPlacement.ShowCmd)
            {
                case ShowState.SW_SHOWMINIMIZED: return WindowState.Minimized;
                case ShowState.SW_SHOWMAXIMIZED: return WindowState.Maximized;
            }

            return WindowState.Normal;
        }

        /// <summary>
        /// Update the items in the system menu based on the current, or assumed, WindowState.
        /// </summary>
        /// <param name="assumeState">
        /// The state to assume that the Window is in.  This can be null to query the Window's state.
        /// </param>
        /// <remarks>
        /// We want to update the menu while we have some control over whether the caption will be repainted.
        /// </remarks>
        private void UpdateSystemMenu(WindowState? assumeState)
        {
            const MF mfEnabled = MF.ENABLED | MF.BYCOMMAND;
            const MF mfDisabled = MF.GRAYED | MF.DISABLED | MF.BYCOMMAND;

            WindowState state = assumeState ?? GetHwndState();

            if (assumeState != null || state != _lastMenuState)
            {
                _lastMenuState = state;

                bool modified = ModifyStyle(Win32.Enums.WindowStyle.VISIBLE, 0);
                IntPtr hmenu = NativeMethods.GetSystemMenu(_hwnd, false);
                if (IntPtr.Zero != hmenu)
                {
                    var dwStyle = (Win32.Enums.WindowStyle)NativeMethods.GetWindowLongPtr(_hwnd, (int)GWL.STYLE).ToInt32();

                    //bool canMinimize = Standard.Utility.IsFlagSet((int)dwStyle, (int)Win32.Enums.WindowStyle.MINIMIZEBOX);
                    //bool canMaximize = Standard.Utility.IsFlagSet((int)dwStyle, (int)Win32.Enums.WindowStyle.MAXIMIZEBOX);
                    //bool canSize = Standard.Utility.IsFlagSet((int)dwStyle, (int)Win32.Enums.WindowStyle.THICKFRAME);
                    bool canMinimize = dwStyle.HasFlag(Win32.Enums.WindowStyle.MINIMIZEBOX);
                    bool canMaximize = dwStyle.HasFlag(Win32.Enums.WindowStyle.MAXIMIZEBOX);
                    bool canSize = dwStyle.HasFlag(Win32.Enums.WindowStyle.THICKFRAME);

                    switch (state)
                    {
                        case WindowState.Maximized:
                            NativeMethods.EnableMenuItem(hmenu, SC.RESTORE, mfEnabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MOVE, mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.SIZE, mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MINIMIZE, canMinimize ? mfEnabled : mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MAXIMIZE, mfDisabled);
                            break;
                        case WindowState.Minimized:
                            NativeMethods.EnableMenuItem(hmenu, SC.RESTORE, mfEnabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MOVE, mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.SIZE, mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MINIMIZE, mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MAXIMIZE, canMaximize ? mfEnabled : mfDisabled);
                            break;
                        default:
                            NativeMethods.EnableMenuItem(hmenu, SC.RESTORE, mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MOVE, mfEnabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.SIZE, canSize ? mfEnabled : mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MINIMIZE, canMinimize ? mfEnabled : mfDisabled);
                            NativeMethods.EnableMenuItem(hmenu, SC.MAXIMIZE, canMaximize ? mfEnabled : mfDisabled);
                            break;
                    }
                }

                if (modified)
                {
                    ModifyStyle(0, Win32.Enums.WindowStyle.VISIBLE);
                }
            }
        }

        private void CalculateNonClientArea(IntPtr lParam)
        {
            NativeMethods.GetWindowPlacement(_hwnd, out var windowPlacement);

            // When maximizing windows, the OS is trying to take the window chrome into account and adds the size of the chrome to the new window size
            // Because we have no chrome, we are setting the size of the window to the size of the work area.
            if (windowPlacement.ShowCmd == ShowState.SW_MAXIMIZE)
            {
                var monitorHandle = NativeMethods.MonitorFromWindow(_hwnd, (uint)MONITOR.DEFAULTTONULL);

                if (monitorHandle == IntPtr.Zero)
                {
                    var normalPosition = new POINT
                    {
                        x = windowPlacement.NormalPosition.Left,
                        y = windowPlacement.NormalPosition.Top
                    };

                    monitorHandle = NativeMethods.MonitorFromPoint(normalPosition, (uint)MONITOR.DEFAULTTONULL);

                    if (monitorHandle == IntPtr.Zero) return;
                }

                var monitorInfo = new MONITORINFOEX();
                monitorInfo.Init();

                NativeMethods.GetMonitorInfo(monitorHandle, ref monitorInfo);

                var parameters = Marshal.PtrToStructure<NCCALCSIZE_PARAMS>(lParam);

                parameters.proposedNewCoordinates.Left = monitorInfo.WorkArea.Left;
                parameters.proposedNewCoordinates.Top = monitorInfo.WorkArea.Top;
                parameters.proposedNewCoordinates.Right = monitorInfo.WorkArea.Right;
                parameters.proposedNewCoordinates.Bottom = monitorInfo.WorkArea.Bottom;

                Marshal.StructureToPtr(parameters, lParam, false);
            }
        }

        private HitTest GetHTFromResizeGripDirection(ResizeGripDirection direction)
        {
            bool compliment = _window.FlowDirection == FlowDirection.RightToLeft;

            switch (direction)
            {
                case ResizeGripDirection.Bottom:
                    return HitTest.BOTTOM;
                case ResizeGripDirection.BottomLeft:
                    return compliment ? HitTest.BOTTOMRIGHT : HitTest.BOTTOMLEFT;
                case ResizeGripDirection.BottomRight:
                    return compliment ? HitTest.BOTTOMLEFT : HitTest.BOTTOMRIGHT;
                case ResizeGripDirection.Left:
                    return compliment ? HitTest.RIGHT : HitTest.LEFT;
                case ResizeGripDirection.Right:
                    return compliment ? HitTest.LEFT : HitTest.RIGHT;
                case ResizeGripDirection.Top:
                    return HitTest.TOP;
                case ResizeGripDirection.TopLeft:
                    return compliment ? HitTest.TOPRIGHT : HitTest.TOPLEFT;
                case ResizeGripDirection.TopRight:
                    return compliment ? HitTest.TOPLEFT : HitTest.TOPRIGHT;
                default:
                    return HitTest.NOWHERE;
            }
        }

        private HitTest HitTestNonClientArea(Rect windowPosition, Point mousePosition)
        {
            // Determine if hit test is for resizing, default middle (1,1).
            int uRow = 1;
            int uCol = 1;
            bool onResizeBorder = false;

            var captionHeight = ChromelessWindowService.GetCaptionHeight(_window);
            var resizeBorderThickness = ChromelessWindowService.GetResizeBorderThickness(_window);

            // Determine if the point is at the top or bottom of the window.
            if (mousePosition.Y >= windowPosition.Top && mousePosition.Y < windowPosition.Top + Math.Max(resizeBorderThickness.Top, captionHeight))
            {
                onResizeBorder = (mousePosition.Y < (windowPosition.Top + resizeBorderThickness.Top));
                uRow = 0; // top (caption or resize border)
            }
            else if (mousePosition.Y < windowPosition.Bottom && mousePosition.Y >= windowPosition.Bottom - (int)resizeBorderThickness.Bottom)
            {
                uRow = 2; // bottom
            }

            // Determine if the point is at the left or right of the window.
            if (mousePosition.X >= windowPosition.Left && mousePosition.X < windowPosition.Left + (int)resizeBorderThickness.Left)
            {
                uCol = 0; // left side
            }
            else if (mousePosition.X < windowPosition.Right && mousePosition.X >= windowPosition.Right - resizeBorderThickness.Right)
            {
                uCol = 2; // right side
            }

            // If the cursor is in one of the top edges by the caption bar, but below the top resize border,
            // then resize left-right rather than diagonally.
            if (uRow == 0 && uCol != 1 && !onResizeBorder)
            {
                uRow = 1;
            }

            HitTest ht = _HitTestBorders[uRow, uCol];

            if (ht == HitTest.TOP && !onResizeBorder)
            {
                ht = HitTest.CAPTION;
            }

            return ht;
        }

        private HitTest DoNonClientHitTest(IntPtr lParam)
        {
            DpiScale dpi = VisualTreeHelper.GetDpi(_window);

            // Let the system know if we consider the mouse to be in our effective non-client area.
            var mousePositionOnScreen = new POINT { x = Utility.GET_X_LPARAM(lParam), y = Utility.GET_Y_LPARAM(lParam) };

            NativeMethods.GetWindowRect(_hwnd, out var windowPosition);

            var mousePositionOnWindow = mousePositionOnScreen;

            mousePositionOnWindow.Offset(-windowPosition.Left, -windowPosition.Top);

            var logicalMousePositionOnWindow = DpiHelper.DevicePixelsToLogical(mousePositionOnWindow, dpi.DpiScaleX, dpi.DpiScaleY);

            // If the app is asking for content to be treated as client then that takes precedence over everything, even DWM caption buttons.
            // This allows apps to set the glass frame to be non-empty, still cover it with WPF content to hide all the glass,
            // yet still get DWM to draw a drop shadow.
            IInputElement inputElement = _window.InputHitTest(logicalMousePositionOnWindow);

            if (inputElement != null)
            {
                if (WindowChrome.GetIsHitTestVisibleInChrome(inputElement)) return HitTest.CLIENT;

                ResizeGripDirection direction = WindowChrome.GetResizeGripDirection(inputElement);

                if (direction != ResizeGripDirection.None) return GetHTFromResizeGripDirection(direction);
            }

            return HitTestNonClientArea(DpiHelper.DeviceRectToLogical(windowPosition, dpi.DpiScaleX, dpi.DpiScaleY), DpiHelper.DevicePixelsToLogical(mousePositionOnScreen, dpi.DpiScaleX, dpi.DpiScaleY));
        }

        private void NonClientRightMouseButtonUp(IntPtr wParam, IntPtr lParam)
        {
            // Emulate the system behavior of clicking the right mouse button over the caption area
            // to bring up the system menu.
            if (HitTest.CAPTION == (HitTest)wParam.ToInt32())
            {
                DpiScale dpi = VisualTreeHelper.GetDpi(_window);

                var point = new POINT
                {
                    x = Utility.GET_X_LPARAM(lParam),
                    y = Utility.GET_Y_LPARAM(lParam)
                };

                var logicalPoint = DpiHelper.DevicePixelsToLogical(point, dpi.DpiScaleX, dpi.DpiScaleY);

                SystemCommands.ShowSystemMenu(_window, logicalPoint);
            }
        }

        private void SizeChanged(IntPtr wParam)
        {
            const int SIZE_MAXIMIZED = 2;

            // Force when maximized.
            // We can tell what's happening right now, but the Window doesn't yet know it's
            // maximized.  Not forcing this update will eventually cause the
            // default caption to be drawn.
            WindowState? state = null;

            if (wParam.ToInt32() == SIZE_MAXIMIZED)
            {
                state = WindowState.Maximized;
            }

            UpdateSystemMenu(state);
        }

        private void PositionChanged(IntPtr lParam)
        {
            // http://blogs.msdn.com/oldnewthing/archive/2008/01/15/7113860.aspx
            // The WM_WINDOWPOSCHANGED message is sent at the end of the window
            // state change process. It sort of combines the other state change
            // notifications, WM_MOVE, WM_SIZE, and WM_SHOWWINDOW. But it doesn't
            // suffer from the same limitations as WM_SHOWWINDOW, so you can
            // reliably use it to react to the window being shown or hidden.
            var windowPosition = Marshal.PtrToStructure<WINDOWPOS>(lParam);

            // We only care to take action when the window dimensions are changing.
            // Otherwise, we may get a StackOverflowException. 
            if (!windowPosition.flags.HasFlag(SWP.NOSIZE))
            {
                UpdateSystemMenu(null);
            }
        }
        #endregion

        internal delegate IntPtr MessageHandler(WindowMessage uMsg, IntPtr wParam, IntPtr lParam, out bool handled);

        public static class Utility
        {
            public static int GET_X_LPARAM(IntPtr lParam)
            {
                return LOWORD((int)lParam.ToInt64());
            }

            public static int GET_Y_LPARAM(IntPtr lParam)
            {
                // Avoid overflow for negative coordinates https://github.com/dotnet/wpf/issues/6777
                return HIWORD((int)lParam.ToInt64());
            }

            public static int LOWORD(int i)
            {
                return (short)(i & 0xFFFF);
            }

            public static int HIWORD(int i)
            {
                return (short)(i >> 16);
            }
        }

        public static class DpiHelper
        {
            [ThreadStatic]
            private static Matrix _transformToDevice;
            [ThreadStatic]
            private static Matrix _transformToDip;

            /// <summary>
            /// Convert a point in device independent pixels (1/96") to a point in the system coordinates.
            /// </summary>
            /// <param name="logicalPoint">A point in the logical coordinate system.</param>
            /// <returns>Returns the parameter converted to the system's coordinates.</returns>
            public static Point LogicalPixelsToDevice(Point logicalPoint, double dpiScaleX, double dpiScaleY)
            {
                _transformToDevice = Matrix.Identity;
                _transformToDevice.Scale(dpiScaleX, dpiScaleY);
                return _transformToDevice.Transform(logicalPoint);
            }

            /// <summary>
            /// Convert a point in system coordinates to a point in device independent pixels (1/96").
            /// </summary>
            /// <param name="logicalPoint">A point in the physical coordinate system.</param>
            /// <returns>Returns the parameter converted to the device independent coordinate system.</returns>
            public static Point DevicePixelsToLogical(POINT devicePoint, double dpiScaleX, double dpiScaleY)
            {
                _transformToDip = Matrix.Identity;
                _transformToDip.Scale(1d / dpiScaleX, 1d / dpiScaleY);
                return _transformToDip.Transform(new Point(devicePoint.x, devicePoint.y));
            }

            public static Rect LogicalRectToDevice(Rect logicalRectangle, double dpiScaleX, double dpiScaleY)
            {
                Point topLeft = LogicalPixelsToDevice(new Point(logicalRectangle.Left, logicalRectangle.Top), dpiScaleX, dpiScaleY);
                Point bottomRight = LogicalPixelsToDevice(new Point(logicalRectangle.Right, logicalRectangle.Bottom), dpiScaleX, dpiScaleY);

                return new Rect(topLeft, bottomRight);
            }

            public static Rect DeviceRectToLogical(RECT deviceRectangle, double dpiScaleX, double dpiScaleY)
            {
                Point topLeft = DevicePixelsToLogical(deviceRectangle.Position, dpiScaleX, dpiScaleY);
                Point bottomRight = DevicePixelsToLogical(new POINT { x = deviceRectangle.Right, y = deviceRectangle.Bottom }, dpiScaleX, dpiScaleY);

                return new Rect(topLeft, bottomRight);
            }

            public static Size LogicalSizeToDevice(Size logicalSize, double dpiScaleX, double dpiScaleY)
            {
                Point pt = LogicalPixelsToDevice(new Point(logicalSize.Width, logicalSize.Height), dpiScaleX, dpiScaleY);

                return new Size { Width = pt.X, Height = pt.Y };
            }

            public static Size DeviceSizeToLogical(SIZE deviceSize, double dpiScaleX, double dpiScaleY)
            {
                Point pt = DevicePixelsToLogical(new POINT { x = deviceSize.cx, y = deviceSize.cy }, dpiScaleX, dpiScaleY);

                return new Size(pt.X, pt.Y);
            }
        }
    }
}
