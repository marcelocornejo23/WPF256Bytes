using System;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Wpf256.CustomControls
{
    public class TaskDialogCommandButton : ButtonBase
    {
        static TaskDialogCommandButton()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TaskDialogCommandButton), new FrameworkPropertyMetadata(typeof(TaskDialogCommandButton)));
        }

        #region Header
        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register("Header", typeof(object), typeof(TaskDialogCommandButton),
                new FrameworkPropertyMetadata(null));
        public object Header
        {
            get { return GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }
        #endregion
    }
}
