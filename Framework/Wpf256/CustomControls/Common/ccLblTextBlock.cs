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
    public class ccLblTextBlase : ccLblBase
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcTextBlock val = this.Template.FindName("lbl", this) as bcTextBlock;
            if (val != null)
            {
                val.IsEnabled = cntIsEnabled;
                val.Width = lblWidth;
                val.Height = txtHeight;
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
                val.TextAlignment = lblTextAlignment;
            }
        }
        #endregion
    }
    public class ccLblTextBlock : ccLblBase
    {
        #region Properties
        public static DependencyProperty txtSetColorProperty =
                DependencyProperty.Register("txtSetColor", typeof(bool), typeof(ccLblTextBlock),
                new UIPropertyMetadata(true));
        public bool txtSetColor
        {
            get { return (bool)GetValue(txtSetColorProperty); }
            set { SetValue(txtForegroundProperty, value); }
        }
        public static DependencyProperty txtForegroundProperty =
                DependencyProperty.Register("txtForeground", typeof(Brush), typeof(ccLblTextBlock),
                new UIPropertyMetadata(Brushes.Black));
        public Brush txtForeground
        {
            get { return (Brush)GetValue(txtForegroundProperty); }
            set { SetValue(txtForegroundProperty, value); }
        }
        public static DependencyProperty txtBackgroundProperty =
             DependencyProperty.Register("txtBackground", typeof(Brush), typeof(ccLblTextBlock),
             new UIPropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF5F5F5"))));
        public Brush txtBackground
        {
            get { return (Brush)GetValue(txtBackgroundProperty); }
            set { SetValue(txtBackgroundProperty, value); }
        }
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            try
            {
                Border bor = this.Template.FindName("bor", this) as Border;
                if (bor != null)
                {
                    bor.Height = txtHeight;
                }
                bcTextBlock val = this.Template.FindName("txt", this) as bcTextBlock;
                if (val != null)
                {
                    if (valBinding)
                    {
                        /// se utiliza para poder usar la misma fuente de datos en mas de un cursor 
                        /// en el mismo formulario, ej: 1_Name, 2_Name, x_Name
                        string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                        Binding myBinding = new Binding();
                        myBinding.Path = new PropertyPath(pathName);
                        myBinding.Mode = BindingMode.OneWay;
                        myBinding.StringFormat = txtStringFormatDisabled;
                        BindingOperations.SetBinding(val, TextBlock.TextProperty, myBinding);
                    }
                    val.IsEnabled = cntIsEnabled;
                    val.FontSize = valFontSize;
                    val.Width = valWidth;
                    val.Height = txtHeight;
                    val.OriginalWidth = val.Width;
                    val.OriginalFont = val.FontSize;
                    //// soluciona el error que sucede cuando la longitud
                    val.TextWrapping = TextWrapping.Wrap;
                    //// del texto es mayor que width
                    val.TextAlignment = txtTextAlignment;
                    val.FontWeight = txtFontWeight;
                    if (txtSetColor)
                    {
                        val.Background = txtBackground;
                        val.Foreground = txtForeground;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }

    public class ccLblTextBlox : ccLblBase
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcTextBlox val = this.Template.FindName("txt", this) as bcTextBlox;
            if (val != null)
            {
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Width = valWidth;
                val.Height = txtHeight;
                // soluciona el error que sucede cuando la longitud
                val.TextWrapping = TextWrapping.Wrap;
                // del texto es mayor que width
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
            }
        }
        #endregion
    }

    public class ccLblTextBlow : ccLblBase
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcTextBlock val = this.Template.FindName("txt", this) as bcTextBlock;
            if (val != null)
            {
                if (valBinding)
                {
                    /// se utiliza para poder usar la misma fuente de datos en mas de un cursor 
                    /// en el mismo formulario, ej: 1_Name, 2_Name, x_Name
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.OneWay;
                    myBinding.StringFormat = txtStringFormatDisabled;
                    BindingOperations.SetBinding(val, TextBlock.TextProperty, myBinding);
                }
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Width = valWidth;
                val.TextWrapping = TextWrapping.Wrap;
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
            }
        }
        #endregion
    }

    public class ccLblRegBlock : ccCommon
    {
        #region Key
        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register(
             "Key",
             typeof(string),
             typeof(ccLblRegBlock),
             new PropertyMetadata(default(string)));
        public string Key
        {
            get { return (string)GetValue(KeyProperty); }
            set { SetValue(KeyProperty, value); }
        }
        #endregion

        static ccLblRegBlock()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ccLblRegBlock), new FrameworkPropertyMetadata(typeof(ccLblRegBlock)));
        }

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            double lblWidth = 0;
            double valWidth = 0;
            TextBlock lbl = this.Template.FindName("lbl", this) as TextBlock;
            if (lbl != null)
                lblWidth = lbl.Width;
            TextBlock val = this.Template.FindName("txt", this) as TextBlock;
            if (val != null)
            {
                Binding myBinding = new Binding();
                myBinding.Path = new PropertyPath(this.Name);
                myBinding.Mode = BindingMode.OneWay;
                myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                BindingOperations.SetBinding(val, TextBlock.TextProperty, myBinding);
                valWidth = val.Width;
            }
            Grid grd = this.Template.FindName("grd", this) as Grid;
            if (grd != null)
            {
                grd.Width = lblWidth + 5 + valWidth + 5;
                grd.HorizontalAlignment = HorizontalAlignment.Left;
            }
            ColumnDefinition col = this.Template.FindName("col1", this) as ColumnDefinition;
            if (col != null)
                col.Width = new GridLength(lblWidth + 5, GridUnitType.Star);
            col = this.Template.FindName("col2", this) as ColumnDefinition;
            if (col != null)
                col.Width = new GridLength(valWidth + 5, GridUnitType.Star);
        }
        #endregion
    }

    public class ccLblTotBlock : ccCommon
    {
        public double OriginalHeight = 0;
        public double OriginalWidth = 0;
        public double OriginalLeft = 0;

        #region Properties
        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register(
             "Key",
             typeof(string),
             typeof(ccLblTotBlock),
             new PropertyMetadata(default(string)));
        public string Key
        {
            get { return (string)GetValue(KeyProperty); }
            set { SetValue(KeyProperty, value); }
        }
        public static DependencyProperty valWidthProperty =
            DependencyProperty.Register("valWidth", typeof(double), typeof(ccLblTotBlock), new PropertyMetadata(200.0));
        public double valWidth
        {
            get { return (double)base.GetValue(valWidthProperty); }
            set { SetValue(valWidthProperty, value); }
        }
        #endregion

        #region lbl Properties
        public static DependencyProperty lblFontSizeProperty =
            DependencyProperty.Register("lblFontSize", typeof(double), typeof(ccLblTotBlock),
            new FrameworkPropertyMetadata(9.0));
        public double lblFontSize
        {
            get { return (double)GetValue(lblFontSizeProperty); }
            set { SetValue(lblFontSizeProperty, value); }
        }
        public static DependencyProperty lblTextAlignmentProperty =
            DependencyProperty.Register("lblTextAlignment", typeof(TextAlignment), typeof(ccLblTotBlock),
            new PropertyMetadata(TextAlignment.Center));
        public TextAlignment lblTextAlignment
        {
            get { return (TextAlignment)GetValue(lblTextAlignmentProperty); }
            set { SetValue(lblTextAlignmentProperty, value); }
        }
        public static DependencyProperty lblFontStyleProperty =
            DependencyProperty.Register("lblFontStyle", typeof(FontStyle), typeof(ccLblTotBlock),
            new UIPropertyMetadata(FontStyles.Normal));
        public FontStyle lblFontStyle
        {
            get { return (FontStyle)GetValue(lblFontStyleProperty); }
            set { base.SetValue(lblFontStyleProperty, value); }
        }
        public static DependencyProperty lblForegroundProperty =
                DependencyProperty.Register("lblForeground", typeof(Brush), typeof(ccLblTotBlock),
                new UIPropertyMetadata(Brushes.Black));
        public Brush lblForeground
        {
            get { return (Brush)GetValue(lblForegroundProperty); }
            set { SetValue(lblForegroundProperty, value); }
        }
        public static DependencyProperty lblBackgroundProperty =
             DependencyProperty.Register("lblBackground", typeof(Brush), typeof(ccLblTotBlock),
             new UIPropertyMetadata(Brushes.Transparent));
        public Brush lblBackground
        {
            get { return (Brush)GetValue(lblBackgroundProperty); }
            set { SetValue(lblBackgroundProperty, value); }
        }
        #endregion

        #region txt Properties
        public static DependencyProperty valBindingProperty =
            DependencyProperty.Register("valBinding", typeof(bool), typeof(ccLblTotBlock), new PropertyMetadata(false));
        public bool valBinding
        {
            get { return (bool)GetValue(valBindingProperty); }
            set { SetValue(valBindingProperty, value); }
        }
        public static DependencyProperty txtStringFormatDisabledProperty =
            DependencyProperty.Register("txtStringFormatDisabled", typeof(string), typeof(ccLblTotBlock),
            new UIPropertyMetadata(""));
        public string txtStringFormatDisabled
        {
            get { return (string)base.GetValue(txtStringFormatDisabledProperty); }
            set { SetValue(txtStringFormatDisabledProperty, value); }
        }
        public static DependencyProperty txtFontSizeProperty =
            DependencyProperty.Register("txtFontSize", typeof(double), typeof(ccLblTotBlock),
            new FrameworkPropertyMetadata(9.0));
        public double txtFontSize
        {
            get { return (double)GetValue(txtFontSizeProperty); }
            set { SetValue(txtFontSizeProperty, value); }
        }
        public static DependencyProperty txtTextAlignmentProperty =
            DependencyProperty.Register("txtTextAlignment", typeof(TextAlignment), typeof(ccLblTotBlock),
            new PropertyMetadata(TextAlignment.Center));
        public TextAlignment txtTextAlignment
        {
            get { return (TextAlignment)GetValue(txtTextAlignmentProperty); }
            set { SetValue(txtTextAlignmentProperty, value); }
        }
        public static DependencyProperty txtFontStyleProperty =
            DependencyProperty.Register("txtFontStyle", typeof(FontStyle), typeof(ccLblTotBlock),
            new UIPropertyMetadata(FontStyles.Normal));
        public FontStyle txtFontStyle
        {
            get { return (FontStyle)GetValue(txtFontStyleProperty); }
            set { base.SetValue(txtFontStyleProperty, value); }
        }
        public static DependencyProperty txtForegroundProperty =
                DependencyProperty.Register("txtForeground", typeof(Brush), typeof(ccLblTotBlock),
                new UIPropertyMetadata(Brushes.Black));
        public Brush txtForeground
        {
            get { return (Brush)GetValue(txtForegroundProperty); }
            set { SetValue(txtForegroundProperty, value); }
        }
        public static DependencyProperty txtBackgroundProperty =
             DependencyProperty.Register("txtBackground", typeof(Brush), typeof(ccLblTotBlock),
             new UIPropertyMetadata(Brushes.Transparent));
        public Brush txtBackground
        {
            get { return (Brush)GetValue(txtBackgroundProperty); }
            set { SetValue(txtBackgroundProperty, value); }
        }
        #endregion

        #region Constants
        double _lblHeight = 10;
        double _txtHeight = 15;
        #endregion

        static ccLblTotBlock()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ccLblTotBlock), new FrameworkPropertyMetadata(typeof(ccLblTotBlock)));
        }

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            string name = this.Name;
            Thickness margin = this.Margin;
            Grid grd = this.Template.FindName("grd", this) as Grid;
            if (grd != null)
            {
                grd.Height = _lblHeight + _txtHeight;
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
                row.Height = new GridLength(_lblHeight, GridUnitType.Star);
            row = this.Template.FindName("row2", this) as RowDefinition;
            if (row != null)
                row.Height = new GridLength(_txtHeight, GridUnitType.Star);
            bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
            if (lbl != null)
            {
                lbl.Height = _lblHeight;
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
            }
            bcTextBlox txt = this.Template.FindName("txt", this) as bcTextBlox;
            if (txt != null)
            {
                txt.Height = _txtHeight;
                txt.Width = valWidth;
                if (txtTextAlignment == TextAlignment.Justify)
                    txt.TextAlignment = TextAlignment.Left;
                else
                    txt.TextAlignment = txtTextAlignment;
                txt.FontSize = txtFontSize;
                txt.FontStyle = txtFontStyle;
                txt.Foreground = txtForeground;
                txt.Background = txtBackground;
                txt.OriginalWidth = txt.Width;
                txt.OriginalFont = txt.FontSize;
                if (valBinding)
                {
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.OneWay;
                    myBinding.StringFormat = txtStringFormatDisabled;
                    BindingOperations.SetBinding(txt, TextBox.TextProperty, myBinding);
                }
            }
        }
        #endregion
    }
}
