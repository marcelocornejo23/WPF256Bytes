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
    public class ccLblMaskTextBox : ccLblBase
    {
        #region Properties
        int _valHeight = 20;
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            GotFocus += OnGotFocus;
            base.OnApplyTemplate();
            bcMaskTextBox val = this.Template.FindName("txt", this) as bcMaskTextBox;
            if (val != null)
            {
                if (valBinding)
                {
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(this.Name);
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
                        RmyBinding.Path = new PropertyPath(this.Name);
                        RmyBinding.Mode = BindingMode.OneWay;
                        RmyBinding.StringFormat = txtStringFormatDisabled;
                        RmyBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                        BindingOperations.SetBinding(val, TextBox.TextProperty, RmyBinding);
                        ////////////////////////////////////////////////////////////////////
                    }

                }
                val.Mask = txtMask;
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Height = txtHeight;
                if (txtHeight > _valHeight)
                {
                    val.TextWrapping = TextWrapping.Wrap;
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
                if (!string.IsNullOrEmpty(txtValidationRule))
                    val.TextChanged += val_TextChanged;
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
                val.TextAlignment = txtTextAlignment;
            }
            if (!string.IsNullOrEmpty(txtStringFormatEnabled) || !string.IsNullOrEmpty(txtStringFormatDisabled) || !string.IsNullOrEmpty(txtValidationRule))
                IsEnabledChanged += OnIsEnabledChanged;
        }
        #endregion

        #region OnGotFocus
        protected void OnGotFocus(object sender, RoutedEventArgs e)
        {
            bcMaskTextBox val = this.Template.FindName("txt", this) as bcMaskTextBox;
            if (val != null)
                val.Focus();
        }
        #endregion

        #region OnIsEnabledChanged
        public void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            bcMaskTextBox val = this.Template.FindName("txt", this) as bcMaskTextBox;
            if (val != null)
            {
                if (valBinding)
                {
                    string StringFormat = txtStringFormatDisabled;
                    if (IsEnabled) StringFormat = txtStringFormatEnabled;
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(this.Name);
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
        }
        #endregion

        #region val_TextChanged
        private void val_TextChanged(object sender, TextChangedEventArgs e)
        {
            bcMaskTextBox val = this.Template.FindName("txt", this) as bcMaskTextBox;
            if (val != null)
            {
                if (Validation.GetHasError(val) == true)
                    this.valValidationError = val.ToolTip.ToString();
                else this.valValidationError = "";
            }
        }
        #endregion
    }
}
