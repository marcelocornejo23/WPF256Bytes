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
using System.Windows.Controls.Primitives;

namespace Wpf256.CustomControls
{
    public class ccLblDatePicker : ccLblBase
    {
        #region Properties
        public static DependencyProperty dtpDateNowProperty =
            DependencyProperty.Register("dtpDateNow", typeof(bool), typeof(ccLblDatePicker), new PropertyMetadata(false));
        public bool dtpDateNow
        {
            get { return (bool)GetValue(dtpDateNowProperty); }
            set { SetValue(dtpDateNowProperty, value); }
        }
        int _valHeight = 20;
        int _valWidth = 75;
        #endregion

        #region ctrlGotFocus
        protected void ctrlGotFocus(object sender, RoutedEventArgs e)
        {
            bcDatePicker val = this.Template.FindName("dtp", this) as bcDatePicker;
            if (val != null)
            {
                foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(val))
                {
                    txt.Focus();
                    break;
                }
            }
        }
        #endregion

        #region ctrlMouseRightButtonDown
        private void ctrlMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            Popup pop = this.Template.FindName("pop", this) as Popup;
            if (pop != null)
            {
                pop.StaysOpen = true;
                pop.IsOpen = true;
                pop.Focus();
            }
        }
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            GotFocus += ctrlGotFocus;
            MouseRightButtonDown += ctrlMouseRightButtonDown;
            base.OnApplyTemplate();
            bcDatePicker val = this.Template.FindName("dtp", this) as bcDatePicker;
            if (val != null)
            {
                val.dtpDateNow = dtpDateNow;
                if (valBinding)
                {
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    BindingOperations.SetBinding(val, DatePicker.SelectedDateProperty, myBinding);
                }
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Width = _valWidth;
                val.Height = _valHeight;
            }
            bcTextBox txt = this.Template.FindName("txt", this) as bcTextBox;
            if (txt != null)
            {
                if (valBinding)
                {
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.Converter = new StringDateConverter();
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    BindingOperations.SetBinding(txt, TextBox.TextProperty, myBinding);
                }
                txt.FontSize = valFontSize;
                txt.Width = _valWidth;
                txt.Height = _valHeight;
            }
        }
        #endregion
    }

    public class ccLblDateCalendar : ccLblBase
    {
        #region Properties
        public static DependencyProperty dtpDateNowProperty =
            DependencyProperty.Register("dtpDateNow", typeof(bool), typeof(ccLblDateCalendar), new PropertyMetadata(false));
        public bool dtpDateNow
        {
            get { return (bool)GetValue(dtpDateNowProperty); }
            set { SetValue(dtpDateNowProperty, value); }
        }
        int _valHeight = 20;
        int _valWidth = 50;
        int _calHeight = 60;
        int _calWidth = 80;
        #endregion

        #region ctrlGotFocus
        protected void ctrlGotFocus(object sender, RoutedEventArgs e)
        {
            bcDateCalendar val = this.Template.FindName("dtp", this) as bcDateCalendar;
            if (val != null)
            {
                foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(val))
                {
                    txt.Focus();
                    break;
                }
            }
        }
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            GotFocus += ctrlGotFocus;
            base.OnApplyTemplate();
            bcDateCalendar val = this.Template.FindName("dtp", this) as bcDateCalendar;
            if (val != null)
            {
                val.dtpDateNow = dtpDateNow;
                if (valBinding)
                {
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    BindingOperations.SetBinding(val, bcDateCalendar.SelectedDateProperty, myBinding);
                }
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                //val.Width = _calWidth;
                //val.Height = _calHeight;
            }
            bcTextBox txt = this.Template.FindName("txt", this) as bcTextBox;
            if (txt != null)
            {
                if (valBinding)
                {
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.Converter = new StringDateConverter();
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    BindingOperations.SetBinding(txt, TextBox.TextProperty, myBinding);
                }
                txt.FontSize = valFontSize;
                txt.Width = _valWidth;
                txt.Height = _valHeight;
            }
        }
        #endregion
    }
}
