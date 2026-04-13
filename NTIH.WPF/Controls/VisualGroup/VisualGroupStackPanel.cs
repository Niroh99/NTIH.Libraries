using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace NTIH.WPF.Controls.VisualGroup
{
    public class VisualGroupStackPanel : Panel
    {
        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(VisualGroupStackPanel), new FrameworkPropertyMetadata(Orientation.Vertical, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange, OnOrientationPropertyChanged));

        private static void OnOrientationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var orientation = (Orientation)e.NewValue;

            VisualGroupService.SetOrientation(d, orientation);

            SetCornerRadii(d, orientation, (CornerRadius)d.GetValue(GroupCornerRadiusProperty));
        }

        public Orientation Orientation
        {
            get { return (Orientation)GetValue(OrientationProperty); }
            set { SetValue(OrientationProperty, value); }
        }

        private static readonly DependencyPropertyKey GroupPositionPropertyKey = DependencyProperty.RegisterAttachedReadOnly("GroupPosition", typeof(GroupPosition), typeof(VisualGroupItemsControl), new FrameworkPropertyMetadata(GroupPosition.Single));
        public static readonly DependencyProperty GroupPositionProperty = GroupPositionPropertyKey.DependencyProperty;

        public static GroupPosition GetGroupPosition(DependencyObject element)
        {
            return (GroupPosition)element.GetValue(GroupPositionProperty);
        }

        public static readonly DependencyProperty GroupCornerRadiusProperty = DependencyProperty.Register(nameof(GroupCornerRadius), typeof(CornerRadius), typeof(VisualGroupItemsControl), new PropertyMetadata(new CornerRadius(0), GroupCornerRadiusPropertyChanged));

        private static void GroupCornerRadiusPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var cornerRadius = (CornerRadius)e.NewValue;

            SetCornerRadii(d, VisualGroupService.GetOrientation(d), cornerRadius);
        }

        public CornerRadius GroupCornerRadius
        {
            get { return (CornerRadius)GetValue(GroupCornerRadiusProperty); }
            set { SetValue(GroupCornerRadiusProperty, value); }
        }

        private static void SetCornerRadii(DependencyObject d, Orientation orientation, CornerRadius cornerRadius)
        {
            switch (orientation)
            {
                case Orientation.Horizontal:
                    VisualGroupService.SetFirstSuggestedCornerRadius(d, new CornerRadius(cornerRadius.TopLeft, 0, 0, cornerRadius.BottomLeft));
                    VisualGroupService.SetLastSuggestedCornerRadius(d, new CornerRadius(0, cornerRadius.TopRight, cornerRadius.BottomRight, 0));
                    break;
                case Orientation.Vertical:
                    VisualGroupService.SetFirstSuggestedCornerRadius(d, new CornerRadius(cornerRadius.TopLeft, cornerRadius.TopRight, 0, 0));
                    VisualGroupService.SetLastSuggestedCornerRadius(d, new CornerRadius(0, 0, cornerRadius.BottomRight, cornerRadius.BottomLeft));
                    break;
            }
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            var isHorizontal = Orientation == Orientation.Horizontal;

            var height = 0.0;
            var width = 0.0;

            var childConstraint = availableSize;

            if (isHorizontal) childConstraint.Width = double.PositiveInfinity;
            else childConstraint.Height = double.PositiveInfinity;

            for (int i = 0; i < Children.Count; i++)
            {
                var child = Children[i];

                child.Measure(childConstraint);

                if (isHorizontal)
                {
                    width += child.DesiredSize.Width;
                    height = Math.Max(height, child.DesiredSize.Height);
                }
                else
                {
                    width = Math.Max(width, child.DesiredSize.Width);
                    height += child.DesiredSize.Height;
                }
            }

            return new Size(width, height);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var isHorizontal = Orientation == Orientation.Horizontal;

            var width = isHorizontal ? 0.0 : finalSize.Width;
            var height = isHorizontal ? finalSize.Height : 0.0;

            for (int i = 0; i < Children.Count; i++)
            {
                var child = Children[i];

                var position = new Point();
                var size = new Size();

                if (isHorizontal)
                {
                    position.X = width;
                    position.Y = 0;
                    size.Width = child.DesiredSize.Width;
                    size.Height = height;
                }
                else
                {
                    position.X = 0;
                    position.Y = height;
                    size.Width = width;
                    size.Height = child.DesiredSize.Height;
                }

                child.Arrange(new Rect(position, size));

                if (isHorizontal) width += child.DesiredSize.Width;
                else height += child.DesiredSize.Height;
            }

            return new Size(width, height);
        }
    }
}
