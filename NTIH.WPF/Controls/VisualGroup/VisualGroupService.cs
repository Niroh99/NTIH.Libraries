using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace NTIH.WPF.Controls.VisualGroup
{
    public static class VisualGroupService
    {
        public static readonly DependencyProperty IsGroupingEnabledProperty = DependencyProperty.RegisterAttached("IsGroupingEnabled", typeof(bool), typeof(VisualGroupService), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));
        
        public static bool GetIsGroupingEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsGroupingEnabledProperty);
        }

        public static void SetIsGroupingEnabled(DependencyObject obj, bool value)
        {
            obj.SetValue(IsGroupingEnabledProperty, value);
        }

        private static readonly DependencyPropertyKey OrientationPropertyKey = DependencyProperty.RegisterAttachedReadOnly(nameof(Orientation), typeof(Orientation), typeof(VisualGroupService), new FrameworkPropertyMetadata(Orientation.Horizontal, FrameworkPropertyMetadataOptions.Inherits));
        public static readonly DependencyProperty OrientationProperty = OrientationPropertyKey.DependencyProperty;

        public static Orientation GetOrientation(DependencyObject element)
        {
            return (Orientation)element.GetValue(OrientationProperty);
        }

        internal static void SetOrientation(DependencyObject element, Orientation value)
        {
            element.SetValue(OrientationPropertyKey, value);
        }

        private static readonly DependencyPropertyKey FirstSuggestedCornerRadiusPropertyKey = DependencyProperty.RegisterAttachedReadOnly("FirstSuggestedCornerRadius", typeof(CornerRadius), typeof(VisualGroupService), new FrameworkPropertyMetadata(new CornerRadius(0), FrameworkPropertyMetadataOptions.Inherits));
        public static readonly DependencyProperty FirstSuggestedCornerRadiusProperty = FirstSuggestedCornerRadiusPropertyKey.DependencyProperty;

        public static CornerRadius GetFirstSuggestedCornerRadius(DependencyObject obj)
        {
            return (CornerRadius)obj.GetValue(FirstSuggestedCornerRadiusProperty);
        }

        internal static void SetFirstSuggestedCornerRadius(DependencyObject obj, CornerRadius value)
        {
            obj.SetValue(FirstSuggestedCornerRadiusPropertyKey, value);
        }

        private static readonly DependencyPropertyKey LastSuggestedCornerRadiusPropertyKey = DependencyProperty.RegisterAttachedReadOnly("LastSuggestedCornerRadius", typeof(CornerRadius), typeof(VisualGroupService), new FrameworkPropertyMetadata(new CornerRadius(0), FrameworkPropertyMetadataOptions.Inherits));
        public static readonly DependencyProperty LastSuggestedCornerRadiusProperty = LastSuggestedCornerRadiusPropertyKey.DependencyProperty;

        public static CornerRadius GetLastSuggestedCornerRadius(DependencyObject obj)
        {
            return (CornerRadius)obj.GetValue(LastSuggestedCornerRadiusProperty);
        }

        internal static void SetLastSuggestedCornerRadius(DependencyObject obj, CornerRadius value)
        {
            obj.SetValue(LastSuggestedCornerRadiusPropertyKey, value);
        }
    }
}
