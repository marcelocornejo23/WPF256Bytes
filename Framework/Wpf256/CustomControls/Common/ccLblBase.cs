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
    public class ccLblBase : ccCommon
    {
        public double OriginalHeight = 0;
        public double OriginalWidth = 0;
        public double OriginalLeft = 0;
        public Forms.Action FormAction = Forms.Action.Init;
        public string DisplayValue = "";
        public cnChildForm ucParent;
        public bool ChgEnabled;
        public bool CtrEnabled;

        #region Key
        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register(
             "Key",
             typeof(string),
             typeof(ccLblBase),
             new PropertyMetadata(default(string)));
        public string Key
        {
            get { return (string)GetValue(KeyProperty); }
            set { SetValue(KeyProperty, value); }
        }
        #endregion

        #region Constants
        //int _cntVerticalHeight = 20;
        //int _lblVerticalHeight = 20;
        int _cntHorizontalHeight = 35;
        int _lblHorizontalHeight = 15;
        int _valHeight = 20;
        #endregion

        #region Properties
        public static DependencyProperty cntVerticalOrientationProperty =
            DependencyProperty.Register("cntVerticalOrientation", typeof(bool), typeof(ccLblBase), new UIPropertyMetadata(true));
        public bool cntVerticalOrientation
        {
            get { return (bool)base.GetValue(cntVerticalOrientationProperty); }
            set { SetValue(cntVerticalOrientationProperty, value); }
        }

        public static DependencyProperty cntHeightProperty =
            DependencyProperty.Register("cntHeight", typeof(double), typeof(ccLblBase), new PropertyMetadata(20.0));
        public double cntHeight
        {
            get { return (double)base.GetValue(cntHeightProperty); }
            set { SetValue(cntHeightProperty, value); }
        }

        public static DependencyProperty cntBottomMarginProperty =
            DependencyProperty.Register("cntBottomMargin", typeof(double), typeof(ccLblBase), new PropertyMetadata(5.0));
        public double cntBottomMargin
        {
            get { return (double)base.GetValue(cntBottomMarginProperty); }
            set { SetValue(cntBottomMarginProperty, value); }
        }

        public static DependencyProperty cntLeftMarginProperty =
            DependencyProperty.Register("cntLeftMargin", typeof(double), typeof(ccLblBase), new PropertyMetadata(5.0));
        public double cntLeftMargin
        {
            get { return (double)base.GetValue(cntLeftMarginProperty); }
            set { SetValue(cntLeftMarginProperty, value); }
        }

        public static DependencyProperty cntIsRequiredProperty =
            DependencyProperty.Register("cntIsRequired", typeof(bool), typeof(ccLblBase), new UIPropertyMetadata(false));
        public bool cntIsRequired
        {
            get { return (bool)base.GetValue(cntIsRequiredProperty); }
            set { SetValue(cntIsRequiredProperty, value); }
        }

        public static DependencyProperty cntKeyRequiredProperty =
            DependencyProperty.Register("cntKeyRequired", typeof(string), typeof(ccLblBase), new UIPropertyMetadata(""));
        public string cntKeyRequired
        {
            get { return (string)base.GetValue(cntKeyRequiredProperty); }
            set { SetValue(cntKeyRequiredProperty, value); }
        }

        public static DependencyProperty cntIsGridQueryProperty =
            DependencyProperty.Register("cntIsGridQuery", typeof(bool), typeof(ccLblBase), new UIPropertyMetadata(false));
        public bool cntIsGridQuery
        {
            get { return (bool)base.GetValue(cntIsGridQueryProperty); }
            set { SetValue(cntIsGridQueryProperty, value); }
        }

        public static DependencyProperty cntKeyQueryProperty =
            DependencyProperty.Register("cntKeyQuery", typeof(string), typeof(ccLblBase), new UIPropertyMetadata(""));
        public string cntKeyQuery
        {
            get { return (string)base.GetValue(cntKeyQueryProperty); }
            set { SetValue(cntKeyQueryProperty, value); }
        }

        public static DependencyProperty cntTipNoteProperty =
            DependencyProperty.Register("cntTipNote", typeof(string), typeof(ccLblBase), new UIPropertyMetadata(""));
        public string cntTipNote
        {
            get { return (string)base.GetValue(cntTipNoteProperty); }
            set { SetValue(cntTipNoteProperty, value); }
        }

        public static DependencyProperty cntIsReadOnlyProperty =
            DependencyProperty.Register("cntIsReadOnly", typeof(bool), typeof(ccLblBase), new UIPropertyMetadata(false));
        public bool cntIsReadOnly
        {
            get { return (bool)base.GetValue(cntIsReadOnlyProperty); }
            set { SetValue(cntIsReadOnlyProperty, value); }
        }
        public static DependencyProperty txtHeightProperty =
            DependencyProperty.Register("txtHeight", typeof(double), typeof(ccLblBase), new PropertyMetadata(20.0));
        public double txtHeight
        {
            get { return (double)base.GetValue(txtHeightProperty); }
            set { SetValue(txtHeightProperty, value); }
        }
        public static DependencyProperty txtCharacterCasingProperty =
             DependencyProperty.Register("txtCharacterCasing", typeof(CharacterCasing), typeof(ccLblBase),
             new UIPropertyMetadata(CharacterCasing.Normal));
        public CharacterCasing txtCharacterCasing
        {
            get { return (CharacterCasing)GetValue(txtCharacterCasingProperty); }
            set { SetValue(txtCharacterCasingProperty, value); }
        }
        public static DependencyProperty txtMaxLengthProperty =
            DependencyProperty.Register("txtMaxLength", typeof(Int32), typeof(ccLblBase));
        public Int32 txtMaxLength
        {
            get { return (Int32)base.GetValue(txtMaxLengthProperty); }
            set { SetValue(txtMaxLengthProperty, value); }
        }
        public static DependencyProperty txtMaxHeightProperty =
            DependencyProperty.Register("txtMaxHeight", typeof(Int32), typeof(ccLblBase));
        public Int32 txtMaxHeight
        {
            get { return (Int32)base.GetValue(txtMaxHeightProperty); }
            set { SetValue(txtMaxHeightProperty, value); }
        }
        public static DependencyProperty txtDataTypeProperty =
            DependencyProperty.Register("txtDataType", typeof(Wpf256.CustomControls.TextDataType), typeof(ccLblBase), new UIPropertyMetadata(Wpf256.CustomControls.TextDataType.Character));
        public Wpf256.CustomControls.TextDataType txtDataType
        {
            get { return (Wpf256.CustomControls.TextDataType)base.GetValue(txtDataTypeProperty); }
            set { SetValue(txtDataTypeProperty, value); }
        }
        public static DependencyProperty txtMaskProperty =
            DependencyProperty.Register("txtMask", typeof(string), typeof(ccLblBase));
        public string txtMask
        {
            get { return (string)base.GetValue(txtMaskProperty); }
            set { SetValue(txtMaskProperty, value); }
        }

        public static DependencyProperty txtStringFormatEnabledProperty =
            DependencyProperty.Register("txtStringFormatEnabled", typeof(string), typeof(ccLblBase),
            new UIPropertyMetadata(""));
        public string txtStringFormatEnabled
        {
            get { return (string)base.GetValue(txtStringFormatEnabledProperty); }
            set { SetValue(txtStringFormatEnabledProperty, value); }
        }
        public static DependencyProperty txtStringFormatDisabledProperty =
            DependencyProperty.Register("txtStringFormatDisabled", typeof(string), typeof(ccLblBase),
            new UIPropertyMetadata(""));
        public string txtStringFormatDisabled
        {
            get { return (string)base.GetValue(txtStringFormatDisabledProperty); }
            set { SetValue(txtStringFormatDisabledProperty, value); }
        }
        public static DependencyProperty txtValidationRuleProperty =
            DependencyProperty.Register("txtValidationRule", typeof(string), typeof(ccLblBase),
            new UIPropertyMetadata(""));
        public string txtValidationRule
        {
            get { return (string)base.GetValue(txtValidationRuleProperty); }
            set { SetValue(txtValidationRuleProperty, value); }
        }
        public static DependencyProperty txtTextAlignmentProperty =
            DependencyProperty.Register("txtTextAlignment", typeof(TextAlignment), typeof(ccLblBase),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment txtTextAlignment
        {
            get { return (TextAlignment)GetValue(txtTextAlignmentProperty); }
            set { SetValue(txtTextAlignmentProperty, value); }
        }
        public static DependencyProperty txtFontWeightProperty =
            DependencyProperty.Register("txtFontWeight", typeof(FontWeight), typeof(ccLblBase), new PropertyMetadata(FontWeights.Normal));
        public FontWeight txtFontWeight
        {
            get { return (FontWeight)GetValue(txtFontWeightProperty); }
            set { SetValue(txtFontWeightProperty, value); }
        }

        public static DependencyProperty txtDecimalsProperty =
            DependencyProperty.Register("txtDecimals", typeof(int), typeof(ccLblBase), new PropertyMetadata(2));
        public int txtDecimals
        {
            get { return (int)base.GetValue(txtDecimalsProperty); }
            set { SetValue(txtDecimalsProperty, value); }
        }
        public static DependencyProperty RangeSelectorProperty =
            DependencyProperty.Register("RangeSelector", typeof(string), typeof(ccLblBase), new PropertyMetadata(""));
        public string RangeSelector
        {
            get { return (string)GetValue(RangeSelectorProperty); }
            set { SetValue(RangeSelectorProperty, value); }
        }
        #endregion

        #region cntIsRequiredChanged
        public void cntIsRequiredChanged(bool Value)
        {
            cntIsRequired = Value;
            bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
            if (lbl != null)
            {
                lbl.Foreground = Value ? Brushes.Red : Brushes.Black;
            }
        }
        #endregion

        #region LblBase Methods
        public void SetLblForeground(Brush Color)
        {
            try
            {
                if (Template != null)
                {
                    TextBlock lbl = Template.FindName("lbl", this) as TextBlock;
                    if (lbl != null)
                    {
                        lbl.Foreground = Color;
                    }
                }
            }
            catch (Exception exCmd)
            {
                TaskDialog.ShowWarning("Error en Control: " + this.Name, exCmd.Message);
            }
        }
        public void SetLblBackground(Brush Color)
        {
            try
            {
                if (Template != null)
                {
                    TextBlock lbl = Template.FindName("lbl", this) as TextBlock;
                    if (lbl != null)
                    {
                        lbl.Background = Color;
                    }
                }
            }
            catch (Exception exCmd)
            {
                TaskDialog.ShowWarning("Error en Control: " + this.Name, exCmd.Message);
            }
        }
        #endregion

        #region Label Properties
        public static DependencyProperty lblWidthProperty =
            DependencyProperty.Register("lblWidth", typeof(double), typeof(ccLblBase), new UIPropertyMetadata(100.0));
        public double lblWidth
        {
            get { return (double)base.GetValue(lblWidthProperty); }
            set { SetValue(lblWidthProperty, value); }
        }
        public static DependencyProperty lblFontSizeProperty =
            DependencyProperty.Register("lblFontSize", typeof(double), typeof(ccLblBase),
            new FrameworkPropertyMetadata(11.0));
        public double lblFontSize
        {
            get { return (double)GetValue(lblFontSizeProperty); }
            set { SetValue(lblFontSizeProperty, value); }
        }
        public static DependencyProperty lblFontWeightProperty =
            DependencyProperty.Register("lblFontWeight", typeof(FontWeight), typeof(ccLblBase),
            new UIPropertyMetadata(FontWeights.Normal));
        public FontWeight lblFontWeight
        {
            get { return (FontWeight)GetValue(lblFontWeightProperty); }
            set { SetValue(lblFontWeightProperty, value); }
        }
        public static DependencyProperty lblTextAlignmentProperty =
            DependencyProperty.Register("lblTextAlignment", typeof(TextAlignment), typeof(ccLblBase),
            new PropertyMetadata(TextAlignment.Justify));
        public TextAlignment lblTextAlignment
        {
            get { return (TextAlignment)GetValue(lblTextAlignmentProperty); }
            set { SetValue(lblTextAlignmentProperty, value); }
        }
        public static DependencyProperty lblFontStyleProperty =
            DependencyProperty.Register("lblFontStyle", typeof(FontStyle), typeof(ccLblBase),
            new UIPropertyMetadata(FontStyles.Italic));
        public FontStyle lblFontStyle
        {
            get { return (FontStyle)GetValue(lblFontStyleProperty); }
            set { base.SetValue(lblFontStyleProperty, value); }
        }
        public static DependencyProperty lblForegroundProperty =
                DependencyProperty.Register("lblForeground", typeof(Brush), typeof(ccLblBase),
                new UIPropertyMetadata(Brushes.Black));
        public Brush lblForeground
        {
            get { return (Brush)GetValue(lblForegroundProperty); }
            set { SetValue(lblForegroundProperty, value); }
        }
        public static DependencyProperty lblBackgroundProperty =
             DependencyProperty.Register("lblBackground", typeof(Brush), typeof(ccLblBase),
             new UIPropertyMetadata(Brushes.Transparent));
        public Brush lblBackground
        {
            get { return (Brush)GetValue(lblBackgroundProperty); }
            set { SetValue(lblBackgroundProperty, value); }
        }
        #endregion

        #region Value Properties
        public static DependencyProperty valWidthProperty =
            DependencyProperty.Register("valWidth", typeof(double), typeof(ccLblBase), new PropertyMetadata(200.0));
        public double valWidth
        {
            get { return (double)base.GetValue(valWidthProperty); }
            set { SetValue(valWidthProperty, value); }
        }
        public static DependencyProperty valQueryWidthProperty =
            DependencyProperty.Register("valQueryWidth", typeof(double), typeof(ccLblBase), new PropertyMetadata(0.0));
        public double valQueryWidth
        {
            get { return (double)base.GetValue(valQueryWidthProperty); }
            set { SetValue(valQueryWidthProperty, value); }
        }
        public static DependencyProperty valFontSizeProperty =
            DependencyProperty.Register("valFontSize", typeof(double), typeof(ccLblBase),
            new FrameworkPropertyMetadata(11.0));
        public double valFontSize
        {
            get { return (double)GetValue(valFontSizeProperty); }
            set { SetValue(valFontSizeProperty, value); }
        }

        public static DependencyProperty valBindingProperty =
            DependencyProperty.Register("valBinding", typeof(bool), typeof(ccLblBase), new PropertyMetadata(false));
        public bool valBinding
        {
            get { return (bool)GetValue(valBindingProperty); }
            set { SetValue(valBindingProperty, value); }
        }
        public static DependencyProperty valValidationErrorProperty =
            DependencyProperty.Register("valValidationError", typeof(string), typeof(ccLblBase), new PropertyMetadata(""));
        public string valValidationError
        {
            get { return (string)GetValue(valValidationErrorProperty); }
            set { SetValue(valValidationErrorProperty, value); }
        }
        #endregion

        static ccLblBase()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ccLblBase), new FrameworkPropertyMetadata(typeof(ccLblBase)));
        }

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            ucParent = ControlsHelper.FindParentcnChildForm(this);
            string name = this.Name;
            Thickness margin = this.Margin;
            Grid grd = this.Template.FindName("grd", this) as Grid;
            try
            {
                if (cntVerticalOrientation)
                {
                    double KeyWidth = 0;
                    ColumnDefinition col = this.Template.FindName("col1", this) as ColumnDefinition;
                    if (col != null)
                    {
                        if ((lblWidth > 5 || lblWidth == 0) & lblBackground == Brushes.Transparent)
                            col.Width = new GridLength(lblWidth + cntLeftMargin, GridUnitType.Star);
                        else
                            col.Width = new GridLength(lblWidth, GridUnitType.Star);
                    }
                    col = this.Template.FindName("col2", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(valWidth, GridUnitType.Star);
                    bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
                    if (lbl != null)
                    {
                        KeyWidth = lblWidth;
                        lbl.Height = cntHeight;
                        lbl.Width = lblWidth;
                        if (lblTextAlignment == TextAlignment.Justify)
                            lbl.TextAlignment = TextAlignment.Right;
                        else
                            lbl.TextAlignment = lblTextAlignment;
                        lbl.FontWeight = lblFontWeight;
                        lbl.FontSize = lblFontSize;
                        lbl.FontStyle = lblFontStyle;
                        if (this.Name != "LblTabHeader")
                            lbl.Foreground = lblForeground;
                        lbl.Background = lblBackground;
                        lbl.IsEnabled = cntIsEnabled;
                        lbl.OriginalWidth = lbl.Width;
                        lbl.OriginalFont = lbl.FontSize;
                        if (cntLeftMargin == 0)
                            lbl.Margin = new Thickness(0, 0, 0, 0);
                        // soluciona el error que sucede cuando la longitud
                        lbl.TextWrapping = TextWrapping.Wrap;
                        // del texto es mayor que width
                    }
                    if (grd != null)
                    {
                        grd.Height = cntHeight + txtHeight - _valHeight + cntBottomMargin;
                        if (KeyWidth == 1)
                            grd.Width = 1 + valWidth;
                        else
                            grd.Width = KeyWidth == 0 ? cntLeftMargin + valWidth : (lblBackground == Brushes.Transparent ? cntLeftMargin : 0) + KeyWidth + valWidth;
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
                        grd.Width = valWidth;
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
                        lbl.Width = valWidth;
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
                        // soluciona el error que sucede cuando la longitud
                        lbl.TextWrapping = TextWrapping.Wrap;
                        // del texto es mayor que width
                    }
                }
            }
            catch { }
        }
        #endregion

        #region RaiseLostFocus
        public static readonly RoutedEvent RaiseLostFocusEvent = EventManager.RegisterRoutedEvent("RaiseLostFocus", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblBase));
        public event RoutedEventHandler RaiseLostFocus
        {
            add { AddHandler(RaiseLostFocusEvent, value); }
            remove { RemoveHandler(RaiseLostFocusEvent, value); }
        }
        #endregion

        #region OnLostFocus
        public void OnLostFocus()
        {
            RaiseEvent(new RoutedEventArgs(RaiseLostFocusEvent));
        }
        #endregion

    }
}