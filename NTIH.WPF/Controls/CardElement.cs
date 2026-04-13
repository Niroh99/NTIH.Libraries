using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace NTIH.WPF.Controls
{
    public class CardElement : ContentControl
    {
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(nameof(Icon), typeof(object), typeof(CardElement), new PropertyMetadata(null));
        public object Icon
        {
            get { return (object)GetValue(IconProperty); }
            set { SetValue(IconProperty, value); }
        }

        public static readonly DependencyProperty IconTemplateProperty = DependencyProperty.Register(nameof(IconTemplate), typeof(DataTemplate), typeof(CardElement), new PropertyMetadata(null));
        public DataTemplate IconTemplate
        {
            get { return (DataTemplate)GetValue(IconTemplateProperty); }
            set { SetValue(IconTemplateProperty, value); }
        }

        public static readonly DependencyProperty IconTemplateSelectorProperty = DependencyProperty.Register(nameof(IconTemplateSelector), typeof(DataTemplateSelector), typeof(CardElement), new PropertyMetadata(null));
        public DataTemplateSelector IconTemplateSelector
        {
            get { return (DataTemplateSelector)GetValue(IconTemplateSelectorProperty); }
            set { SetValue(IconTemplateSelectorProperty, value); }
        }

        public static readonly DependencyProperty IndicatorProperty = DependencyProperty.Register(nameof(Indicator), typeof(object), typeof(CardElement), new PropertyMetadata(null));
        public object Indicator
        {
            get { return (object)GetValue(IndicatorProperty); }
            set { SetValue(IndicatorProperty, value); }
        }

        public static readonly DependencyProperty IndicatorTemplateProperty = DependencyProperty.Register(nameof(IndicatorTemplate), typeof(DataTemplate), typeof(CardElement), new PropertyMetadata(null));
        public DataTemplate IndicatorTemplate
        {
            get { return (DataTemplate)GetValue(IndicatorTemplateProperty); }
            set { SetValue(IndicatorTemplateProperty, value); }
        }

        public static readonly DependencyProperty IndicatorTemplateSelectorProperty = DependencyProperty.Register(nameof(IndicatorTemplateSelector), typeof(DataTemplateSelector), typeof(CardElement), new PropertyMetadata(null));
        public DataTemplateSelector IndicatorTemplateSelector
        {
            get { return (DataTemplateSelector)GetValue(IndicatorTemplateSelectorProperty); }
            set { SetValue(IndicatorTemplateSelectorProperty, value); }
        }

        public static readonly DependencyProperty IndicatorVisibilityProperty = DependencyProperty.Register(nameof(IndicatorVisibility), typeof(Visibility), typeof(CardElement), new PropertyMetadata(Visibility.Visible));
        public Visibility IndicatorVisibility
        {
            get { return (Visibility)GetValue(IndicatorVisibilityProperty); }
            set { SetValue(IndicatorVisibilityProperty, value); }
        }

        public static readonly DependencyProperty GapProperty = DependencyProperty.Register(nameof(Gap), typeof(double), typeof(CardElement), new PropertyMetadata(0.0));
        public double Gap
        {
            get { return (double)GetValue(GapProperty); }
            set { SetValue(GapProperty, value); }
        }
    }
}
