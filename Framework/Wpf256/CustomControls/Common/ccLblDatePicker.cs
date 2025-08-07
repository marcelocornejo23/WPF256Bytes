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
        public Edl256.cmDateRange objDat;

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
            DateTime DateValue = new DateTime(2001, 01, 01);
            bcDatePicker val = this.Template.FindName("dtp", this) as bcDatePicker;
            if (val != null && val.Text != null)
            {
                DateValue = (DateTime)val.SelectedDate;
            }
            DateValue = DateValue.Date;
            Popup pop = this.Template.FindName("pop", this) as Popup;
            if (pop != null)
            {
                pop.StaysOpen = true;
                pop.IsOpen = true;
                foreach (ucDateRangeSelector uc in ControlsHelper.FindLogicalChildren<ucDateRangeSelector>(pop))
                {
                    objDat.DateIni = DateValue;
                    if (objDat.DateEnd == null || ((DateTime)objDat.DateEnd).ToString("dd/MM/yy") == "01/01/01")
                    {
                        objDat.DateEnd = objDat.DateIni;
                    }
                    uc.dtp = val;
                    uc.objCal = objDat;
                    Edl256.InpcHelper.CopyObjINot(objDat, uc.objDat);
                    break;
                }
                pop.Focus();
            }
        }
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            objDat = new Edl256.cmDateRange();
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
}
