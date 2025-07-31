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
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            GotFocus += OnGotFocus;
            base.OnApplyTemplate();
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

