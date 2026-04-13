using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace NTIH.WPF.Interfaces
{
    public interface IHeaderContentInfo
    {
        public VerticalAlignment VerticalHeaderAlignment { get; set; }

        public HorizontalAlignment HorizontalHeaderAlignment { get; set; }

        public Thickness HeaderPadding { get; set; }
    }
}
