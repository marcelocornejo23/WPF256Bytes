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
using Microsoft.Windows.Controls;

namespace Wpf256.CustomControls
{
    #region baMaskTextBox
    //NO FUNCIONA BIEN
    //FALTA ESPECIFICAR QUE TIPO DE VALORES SON VALIDOS
    //FALTA ESPECIFICAR QUE TIPO DE CARACTERES SE UTILIZAN COMO SEPARADORES
    //public class baMaskTextBox : TextBox
    //{
    //    public double OriginalWidth = 0;
    //    public double OriginalFont = 0;
    //    public string Mask = "";
  
    //    public baMaskTextBox()
    //    {
    //        SizeChanged += OnSizeChanged;
    //        TextChanged += OnTextChanged;
    //    }

    //    #region SizeChanged
    //    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    //    {
    //        try
    //        {
    //            Control tmp = sender as Control;
    //            if (OriginalWidth == 0 & e.PreviousSize.Width != 0)
    //            {
    //                OriginalWidth = e.PreviousSize.Width;
    //                OriginalFont = tmp.FontSize;
    //            }
    //            if (OriginalWidth != 0)
    //            {
    //                double xchange = e.NewSize.Width / OriginalWidth;
    //                tmp.FontSize = OriginalFont * xchange;
    //            }
    //        }
    //        catch (Exception exCmd)
    //        {
    //            CustomControls.TaskDialog.ShowException(exCmd);
    //        }
    //    }
    //    #endregion

    //    #region OnTextChanged
    //    private void OnTextChanged(object sender, TextChangedEventArgs e)
    //    {
    //        this.CaretIndex = this.Text.Length;

    //        var tbEntry = sender as baMaskTextBox;

    //        if (tbEntry != null && tbEntry.Text.Length > 0)
    //        {
    //            tbEntry.Text = FormatString(tbEntry.Text);
    //        }
    //    }
    //    #endregion

    //    #region IsValid
    //    private bool IsValid(string str, int position)
    //    {
    //        bool result = true;
    //        if (position>Mask.Length)
    //            result = false;
    //        return result;
    //    }
    //    #endregion

    //    #region IsSeparator
    //    private bool IsSeparator(string MaskSep)
    //    {
    //        bool result = false;
    //        if (MaskSep.Contains("-"))
    //            result = true;
    //        return result;
    //    }
    //    #endregion

    //    #region FormatString
    //    private string FormatString(string str)
    //    {
    //        StringBuilder sb = new StringBuilder();
    //        for (int i = 0; i < str.Length; i++)
    //        { 
    //            if (IsValid(str.Substring(i, 1), i))
    //            {
    //                if (i <= Mask.Length)
    //                {
    //                    if (IsSeparator(Mask.Substring(i, 1)))
    //                    {
    //                        sb.Append(Mask.Substring(i, 1));
    //                    }
    //                }
    //                sb.Append(str.Substring(i, 1));
    //            }
    //        }
    //        return sb.ToString();
    //    }
    //    #endregion
    //}
    #endregion

    public class bcMaskTextBox : TextBox
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;

        public static DependencyProperty MaskProperty =
            DependencyProperty.Register("Mask", typeof(string), typeof(ccLblBase));
        public string Mask
        {
            get { return (string)base.GetValue(MaskProperty); }
            set { SetValue(MaskProperty, value); }
        }

        public bcMaskTextBox()
        {
            TextChanged += OnTextChanged;
        }

        #region OnTextChanged
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            this.CaretIndex = this.Text.Length;

            var tbEntry = sender as bcMaskTextBox;

            if (tbEntry != null && tbEntry.Text.Length > 0)
            {
                tbEntry.Text = formatNumber(tbEntry.Text);
            }
        }
        #endregion

        #region FormatNumber
        private string formatNumber(string MaskedNum)
        {
            int x;
            StringBuilder sb1 = new StringBuilder();
            StringBuilder sb2 = new StringBuilder();

            if (MaskedNum != null)
            {
                for (int i = 0; i < MaskedNum.Length; i++)
                {
                    if (int.TryParse(MaskedNum.Substring(i, 1), out x))
                    {
                        sb1.Append(x.ToString());
                    }
                }
                switch (Mask)
                {
                    case "00/00/00":
                        return FormatDate(sb1.ToString()).ToString();
                    case "00-00000000-0":
                        return FormatCuit(sb1.ToString()).ToString();
                    case "000-00-0000000000-0":
                        return FormatBankAccount(sb1.ToString()).ToString();
                    case "000-0000-0-0000000000000-0":
                        return FormatCBU(sb1.ToString()).ToString();
                    default:
                        break;
                }

            }
            return sb1.ToString();
        }
        #endregion

        #region FormatDate
        public static StringBuilder FormatDate(string sb1)
        {
            StringBuilder sb2 = new StringBuilder();

            if (sb1.Length > 0) sb2.Append(sb1.Substring(0, 1));
            if (sb1.Length > 1) sb2.Append(sb1.Substring(1, 1));
            if (sb1.Length > 2) sb2.Append("/");
            if (sb1.Length > 2) sb2.Append(sb1.Substring(2, 1));
            if (sb1.Length > 3) sb2.Append(sb1.Substring(3, 1));
            if (sb1.Length > 4) sb2.Append("/");
            if (sb1.Length > 4) sb2.Append(sb1.Substring(4, 1));
            if (sb1.Length > 5) sb2.Append(sb1.Substring(5, 1));
            return sb2;
        }
        #endregion

        #region FormatCuit
        public static StringBuilder FormatCuit(String sb1)
        {
            StringBuilder sb2 = new StringBuilder();

            if (sb1.Length > 0) sb2.Append(sb1.Substring(0, 1));
            if (sb1.Length > 1) sb2.Append(sb1.Substring(1, 1));
            if (sb1.Length > 2) sb2.Append("-");
            if (sb1.Length > 2) sb2.Append(sb1.Substring(2, 1));
            if (sb1.Length > 3) sb2.Append(sb1.Substring(3, 1));
            if (sb1.Length > 4) sb2.Append(sb1.Substring(4, 1));
            if (sb1.Length > 5) sb2.Append(sb1.Substring(5, 1));
            if (sb1.Length > 6) sb2.Append(sb1.Substring(6, 1));
            if (sb1.Length > 7) sb2.Append(sb1.Substring(7, 1));
            if (sb1.Length > 8) sb2.Append(sb1.Substring(8, 1));
            if (sb1.Length > 9) sb2.Append(sb1.Substring(9, 1));
            if (sb1.Length > 10) sb2.Append("-");
            if (sb1.Length > 10) sb2.Append(sb1.Substring(10, 1));
            return sb2;
        }
        #endregion

        #region FormatBankAccount
        public static StringBuilder FormatBankAccount(String sb1)
        {
            StringBuilder sb2 = new StringBuilder();

            if (sb1.Length > 0) sb2.Append(sb1.Substring(0, 1));
            if (sb1.Length > 1) sb2.Append(sb1.Substring(1, 1));
            if (sb1.Length > 2) sb2.Append(sb1.Substring(2, 1));
            if (sb1.Length > 3) sb2.Append("-");
            if (sb1.Length > 3) sb2.Append(sb1.Substring(3, 1));
            if (sb1.Length > 4) sb2.Append(sb1.Substring(4, 1));
            if (sb1.Length > 5) sb2.Append("-");
            if (sb1.Length > 5) sb2.Append(sb1.Substring(5, 1));
            if (sb1.Length > 6) sb2.Append(sb1.Substring(6, 1));
            if (sb1.Length > 7) sb2.Append(sb1.Substring(7, 1));
            if (sb1.Length > 8) sb2.Append(sb1.Substring(8, 1));
            if (sb1.Length > 9) sb2.Append(sb1.Substring(9, 1));
            if (sb1.Length > 10) sb2.Append(sb1.Substring(10, 1));
            if (sb1.Length > 11) sb2.Append(sb1.Substring(11, 1));
            if (sb1.Length > 12) sb2.Append(sb1.Substring(12, 1));
            if (sb1.Length > 13) sb2.Append(sb1.Substring(13, 1));
            if (sb1.Length > 14) sb2.Append(sb1.Substring(14, 1));
            if (sb1.Length > 15) sb2.Append("-");
            if (sb1.Length > 15) sb2.Append(sb1.Substring(15, 1));
            return sb2;
        }
        #endregion

        #region FormatCBU
        public static StringBuilder FormatCBU(String sb1)
        {
            StringBuilder sb2 = new StringBuilder();

            if (sb1.Length > 0) sb2.Append(sb1.Substring(0, 1));
            if (sb1.Length > 1) sb2.Append(sb1.Substring(1, 1));
            if (sb1.Length > 2) sb2.Append(sb1.Substring(2, 1));
            if (sb1.Length > 3) sb2.Append("-");
            if (sb1.Length > 3) sb2.Append(sb1.Substring(3, 1));
            if (sb1.Length > 4) sb2.Append(sb1.Substring(4, 1));
            if (sb1.Length > 5) sb2.Append(sb1.Substring(5, 1));
            if (sb1.Length > 6) sb2.Append(sb1.Substring(6, 1));
            if (sb1.Length > 7) sb2.Append("-");
            if (sb1.Length > 7) sb2.Append(sb1.Substring(7, 1));
            if (sb1.Length > 8) sb2.Append("-");
            if (sb1.Length > 8) sb2.Append(sb1.Substring(8, 1));
            if (sb1.Length > 9) sb2.Append(sb1.Substring(9, 1));
            if (sb1.Length > 10) sb2.Append(sb1.Substring(10, 1));
            if (sb1.Length > 11) sb2.Append(sb1.Substring(11, 1));
            if (sb1.Length > 12) sb2.Append(sb1.Substring(12, 1));
            if (sb1.Length > 13) sb2.Append(sb1.Substring(13, 1));
            if (sb1.Length > 14) sb2.Append(sb1.Substring(14, 1));
            if (sb1.Length > 15) sb2.Append(sb1.Substring(15, 1));
            if (sb1.Length > 16) sb2.Append(sb1.Substring(16, 1));
            if (sb1.Length > 17) sb2.Append(sb1.Substring(17, 1));
            if (sb1.Length > 18) sb2.Append(sb1.Substring(18, 1));
            if (sb1.Length > 19) sb2.Append(sb1.Substring(19, 1));
            if (sb1.Length > 20) sb2.Append(sb1.Substring(20, 1));
            if (sb1.Length > 21) sb2.Append("-");
            if (sb1.Length > 21) sb2.Append(sb1.Substring(21, 1));
            return sb2;
        }
        #endregion
    }

    public class ccMaskedTextBox : MaskedTextBox
    {
        double _originalsize = 0;
        double _originalfont = 0;
        public ccMaskedTextBox()
        {
            GotFocus += new RoutedEventHandler(ccGotFocus);
            LostFocus += new RoutedEventHandler(ccLostFocus);
            Loaded += OnLoaded;
        }

        #region Focus
        public void ccGotFocus(object sender, RoutedEventArgs e)
        {
            this.PromptChar = char.Parse("_");
        }

        public void ccLostFocus(object sender, RoutedEventArgs e)
        {
            this.PromptChar = char.Parse(" ");
        }
        #endregion

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            SizeChanged += OnSizeChanged;
        }
        #endregion

        #region SizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                Control tmp = sender as Control;
                if (_originalsize == 0)
                {
                    _originalsize = e.PreviousSize.Width;
                    _originalfont = tmp.FontSize;
                }
                double xchange = e.NewSize.Width / _originalsize;
                tmp.FontSize = _originalfont * xchange;
                //Control tmp = sender as Control;
                //tmp.FontSize = (e.NewSize.Height - e.NewSize.Height * .05d) / tmp.FontFamily.LineSpacing;
            }
            catch (Exception oEx)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCMASKTEXTBOX", oEx);
            }
        }
        #endregion
    }

    public class ccLblMaskedTextBox : ccLblBase
    {
        int _valHeight = 20;

        #region OnApplyTemplate
        protected void ctrlGotFocus(object sender, RoutedEventArgs e)
        {
            TextBox val = this.Template.FindName("txt", this) as TextBox;
            if (val != null)
            {
                val.Focus();
            }
        }

        public override void OnApplyTemplate()
        {
            GotFocus += ctrlGotFocus;
            base.OnApplyTemplate();
            ccMaskedTextBox val = this.Template.FindName("txt", this) as ccMaskedTextBox;
            if (val != null)
            {
                if (valBinding)
                {
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(this.Name);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    BindingOperations.SetBinding(val, MaskedTextBox.TextProperty, myBinding);
                }
                val.Mask = txtMask;
                val.PromptChar = char.Parse(" ");
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Height = _valHeight;
                val.Width = valWidth;
                val.CharacterCasing = txtCharacterCasing;
                if (txtMaxLength != 0)
                    val.MaxLength = txtMaxLength;
            }
        }
        #endregion
    }
}
