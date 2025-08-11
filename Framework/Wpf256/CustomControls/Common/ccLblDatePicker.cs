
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

        #region RaiseValueChanged
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblDatePicker));
        public event RoutedEventHandler ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }
        #endregion

        #region Properties
        public static DependencyProperty dtpDateNowProperty =
            DependencyProperty.Register("dtpDateNow", typeof(bool), typeof(ccLblDatePicker), new PropertyMetadata(false));
        public bool dtpDateNow
        {
            get { return (bool)GetValue(dtpDateNowProperty); }
            set { SetValue(dtpDateNowProperty, value); }
        }
        public static DependencyProperty RangeSelectorProperty =
            DependencyProperty.Register("RangeSelector", typeof(bool), typeof(ccLblDatePicker), new PropertyMetadata(true));
        public bool RangeSelector
        {
            get { return (bool)GetValue(RangeSelectorProperty); }
            set { SetValue(RangeSelectorProperty, value); }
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
            if (RangeSelector)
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
                        bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
                        if (lbl != null) objDat.FieldName = lbl.Text.ToUpper().Replace(":", "");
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
        }
        #endregion

        #region txt_TextChanged
        private void txt_TextChanged(object sender, TextChangedEventArgs e)
        {
            bcTextBox txt = this.Template.FindName("txt", this) as bcTextBox;
            if (txt != null)
            {
                txt.ValueChanged();
                DateTime DateIni = (DateTime)Edl256.TypeHelper.GetPropertyValue(this.DataContext, this.Name);
                objDat.DateIni = DateIni;
                if(((DateTime)objDat.DateIni).ToString("dd/MM/yy") == "01/01/01")
                    objDat.DateEnd = objDat.DateIni;
            }
            RaiseEvent(new RoutedEventArgs(ValueChangedEvent));
        }
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            objDat = new Edl256.cmDateRange();
            GotFocus += ctrlGotFocus;
            MouseRightButtonDown += ctrlMouseRightButtonDown;
            base.OnApplyTemplate();

            if (this.Name.ToString().ToLower() == "dateini" || this.Name.ToString().ToLower() == "dateend")
                RangeSelector = false;

            #region bcDatePicker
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
            #endregion

            #region bcTextBox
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
                txt.TextChanged += txt_TextChanged;
            }
            #endregion

            #region Popup
            Popup pop = this.Template.FindName("pop", this) as Popup;
            if (pop != null)
            {
                pop.Closed += (s, e) =>
                {
                    Application.Current.MainWindow.PreviewMouseDown -= MainWindow_PreviewMouseDown;
                    Application.Current.MainWindow.PreviewLostKeyboardFocus -= MainWindow_PreviewLostKeyboardFocus;
                };
                pop.Opened += (s, e) =>
                {
                    //Capturar clicks fuera
                    Application.Current.MainWindow.PreviewMouseDown += MainWindow_PreviewMouseDown;
                    //Capturar cambio de foco global
                    Application.Current.MainWindow.PreviewLostKeyboardFocus += MainWindow_PreviewLostKeyboardFocus;
                    if (pop.Child is FrameworkElement child)
                    {
                        child.IsKeyboardFocusWithinChanged += (sender2, e2) =>
                        {
                            bool focoDentro = (bool)e2.NewValue;

                            // Si el foco se fue COMPLETAMENTE fuera del popup y fuera del control que lo abrió
                            if (!focoDentro &&
                                !IsDescendantOf(Keyboard.FocusedElement as DependencyObject, pop.PlacementTarget as DependencyObject))
                            {
                                pop.IsOpen = false;
                            }
                        };
                    }
                };
            }
            #endregion
        }
        #endregion

        #region MainWindow_PreviewMouseDown
        private void MainWindow_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Popup pop = this.Template.FindName("pop", this) as Popup;
            if (pop != null && pop.IsOpen)
            {
                var clickedElement = e.OriginalSource as DependencyObject;

                if (IsInPopup(clickedElement, pop) ||
                    IsDescendantOf(clickedElement, pop.PlacementTarget as DependencyObject))
                {
                    return; // Click dentro → no cerrar
                }

                pop.IsOpen = false;
            }
        }
        #endregion

        #region MainWindow_PreviewLostKeyboardFocus
        private void MainWindow_PreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            Popup pop = this.Template.FindName("pop", this) as Popup;
            if (pop != null && pop.IsOpen)
            {
                if (IsInPopup(e.NewFocus as DependencyObject, pop) ||
                    IsDescendantOf(e.NewFocus as DependencyObject, pop.PlacementTarget as DependencyObject))
                {
                    return; // Sigue dentro, no cerramos
                }
                pop.IsOpen = false; // Fuera → cerramos
            }
        }
        #endregion

        #region IsInPopup
        private bool IsInPopup(DependencyObject element, Popup popup)
        {
            if (element == null || popup?.Child == null)
                return false;
            // Recorre la cadena de padres hasta llegar al hijo directo del popup
            DependencyObject current = element;
            while (current != null)
            {
                if (current == popup.Child)
                    return true;
                current = LogicalTreeHelper.GetParent(current) ?? VisualTreeHelper.GetParent(current);
            }
            return false;
        }
        #endregion

        #region IsDescendantOf
        private bool IsDescendantOf(DependencyObject element, DependencyObject ancestor)
        {
            if (element == null || ancestor == null) return false;
            DependencyObject current = element;
            while (current != null)
            {
                if (current == ancestor)
                    return true;
                current = LogicalTreeHelper.GetParent(current) ?? VisualTreeHelper.GetParent(current);
            }
            return false;
        }
        #endregion
    }
}
