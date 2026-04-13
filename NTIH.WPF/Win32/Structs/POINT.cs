using System;
using System.Collections.Generic;
using System.Text;

namespace NTIH.WPF.Win32.Structs
{
    public struct POINT
    {
        public int x;
        public int y;

        public void Offset(int xOffset, int yOffset)
        {
            x += xOffset;
            y += yOffset;
        }
    }
}
