using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace NTIH.WPF.Win32.Structs
{
    [StructLayout(LayoutKind.Sequential)]
    public struct NCCALCSIZE_PARAMS
    {
        public RECT proposedNewCoordinates;
        public RECT CoordinatesBeforeMoveOrResize;
        public RECT clientAreaBeforeMoveOrResize;

        public WINDOWPOS lppos;
    }
}
