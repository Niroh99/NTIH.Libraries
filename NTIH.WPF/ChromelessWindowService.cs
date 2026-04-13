
using NTIH.WPF.Win32;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace NTIH.WPF
{
    public class ChromelessWindowService
    {
        public static readonly DependencyProperty CaptionHeightProperty = DependencyProperty.RegisterAttached("CaptionHeight", typeof(double), typeof(ChromelessWindowService), new PropertyMetadata(0d));

        public static double GetCaptionHeight(DependencyObject obj)
        {
            return (double)obj.GetValue(CaptionHeightProperty);
        }

        public static void SetCaptionHeight(DependencyObject obj, double value)
        {
            obj.SetValue(CaptionHeightProperty, value);
        }

        public static readonly DependencyProperty ResizeBorderThicknessProperty = DependencyProperty.RegisterAttached("ResizeBorderThickness", typeof(Thickness), typeof(ChromelessWindowService), new PropertyMetadata(new Thickness(0)));

        public static Thickness GetResizeBorderThickness(DependencyObject obj)
        {
            return (Thickness)obj.GetValue(ResizeBorderThicknessProperty);
        }

        public static void SetResizeBorderThickness(DependencyObject obj, Thickness value)
        {
            obj.SetValue(ResizeBorderThicknessProperty, value);
        }

        private static readonly DependencyPropertyKey WindowChromeHandlerPropertyKey = DependencyProperty.RegisterAttachedReadOnly("WindowChromeHandler", typeof(WindowChromeHandler), typeof(ChromelessWindowService), new PropertyMetadata(null));
        public static readonly DependencyProperty WindowChromeHandlerProperty = WindowChromeHandlerPropertyKey.DependencyProperty;

        public static WindowChromeHandler GetWindowChromeHandler(DependencyObject obj)
        {
            return (WindowChromeHandler)obj.GetValue(ResizeBorderThicknessProperty);
        }

        private static void SetWindowChromeHandler(DependencyObject obj, WindowChromeHandler value)
        {
            obj.SetValue(WindowChromeHandlerPropertyKey, value);
        }

        public static void AttachTo(Window window)
        {
            if (window == null) return;

            var handler = new WindowChromeHandler(window);

            SetWindowChromeHandler(window, handler);
        }

        public static void Detach(Window window)
        {
            if (window == null) return;

            var handler = GetWindowChromeHandler(window);

            if (handler == null) return;

            handler.Detach();

            ClearWindowChromeHandler(window);
        }

        internal static void ClearWindowChromeHandler(Window window)
        {
            SetWindowChromeHandler(window, null);
        }
    }
}