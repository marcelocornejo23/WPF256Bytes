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
using System.Drawing;
using System.Windows.Controls.Primitives;

namespace Wpf256.CustomControls
{
    public class ccLblTextBox : ccLblBase
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblTextBox));
        public event RoutedEventHandler ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }
        #endregion

        #region RaiseKeyDownEnter
        public static readonly RoutedEvent RaiseKeyDownEnterEvent = EventManager.RegisterRoutedEvent("RaiseKeyDownEnter", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblTextBox));
        public event RoutedEventHandler RaiseKeyDownEnter
        {
            add { AddHandler(RaiseKeyDownEnterEvent, value); }
            remove { RemoveHandler(RaiseKeyDownEnterEvent, value); }
        }
        #endregion

        #region OnKeyDownEnter
        public void OnKeyDownEnter()
        {
            RaiseEvent(new RoutedEventArgs(RaiseKeyDownEnterEvent));
        }
        #endregion

        #region Properties
        int _valHeight = 20;
        public static DependencyProperty cntIsPrimaryKeyProperty =
            DependencyProperty.Register("cntIsPrimaryKey", typeof(bool), typeof(ccLblBase), new UIPropertyMetadata(false));
        public bool cntIsPrimaryKey
        {
            get { return (bool)base.GetValue(cntIsPrimaryKeyProperty); }
            set { SetValue(cntIsPrimaryKeyProperty, value); }
        }
        public static DependencyProperty RangeSelectorProperty =
            DependencyProperty.Register("RangeSelector", typeof(string), typeof(ccLblTextBox), new PropertyMetadata(""));
        public string RangeSelector
        {
            get { return (string)GetValue(RangeSelectorProperty); }
            set { SetValue(RangeSelectorProperty, value); }
        }
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            switch (RangeSelector)
            {
                case "Integer":
                    objDat = new Edl256.cmIntRange();
                    break;
                case "Decimal":
                    objDat = new Edl256.cmDecRange();
                    break;
            }
            GotFocus += OnGotFocus;
            MouseRightButtonDown += OnMouseRightButtonDown;
            base.OnApplyTemplate();

            #region val
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
            if (val != null)
            {
                if (valBinding)
                {
                    Binding myBinding = new Binding();
                    /// se utiliza para poder usar la misma fuente de datos en mas de un cursor 
                    /// en el mismo formulario, ej: 1_Name, 2_Name, x_Name
                    //if (this.Name.Substring(1, 1) == "_")
                    //{
                    //    int a = 1;
                    //}
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    if (pathName == "disnum")
                    {
                        int a = 1;
                    }
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.TwoWay;
                    try
                    {
                        myBinding.StringFormat = txtStringFormatDisabled;
                        myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                        BindingOperations.SetBinding(val, TextBox.TextProperty, myBinding);
                    }
                    catch
                    {
                        /// falla porque la propiedad es readonly                        ///
                        Binding RmyBinding = new Binding();
                        RmyBinding.Path = new PropertyPath(pathName);
                        RmyBinding.Mode = BindingMode.OneWay;
                        RmyBinding.StringFormat = txtStringFormatDisabled;
                        RmyBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                        BindingOperations.SetBinding(val, TextBox.TextProperty, RmyBinding);
                        ////////////////////////////////////////////////////////////////////
                    }
                }
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Height = txtHeight;
                val.TextWrapping = TextWrapping.Wrap;
                if (txtHeight > _valHeight)
                {
                    val.VerticalContentAlignment = VerticalAlignment.Top;
                    val.AcceptsReturn = true;
                    // permite que se agregue una nueva linea en el textbox
                    // cuando se aprieta enter, pero inhabilita la propiedad
                    // de pasar al proximo control
                    // es util cuando se trata de un textbox tipo note
                }
                val.Width = valWidth;
                val.CharacterCasing = txtCharacterCasing;
                if (txtMaxLength != 0)
                    val.MaxLength = txtMaxLength;
                if (txtMaxHeight != 0)
                    val.MaxHeight = txtMaxHeight;
                val.TextChanged += val_TextChanged;
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
                val.TextAlignment = txtTextAlignment;
                val.FontWeight = txtFontWeight;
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

            CtrEnabled = false;
            if (!string.IsNullOrEmpty(txtStringFormatEnabled) || !string.IsNullOrEmpty(txtStringFormatDisabled) || !string.IsNullOrEmpty(txtValidationRule))
            {
                CtrEnabled = true;
                IsEnabledChanged += OnIsEnabledChanged;
            }
        }
        #endregion

        #region OnGotFocus
        protected void OnGotFocus(object sender, RoutedEventArgs e)
        {
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
            if (val != null)
                val.Focus();
        }
        #endregion

        #region OnIsEnabledChanged
        public void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            IsEnabledChg();
        }
        public void IsEnabledChg()
        {
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
            if (val != null)
            {
                if (valBinding)
                {
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    string StringFormat = txtStringFormatEnabled;
                    if (!IsEnabled) 
                    {
                        //if (pathName == "DisNum")
                        //{
                        //    int a = 1;
                        //}
                        StringFormat = txtStringFormatDisabled; 
                    }
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.StringFormat = StringFormat;
                    if (!string.IsNullOrEmpty(txtValidationRule) & cntIsReadOnly == false)
                    {
                        Type type = Type.GetType("Wpf256." + txtValidationRule + ",Wpf256");
                        ValidationRule oValidationClass = (ValidationRule)Activator.CreateInstance(type, true);
                        if (oValidationClass != null)
                            myBinding.ValidationRules.Add(oValidationClass);
                    }
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    BindingOperations.SetBinding(val, TextBox.TextProperty, myBinding);
                }
            }
            ChgEnabled = true;
        }
        #endregion

        #region val_TextChanged
        private void val_TextChanged(object sender, TextChangedEventArgs e)
        {
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
            if (val != null)
            {
                if (!string.IsNullOrEmpty(txtValidationRule))
                {

                    if (Validation.GetHasError(val) == true)
                        this.valValidationError = val.ToolTip.ToString();
                    else this.valValidationError = "";
                }
                if(!IsEnabled & cntIsPrimaryKey)
                {
                    IsPrimaryKeyChanged();
                }
                val.ValueChanged();
            }
            RaiseEvent(new RoutedEventArgs(ValueChangedEvent));
        }
        #endregion

        #region IsPrimaryKeyChanged
        private void IsPrimaryKeyChanged()
        {
            try
            {
                bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
                if (val != null)
                {
                    int DataID = Wpf256.BaseHelper.ConvertToInt32(val.Text);
                    Wpf256.cnChildForm cnForm = Wpf256.ControlsHelper.FindParentcnChildForm(this);
                    if (cnForm != null)
                    {
                        cnForm.DataID = DataID; 
                        Wpf256.cnChildToolBar cnChild = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
                        if (cnChild != null)
                        {
                            cnChild.IsPrimaryKeyChanged(DataID);
                        }
                    }
                }
            }
            catch {}
        }
        #endregion

        #region OnMouseRightButtonDown
        public Edl256.cmDataRange objDat;
        private void OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!String.IsNullOrEmpty(RangeSelector))
            {
                switch(RangeSelector)
                {
                    case "Integer":
                        Popup popi = this.Template.FindName("pop", this) as Popup;
                        if (popi != null)
                        {
                            popi.StaysOpen = true;
                            popi.IsOpen = true;
                            foreach (ucIntRangeSelector uc in ControlsHelper.FindLogicalChildren<ucIntRangeSelector>(popi))
                            {
                                bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
                                if (lbl != null) objDat.FieldName = lbl.Text.ToUpper().Replace(":", "");
                                Edl256.cmIntRange objNum = (Edl256.cmIntRange)objDat;
                                objNum.IntIni = (int)Edl256.TypeHelper.GetPropertyValue(this.DataContext, this.Name);
                                if (objNum.IntEnd == 0)
                                {
                                    objNum.IntEnd = objNum.IntIni;
                                }
                                uc.txt = this;
                                uc.objCal = (Edl256.cmIntRange)objDat;
                                Edl256.InpcHelper.CopyObjINot(objNum, uc.objDat);
                                break;
                            }
                            popi.Focus();
                        }
                        break;
                    case "Decimal":
                        Popup popd = this.Template.FindName("pop", this) as Popup;
                        if (popd != null)
                        {
                            popd.StaysOpen = true;
                            popd.IsOpen = true;
                            foreach (ucDecRangeSelector uc in ControlsHelper.FindLogicalChildren<ucDecRangeSelector>(popd))
                            {
                                bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
                                if (lbl != null) objDat.FieldName = lbl.Text.ToUpper().Replace(":", "");
                                Edl256.cmDecRange objNum = (Edl256.cmDecRange)objDat;
                                objNum.DecIni = (decimal)Edl256.TypeHelper.GetPropertyValue(this.DataContext, this.Name);
                                if (objNum.DecEnd == 0)
                                {
                                    objNum.DecEnd = objNum.DecIni;
                                }
                                uc.txt = this;
                                uc.objCal = (Edl256.cmDecRange)objDat;
                                Edl256.InpcHelper.CopyObjINot(objNum, uc.objDat);
                                break;
                            }
                            popd.Focus();
                        }
                        break;
                }
            }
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

    public class ccLblTextSearch : ccLblTextBox
    {
        public string Param1;
        public bool RetValPreSearch = true;
        public Key InputKey;

        #region RaisePreSearchEvent
        public static readonly RoutedEvent RaisePreSearchEvent = EventManager.RegisterRoutedEvent("RaisePreSearch", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblTextSearch));
        public event RoutedEventHandler RaisePreSearch
        {
            add { AddHandler(RaisePreSearchEvent, value); }
            remove { RemoveHandler(RaisePreSearchEvent, value); }
        }
        #endregion

        #region RaisePostSearchEvent
        public static readonly RoutedEvent RaisePostSearchEvent = EventManager.RegisterRoutedEvent("RaisePostSearch", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblTextSearch));
        public event RoutedEventHandler RaisePostSearch
        {
            add { AddHandler(RaisePostSearchEvent, value); }
            remove { RemoveHandler(RaisePostSearchEvent, value); }
        }
        #endregion

        #region RaiseKeyDownEvent
        public static readonly RoutedEvent RaiseKeyDownEvent = EventManager.RegisterRoutedEvent("RaiseKeyDown", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblTextSearch));
        public event RoutedEventHandler RaiseKeyDown
        {
            add { AddHandler(RaiseKeyDownEvent, value); }
            remove { RemoveHandler(RaiseKeyDownEvent, value); }
        }
        #endregion

        #region OnPreSearch
        public void OnPreSearch()
        {
            RaiseEvent(new RoutedEventArgs(RaisePreSearchEvent));
        }
        #endregion

        #region OnPostSearch
        public void OnPostSearch()
        {
            RaiseEvent(new RoutedEventArgs(RaisePostSearchEvent));
        }
        #endregion

        #region OnKeyDown
        public void OnKeyDown(Key Key)
        {
            InputKey = Key;
            RaiseEvent(new RoutedEventArgs(RaiseKeyDownEvent));
        }
        #endregion

        #region Search
        public virtual bool Search(string Search) { return true; }
        #endregion
    }
}

