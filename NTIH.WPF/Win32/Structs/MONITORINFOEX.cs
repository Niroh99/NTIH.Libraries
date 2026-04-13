using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace NTIH.WPF.Win32.Structs
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public struct MONITORINFOEX
    {
        public int Size;

        public RECT Monitor;

        public RECT WorkArea;

        public uint Flags;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = NativeMethods.CCHDEVICENAME)]
        public string DeviceName;

        public void Init()
        {
            this.Size = 40 + 2 * NativeMethods.CCHDEVICENAME;
            this.DeviceName = string.Empty;
        }
    }
}
