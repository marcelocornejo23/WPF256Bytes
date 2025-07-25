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
using System.Globalization;
using System.Text.RegularExpressions;
using System.Runtime.ConstrainedExecution;

namespace Wpf256.CustomControls
{
    public class bcTextBox : TextBox
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public bcTextBox()
        {
            SizeChanged += OnSizeChanged;
            TextChanged += OnTextChanged;
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            KeyBindingsHelper.AddKeyBinding(this, new WriteTextBoxCommand());
        }
        #endregion

        #region TextChanged
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            string displayvalue = "";
            if (!String.IsNullOrWhiteSpace(Text.ToString()))
            {
                displayvalue = Text;
            }
            ccLblBase ctr = ControlsHelper.FindParentccLblBase(this);
            if (ctr != null)
            {
                ctr.DisplayValue = displayvalue;
            }
        }
        #endregion

        #region SizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                Control tmp = sender as Control;
                if (OriginalWidth == 0 & e.PreviousSize.Width != 0)
                {
                    OriginalWidth = e.PreviousSize.Width;
                    OriginalFont = tmp.FontSize;
                }
                if (OriginalWidth != 0)
                {
                    double xchange = e.NewSize.Width / OriginalWidth;
                    tmp.FontSize = OriginalFont * xchange;
                }
                //Control tmp = sender as Control;
                //tmp.FontSize = (e.NewSize.Height - e.NewSize.Height * .05d) / tmp.FontFamily.LineSpacing;
            }
            catch (Exception oEx)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCTEXTBOX", oEx);
            }
        }
        #endregion

        #region OnKeyDown
        // si se presiona Escape se resetea el contenido del textbox
        protected override void OnKeyDown(KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Escape:
                    if (this.Text.Length == 8 && this.Text.Substring(2, 1) == "/" && this.Text.Substring(5, 1) == "/")
                        this.Text = "01/01/01";
                    else
                        this.Text = "";
                    break;
                case Key.Enter:
                    // traslada el foco al proximo control
                    FocusNavigationDirection focusDirection = FocusNavigationDirection.Next;
                    TraversalRequest request = new TraversalRequest(focusDirection);
                    UIElement elementWithFocus = Keyboard.FocusedElement as UIElement;
                    if (elementWithFocus != null)
                        elementWithFocus.MoveFocus(request);
                    e.Handled = true;
                    ccLblTextBox ctr = ControlsHelper.FindParentccLblTextBox(this);
                    if (ctr != null)
                    {
                        ctr.OnKeyDownEnter();
                    }
                    break;
            }
        }
        #endregion

        #region OnGotFocus
        // al recibir el foco se selecciona todo el contenido del textbox
        protected override void OnGotFocus(RoutedEventArgs e)
        {
            this.SelectAll();
        }
        #endregion

        #region OnLostFocus
        protected override void OnLostFocus(RoutedEventArgs e)
        {
            ccLblBase ctr = ControlsHelper.FindParentccLblBase(this);
            if (ctr != null)
            {
                ctr.OnLostFocus();
            }
        }
        #endregion

        public virtual void ValueChanged() { }

    }

    #region bcTextValid
    public class bcTextValid : bcTextBox
    {
        public bcTextValid()
        {
            PreviewTextInput += OnPreviewTextInput;
        }

        #region PreviewTextInput
        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Validation(e);
        }
        public virtual void Validation(TextCompositionEventArgs e) { }
        #endregion
    }
    #endregion

    #region bcTextBoxInteger
    public class bcTextBoxInteger : bcTextValid
    {
        /// <summary>
        /// utilizo tag="0" para blanquear el control en bcApplication MouseDoubleClick
        /// </summary>
        public bcTextBoxInteger()
        {
            Tag = "0";
        }

        #region Validation
        public override void Validation(TextCompositionEventArgs e)
        {
            //se convierte a Ascci del la tecla presionada
            int ascci = Convert.ToInt32(Convert.ToChar(e.Text));
            //verificamos que se encuentre en ese rango que son entre el 0 y el 9
            if (ascci >= 48 && ascci <= 57)
                e.Handled = false;
            else
                e.Handled = true;
        }
        #endregion
    }
    #endregion

    #region bcTextBoxDecimal
    public class bcTextBoxDecimal : bcTextBox
    {
        private int Decimals = 2;
        public bcTextBoxDecimal()
        {
            Tag = "0";
            KeyDown += OnKeyDown;
            PreviewTextInput += OnPreviewTextInput;
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            KeyBindingsHelper.AddKeyBinding(this, new WriteTextBoxCommand());
            ccLblBase ctr = ControlsHelper.FindParentccLblBase(this);
            if (ctr != null) Decimals = Edl256.Helper.ConvertToInt32(ctr.txtDecimals);
        }
        #endregion

        #region OnKeyDown
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Decimal)
            {
                var txt = sender as TextBox;
                int caretPos = txt.CaretIndex;
                //txb.Text = txb.Text.Insert(txb.CaretIndex, System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
                txt.CaretIndex = caretPos + 1;
                e.Handled = true;
            }
        }
        #endregion

        #region OnKeyDown
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            //Tipeando 12* => 0.12, Tipeando 5* => 0.05
            if (e.Key == Key.Multiply)
            {
                var txt = sender as TextBox;
                string s = txt.Text;
                txt.Text.Replace("*", "");
            }
        }
        #endregion

        #region PreviewTextInput
        private void OnPreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            if(e.Text == "*")
            {
                var txt = sender as TextBox;
                if (!String.IsNullOrEmpty(txt.Text))
                {
                    decimal value = Edl256.Helper.ConvertToDecimal(txt.Text) / 100;
                    txt.Text = value.ToString();
                }
            }
            bool approvedDecimalPoint = false;
            if (e.Text == ".")
            {
                if (!((TextBox)sender).Text.Contains("."))
                    approvedDecimalPoint = true;
                ControlsHelper.SendKey(Key.Right);
            }
            if (!(char.IsDigit(e.Text, e.Text.Length - 1) || approvedDecimalPoint))
                e.Handled = true;
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            if (!String.IsNullOrEmpty(Text))
            {
                decimal value = Math.Round(Edl256.Helper.ConvertToDecimal(Text), Decimals);
                Text = value.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region WriteTextBoxCommand
    public class WriteTextBoxCommand : ICommand
    {
        public void Execute(object parameter)
        {
            try
            {
                object[] param = (object[])parameter;
                TextBox txt = (TextBox)param[0];
                txt.Text = param[1].ToString();
                txt.SelectionStart = txt.Text.Length;
            }
            catch { }
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public event EventHandler CanExecuteChanged;
    }
    #endregion

    #region bcTextBoxEmail
    public static class ValidatorExtensions
    {
        public static bool IsValidEmailAddress(this string s)
        {
            Regex regex = new Regex(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");
            return regex.IsMatch(s);
        }
    }
    public class bcTextBoxEmail : bcTextBox
    {
        public bcTextBoxEmail()
        {
            TextChanged += OnTextChanged;
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            bool result = ValidatorExtensions.IsValidEmailAddress(Text);
        }
    }
    #endregion

    #region bcTextSearch
    public class bcTextSearch : bcTextBox
    {
        #region PreSearchEvent
        public static readonly RoutedEvent PreSearchEvent = EventManager.RegisterRoutedEvent("PreSearch", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(bcTextSearch));
        public event RoutedEventHandler PreSearch
        {
            add { AddHandler(PreSearchEvent, value); }
            remove { RemoveHandler(PreSearchEvent, value); }
        }
        #endregion

        #region PostSearchEvent
        public static readonly RoutedEvent PostSearchEvent = EventManager.RegisterRoutedEvent("PostSearch", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(bcTextSearch));
        public event RoutedEventHandler PostSearch
        {
            add { AddHandler(PostSearchEvent, value); }
            remove { RemoveHandler(PostSearchEvent, value); }
        }
        #endregion

        #region OnKeyDown
        private string PreviewSearchValue = "";
        protected override void OnKeyDown(KeyEventArgs e)
        {
            ccLblTextSearch ctr = ControlsHelper.FindParentccLblTextSearch(this);
            if (ctr != null)
            {
                if ((e.Key == Key.Return || e.Key == Key.Enter))
                {
                    if (this.Text == "" || this.Text == PreviewSearchValue)
                        return;
                    ctr.OnPreSearch();
                    if (ctr.RetValPreSearch)
                    {
                        bool Success = false;
                        if (ctr != null)
                        {
                            Success = ctr.Search(this.Text);
                        }
                        PreviewSearchValue = this.Text;
                        ctr.OnPostSearch();
                        if (!Success)
                            Wpf256.CustomControls.TaskDialog.Show("LA BUSQUEDA NO OBTUVO NINGUN RESULTADO");
                        else
                        {
                            // traslada el foco al proximo control
                            FocusNavigationDirection focusDirection = FocusNavigationDirection.Next;
                            TraversalRequest request = new TraversalRequest(focusDirection);
                            UIElement elementWithFocus = Keyboard.FocusedElement as UIElement;
                            if (elementWithFocus != null)
                                elementWithFocus.MoveFocus(request);
                            e.Handled = true;
                        }
                    }
                }
                else
                {
                    ctr.OnKeyDown(e.Key);
                }
            }
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            if (String.IsNullOrEmpty(this.Text))
            {
                PreviewSearchValue = "";
            }
        }
        #endregion
    }
    #endregion
}
