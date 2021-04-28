using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    public class ccLblCheckBox : ccLblBase
    {
        public static DependencyProperty IsCheckedProperty =
            DependencyProperty.Register("IsChecked", typeof(bool?), typeof(ccLblCheckBox), new UIPropertyMetadata(false));
        public bool? IsChecked
        {
            get { return (bool?)base.GetValue(IsCheckedProperty); }
            set { SetValue(IsCheckedProperty, value); }
        }
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblCheckBox));
        public event RoutedEventHandler ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }

        #region OnApplyTemplate
        protected void ctrlGotFocus(object sender, RoutedEventArgs e)
        {
            bcCheckBox val = this.Template.FindName("chk", this) as bcCheckBox;
            if (val != null)
                val.Focus();
        }

        public override void OnApplyTemplate()
        {
            GotFocus += ctrlGotFocus;
            base.OnApplyTemplate();
            bcCheckBox val = this.Template.FindName("chk", this) as bcCheckBox;
            if (val != null)
            {
                if (valBinding)
                {
                    Binding myBinding = new Binding();
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    BindingOperations.SetBinding(val, CheckBox.IsCheckedProperty, myBinding);
                }
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Width = valWidth;
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
                val.Checked += Val_ValueChanged;
                val.Click += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcCheckBox val = this.Template.FindName("chk", this) as bcCheckBox;
            IsChecked = val.IsChecked;
            RaiseEvent(new RoutedEventArgs(ValueChangedEvent));
        }
        #endregion

        #region SetCtrEnabled
        public void SetCtrEnabled(bool IsEnabled)
        {
            bcCheckBox val = this.Template.FindName("chk", this) as bcCheckBox;
            if (val != null)
            {
                val.IsEnabled = IsEnabled;
            }
        }
        #endregion
    }
}
