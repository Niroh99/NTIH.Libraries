using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Navigation;

namespace NTIH.WPF.Controls
{
    public class NavigationWindowEx : NavigationWindow
    {
        public NavigationWindowEx()
        {
            Navigating += NavigationWindowEx_Navigating;
        }

        public static readonly RoutedEvent NavigatingForwardEvent = EventManager.RegisterRoutedEvent(nameof(NavigatingForward), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NavigationWindowEx));

        public event RoutedEventHandler NavigatingForward
        {
            add { AddHandler(NavigatingForwardEvent, value); }
            remove { RemoveHandler(NavigatingForwardEvent, value); }
        }

        public static readonly RoutedEvent NavigatingBackwardEvent = EventManager.RegisterRoutedEvent(nameof(NavigatingBackward), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NavigationWindowEx));

        public event RoutedEventHandler NavigatingBackward
        {
            add { AddHandler(NavigatingBackwardEvent, value); }
            remove { RemoveHandler(NavigatingBackwardEvent, value); }
        }

        public static readonly DependencyPropertyKey PreviousContentPropertyKey = DependencyProperty.RegisterReadOnly(nameof(PreviousContent), typeof(object), typeof(NavigationWindowEx), new PropertyMetadata(null));
        public static readonly DependencyProperty PreviousContentProperty = PreviousContentPropertyKey.DependencyProperty;

        public object PreviousContent
        {
            get { return GetValue(PreviousContentProperty); }
            private set { SetValue(PreviousContentPropertyKey, value); }
        }

        private void NavigationWindowEx_Navigating(object sender, NavigatingCancelEventArgs e)
        {
            PreviousContent = Content;

            if (!IsInitialized)
                return;

            if (e.NavigationMode == NavigationMode.Back) RaiseEvent(new RoutedEventArgs(NavigatingBackwardEvent, this));
            else RaiseEvent(new RoutedEventArgs(NavigatingForwardEvent, this));
        }
    }
}
