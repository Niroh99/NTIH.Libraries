using NTIH.WPF.Win32.Enums;
using NTIH.WPF.Win32.Structs;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace NTIH.WPF.Win32
{
    public static partial class NativeMethods
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool GetCursorPos(out POINT lpPoint);
    }
}
