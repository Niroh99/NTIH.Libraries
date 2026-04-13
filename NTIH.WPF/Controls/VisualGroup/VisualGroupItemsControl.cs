using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace NTIH.WPF.Controls.VisualGroup
{
    public class VisualGroupItemsControl : ItemsControl
    {
        public VisualGroupItemsControl()
        {
            VisualGroupService.SetOrientation(this, Orientation);
            SetCornerRadii(this, Orientation, GroupCornerRadius);
            ItemContainerGenerator.StatusChanged += ItemContainerGenerator_StatusChanged;
        }

        public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(nameof(Orientation), typeof(Orientation), typeof(VisualGroupItemsControl), new FrameworkPropertyMetadata(Orientation.Horizontal, OnOrientationPropertyChanged));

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

        private static readonly DependencyPropertyKey GroupPositionPropertyKey = DependencyProperty.RegisterAttachedReadOnly("GroupPosition", typeof(GroupPosition), typeof(VisualGroupItemsControl), new FrameworkPropertyMetadata(GroupPosition.Single, FrameworkPropertyMetadataOptions.Inherits));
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

        private void ItemContainerGenerator_StatusChanged(object sender, EventArgs e)
        {
            switch (ItemContainerGenerator.Status)
            {
                case System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated:
                    AssignGroupPositions();
                    break;
            }
        }

        protected override void ClearContainerForItemOverride(DependencyObject container, object item)
        {
            base.ClearContainerForItemOverride(container, item);

            container.ClearValue(GroupPositionPropertyKey);
        }

        protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);

            AssignGroupPositions();
        }

        private void AssignGroupPositions()
        {
            if (ItemContainerGenerator.Status != System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated) return;

            for (int i = 0; i < Items.Count; i++)
            {
                var item = Items[i];

                DependencyObject container;

                if (IsItemItsOwnContainer(item)) container = item as DependencyObject;
                else container = ItemContainerGenerator.ContainerFromIndex(i);

                if (container == null) continue;

                var isFirst = i == 0;
                var isLast = i == Items.Count - 1;

                if (isFirst && isLast) container.SetValue(GroupPositionPropertyKey, GroupPosition.Single);
                else if (isFirst) container.SetValue(GroupPositionPropertyKey, GroupPosition.First);
                else if (isLast) container.SetValue(GroupPositionPropertyKey, GroupPosition.Last);
                else container.SetValue(GroupPositionPropertyKey, GroupPosition.Middle);
            }
        }
    }
}
