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
    public class ccLblSpinner : ccLblBase
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            GotFocus += OnGotFocus;
            BaseApplyTemplate();
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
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
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Height = txtHeight;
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
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
            if (val != null)
                val.Focus();
        }
        #endregion

        #region OnIsEnabledChanged
        public void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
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
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
            if (val != null)
            {
                if (Validation.GetHasError(val) == true)
                    this.valValidationError = val.ToolTip.ToString();
                else this.valValidationError = "";
            }
        }
        #endregion

        #region Constants
        double _cntVerticalHeight = 20;
        double _lblVerticalHeight = 20;
        double _cntHorizontalHeight = 35;
        double _lblHorizontalHeight = 15;
        double _valHeight = 20;
        double _ScrollWidth = 20;
        #endregion

        #region BaseApplyTemplate
        private void BaseApplyTemplate()
        {
            _lblVerticalHeight = cntHeight;
            _valHeight = cntHeight;
            _cntVerticalHeight = cntHeight;

            base.OnApplyTemplate();
            string name = this.Name;
            Thickness margin = this.Margin;
            Grid grd = this.Template.FindName("grd", this) as Grid;
            if (cntVerticalOrientation)
            {
                double KeyWidth = 0;
                ColumnDefinition col = this.Template.FindName("col1", this) as ColumnDefinition;
                if (col != null)
                {
                    if ((lblWidth > 5 || lblWidth == 0) & lblBackground == Brushes.Transparent)
                        col.Width = new GridLength(lblWidth + 5, GridUnitType.Star);
                    else
                        col.Width = new GridLength(lblWidth, GridUnitType.Star);
                }
                col = this.Template.FindName("col2", this) as ColumnDefinition;
                if (col != null)
                    col.Width = new GridLength(valWidth, GridUnitType.Star);
                col = this.Template.FindName("col3", this) as ColumnDefinition;
                if (col != null)
                    col.Width = new GridLength(_ScrollWidth, GridUnitType.Star);
                bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
                if (lbl != null)
                {
                    KeyWidth = lblWidth;
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = lblWidth;
                    if (lblTextAlignment == TextAlignment.Justify)
                        lbl.TextAlignment = TextAlignment.Right;
                    else
                        lbl.TextAlignment = lblTextAlignment;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    if (this.Name != "LblTabHeader")
                        lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.IsEnabled = cntIsEnabled;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                if (grd != null)
                {
                    grd.Height = _cntVerticalHeight + txtHeight - _valHeight + cntBottomMargin;
                    if (KeyWidth == 1)
                        grd.Width = 1 + valWidth;
                    else
                        grd.Width = KeyWidth == 0 ? 5 + valWidth : (lblBackground == Brushes.Transparent ? 5 : 0) + KeyWidth + valWidth;
                    grd.Width = grd.Width + _ScrollWidth;
                    grd.HorizontalAlignment = HorizontalAlignment.Left;
                    if (cntMargin == new Thickness(-1, -1, -1, -1))
                        this.Margin = new Thickness(KeyWidth == 0 ? 0 : 105 - KeyWidth - 5, 0, 10, 0);
                    else
                        this.Margin = cntMargin;
                    OriginalHeight = grd.Height;
                    OriginalWidth = grd.Width;
                    OriginalLeft = this.Margin.Left;
                }
            }
            else
            {
                if (grd != null)
                {
                    grd.Height = _cntHorizontalHeight + txtHeight - _valHeight + cntBottomMargin;
                    grd.Width = valWidth+ _ScrollWidth;
                    grd.HorizontalAlignment = HorizontalAlignment.Left;
                    grd.VerticalAlignment = VerticalAlignment.Top;
                    if (cntMargin == new Thickness(-1, -1, -1, -1))
                        this.Margin = new Thickness(105, 0, 10, 0);
                    else
                        this.Margin = cntMargin;
                    OriginalHeight = grd.Height;
                    OriginalWidth = grd.Width;
                    OriginalLeft = this.Margin.Left;
                }
                RowDefinition row = this.Template.FindName("row1", this) as RowDefinition;
                if (row != null)
                    row.Height = new GridLength(_lblHorizontalHeight, GridUnitType.Star);
                row = this.Template.FindName("row2", this) as RowDefinition;
                if (row != null)
                    row.Height = new GridLength(txtHeight, GridUnitType.Star);
                bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblHorizontalHeight;
                    lbl.Width = lblWidth>valWidth+_ScrollWidth? lblWidth: valWidth+_ScrollWidth;
                    if (lblTextAlignment == TextAlignment.Justify)
                        lbl.TextAlignment = TextAlignment.Left;
                    else
                        lbl.TextAlignment = lblTextAlignment;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
            }
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
            if (val != null)
            {
                val.PreviewKeyDown += TextBox_PreviewKeyDown;
                val.MouseDoubleClick+= DecreaseRepeat_Click;
            }
            System.Windows.Controls.Primitives.RepeatButton btn = this.Template.FindName("DecreaseRepeat", this) as System.Windows.Controls.Primitives.RepeatButton;
            if (btn != null)
                btn.Click += DecreaseRepeat_Click;
            btn = this.Template.FindName("IncreaseRepeat", this) as System.Windows.Controls.Primitives.RepeatButton;
            if (btn != null)
                btn.Click += IncreaseRepeat_Click;
        }
        #endregion

        #region RepeatClick
        public static DependencyProperty cntIntervalProperty =
            DependencyProperty.Register("cntInterval", typeof(int), typeof(ccLblSpinner), new UIPropertyMetadata(1));
        public int cntInterval
        {
            get { return (int)base.GetValue(cntIntervalProperty); }
            set { SetValue(cntIntervalProperty, value); }
        }
        public static DependencyProperty cntMinValueProperty =
            DependencyProperty.Register("cntMinValue", typeof(int), typeof(ccLblSpinner), new UIPropertyMetadata(0));
        public int cntMinValue
        {
            get { return (int)base.GetValue(cntMinValueProperty); }
            set { SetValue(cntMinValueProperty, value); }
        }
        public static DependencyProperty cntMaxValueProperty =
            DependencyProperty.Register("cntMaxValue", typeof(int), typeof(ccLblSpinner), new UIPropertyMetadata(999));
        public int cntMaxValue
        {
            get { return (int)base.GetValue(cntMaxValueProperty); }
            set { SetValue(cntMaxValueProperty, value); }
        }
        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case System.Windows.Input.Key.Up:
                    ChangeValue(1);
                    break;
                case System.Windows.Input.Key.Down:
                    ChangeValue(-1);
                    break;
            }
        }
        private void DecreaseRepeat_Click(object sender, RoutedEventArgs e)
        {
            ChangeValue(-1);
        }
        private void IncreaseRepeat_Click(object sender, RoutedEventArgs e)
        {
            ChangeValue(1);
        }

        private void ChangeValue(int ValChange)
        {
            bcTextBox val = this.Template.FindName("txt", this) as bcTextBox;
            if (val != null)
            {
                int Value = BaseHelper.ConvertToInt32(val.Text);
                Value += cntInterval * ValChange;
                if (Value < cntMinValue)
                {
                    Value = cntMinValue;
                }
                else
                {
                    if (Value > cntMaxValue)
                    {
                        Value = cntMaxValue;
                    }
                }
                val.Text = Value.ToString();
            }
        }
        #endregion
    }
}
