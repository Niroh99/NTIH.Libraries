using NTIH.WPF.Interfaces;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NTIH.WPF.Controls
{
    public class ExpanderEx : Expander, IHeaderContentInfo
    {
        public const string ExpanderToggleButtonStyleKey = "ExpanderExToggleButtonStyle";

        static ExpanderEx()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ExpanderEx), new FrameworkPropertyMetadata(typeof(ExpanderEx)));
        }

        public static readonly DependencyProperty VerticalHeaderAlignmentProperty = DependencyProperty.Register(nameof(VerticalHeaderAlignment), typeof(VerticalAlignment), typeof(ExpanderEx), new PropertyMetadata(VerticalAlignment.Center));
        public VerticalAlignment VerticalHeaderAlignment
        {
            get { return (VerticalAlignment)GetValue(VerticalHeaderAlignmentProperty); }
            set { SetValue(VerticalHeaderAlignmentProperty, value); }
        }

        public static readonly DependencyProperty HorizontalHeaderAlignmentProperty = DependencyProperty.Register(nameof(HorizontalHeaderAlignment), typeof(HorizontalAlignment), typeof(ExpanderEx), new PropertyMetadata(HorizontalAlignment.Left));
        public HorizontalAlignment HorizontalHeaderAlignment
        {
            get { return (HorizontalAlignment)GetValue(HorizontalHeaderAlignmentProperty); }
            set { SetValue(HorizontalHeaderAlignmentProperty, value); }
        }

        public static readonly DependencyProperty HeaderPaddingProperty = DependencyProperty.Register(nameof(HeaderPadding), typeof(Thickness), typeof(ExpanderEx), new PropertyMetadata(new Thickness()));
        public Thickness HeaderPadding
        {
            get { return (Thickness)GetValue(HeaderPaddingProperty); }
            set { SetValue(HeaderPaddingProperty, value); }
        }
    }
}
