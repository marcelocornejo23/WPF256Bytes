using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Windows.Data;
using System.Collections;
using System.Windows.Controls.Primitives;
using System.Collections.Specialized;
using System.Windows.Input;
using System.Globalization;
using Wpf256;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Threading;

namespace Wpf256.CustomControls
{
    #region dgTemplateColumn
    public class dgTemplateColumn : DataGridTemplateColumn
    {
        protected override object PrepareCellForEdit(FrameworkElement editingElement, RoutedEventArgs editingEventArgs)
        {
            var contentPresenter = editingElement as ContentPresenter;
            foreach (TextBox txt in ControlsHelper.FindVisualChildren<TextBox>(editingElement))
            {
                txt.Focus();
                txt.SelectAll();
                break;
            }
            return null;
        }
    }
    #endregion

    #region dgTemplateCheckBox
    public class dgTemplateCheckBox : DataGridTemplateColumn
    {
        protected override object PrepareCellForEdit(FrameworkElement editingElement, RoutedEventArgs editingEventArgs)
        {
            var contentPresenter = editingElement as ContentPresenter;
            foreach (CheckBox chk in ControlsHelper.FindVisualChildren<CheckBox>(editingElement))
            {
                chk.Focus();
                chk.IsChecked = !chk.IsChecked;
                break;
            }
            return null;
        }
    }
    #endregion

    #region dgTextBox
    public class dgTextBox : TextBox
    {
        #region RaiseLostFocus
        public static readonly RoutedEvent RaiseLostFocusEvent = EventManager.RegisterRoutedEvent("RaiseLostFocus", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgTextBox));
        public event RoutedEventHandler RaiseLostFocus
        {
            add { AddHandler(RaiseLostFocusEvent, value); }
            remove { RemoveHandler(RaiseLostFocusEvent, value); }
        }
        public static readonly RoutedEvent RaisePreviewKeyDownEvent = EventManager.RegisterRoutedEvent("RaisePreviewKeyDown", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgTextBox));
        public event RoutedEventHandler RaisePreviewKeyDown
        {
            add { AddHandler(RaisePreviewKeyDownEvent, value); }
            remove { RemoveHandler(RaisePreviewKeyDownEvent, value); }
        }
        #endregion

        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public Key LastKey;
        public dgTextBox()
        {
            SizeChanged += OnSizeChanged;
            Loaded += OnLoaded;
            LostFocus += OnLostFocus;
            PreviewKeyDown += OnPreviewKeyDown;
        }

        #region OnPreviewKeyDown
        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            LastKey = e.Key;
            RaiseEvent(new RoutedEventArgs(RaisePreviewKeyDownEvent));
        }
        #endregion

        #region OnLostFocus
        private void OnLostFocus(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(RaiseLostFocusEvent));
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            KeyBindingsHelper.AddKeyBinding(this, new WriteTextBoxCommand());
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
                    this.Text = "";
                    break;
                    // LO TUVE QUE SACAR, PORQUE SI TENGO UN DATATEMPLATE CON UN TEXBOX DE ESTE TIPO
                    // AL DAR ENTER EN LA ULTIMA COLUMNA EL CURSOR PASA A LA PRIMER COLUMNA DE LA MISMA FILA
                    // NO CREA UN NUEVO REGISTRO NI PASA A LA OTRA FILA

                    // NO HACE FALTA PORQUE YA CONTROLA EL PASO AL PROXIMO CONTROL EL EVENTO 
                    // MOVEFOCUSNAVIGATION EN BCDATAGRID

                    //case Key.Enter:
                    //    // traslada el foco al proximo control
                    //    FocusNavigationDirection focusDirection = FocusNavigationDirection.Next;
                    //    TraversalRequest request = new TraversalRequest(focusDirection);
                    //    UIElement elementWithFocus = Keyboard.FocusedElement as UIElement;
                    //    if (elementWithFocus != null)
                    //        elementWithFocus.MoveFocus(request);
                    //    e.Handled = true;
                    //    break;
            }
        }
        #endregion
    }
    #endregion

    #region dgTextBoxInteger
    public class dgTextBoxInteger : dgTextBox
    {
        public dgTextBoxInteger()
        {
            PreviewTextInput += OnPreviewTextInput;
            KeyUp += OnKeyUp;
        }

        #region PreviewTextInput
        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = new Regex("[^0-9]+").IsMatch(e.Text);
        }
        #endregion

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            var uiElement = e.OriginalSource as UIElement;
            switch (e.Key)
            {
                case Key.Left:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous));
                    break;
                case Key.Right:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                    break;
                case Key.Up:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Up));
                    break;
                case Key.Down:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Down));
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region dgTextBoxDecimal
    public class dgTextBoxDecimal : dgTextBox
    {
        public dgTextBoxDecimal()
        {
            PreviewTextInput += OnPreviewTextInput;
            KeyUp += OnKeyUp;
            KeyDown += OnKeyDown;
        }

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

        #region PreviewTextInput
        private static readonly Regex _regex = new Regex("[^0-9.-]+");
        private static bool IsTextAllowed(string text)
        {
            return !_regex.IsMatch(text);
        }
        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!IsTextAllowed(e.Text))
                e.Handled = true;
        }
        #endregion

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            var uiElement = e.OriginalSource as UIElement;
            switch (e.Key)
            {
                case Key.Left:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous));
                    break;
                case Key.Right:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                    break;
                case Key.Up:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Up));
                    break;
                case Key.Down:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Down));
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region dgTextBoxNegative
    public class dgTextBoxNegative : dgTextBox
    {
        public dgTextBoxNegative()
        {
            PreviewTextInput += OnPreviewTextInput;
            KeyUp += OnKeyUp;
        }

        #region PreviewTextInput
        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            bool approvedDecimalPoint = false;
            if (e.Text == ".")
            {
                if (!((TextBox)sender).Text.Contains("."))
                    approvedDecimalPoint = true;
                ControlsHelper.SendKey(Key.Right);
            }
            if ((e.Text != "-" && !char.IsDigit(e.Text[0])) || approvedDecimalPoint)
            {
                e.Handled = true;
            }
        }
        #endregion

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            var uiElement = e.OriginalSource as UIElement;
            switch (e.Key)
            {
                case Key.Left:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous));
                    break;
                case Key.Right:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                    break;
                case Key.Up:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Up));
                    break;
                case Key.Down:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Down));
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region dgTextBoxDecNeg
    public class dgTextBoxDecNeg : TextBox
    {
        public dgTextBoxDecNeg()
        {
            PreviewTextInput += OnPreviewTextInput;
            KeyUp += OnKeyUp;
        }

        //public override void OnApplyTemplate()
        //{NO FUNCIONA DEJA EL TEXBOX SIN PODER EDITAR
        //    Binding newBinding = new Binding();
        //    Binding curBinding = BindingOperations.GetBinding(this, TextBox.TextProperty);
        //    newBinding.Delay = 1000;
        //    newBinding.Path = curBinding.Path;
        //    newBinding.Mode = curBinding.Mode;
        //    newBinding.StringFormat = curBinding.StringFormat;
        //    newBinding.UpdateSourceTrigger = curBinding.UpdateSourceTrigger;
        //    BindingOperations.SetBinding(this, TextBox.TextProperty, newBinding);
        //}

        #region PreviewTextInput
        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            bool approvedDecimalPoint = false;

            if (e.Text == ".")
            {
                if (!((TextBox)sender).Text.Contains("."))
                    approvedDecimalPoint = true;
                ControlsHelper.SendKey(Key.Right);
            }
            if (e.Text != "-" && !(char.IsDigit(e.Text, e.Text.Length - 1) || approvedDecimalPoint))
                e.Handled = true;
        }
        #endregion

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            var uiElement = e.OriginalSource as UIElement;
            switch (e.Key)
            {
                case Key.Left:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous));
                    break;
                case Key.Right:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                    break;
                case Key.Up:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Up));
                    break;
                case Key.Down:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Down));
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region dgTextBoxInteger
    public class dgTextBoxDecNegative : dgTextBox
    {
        public dgTextBoxDecNegative()
        {
            PreviewTextInput += OnPreviewTextInput;
            KeyUp += OnKeyUp;
        }

        #region PreviewTextInput
        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = new Regex("[^0-9.-]+").IsMatch(e.Text);
        }
        #endregion

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            var uiElement = e.OriginalSource as UIElement;
            switch (e.Key)
            {
                case Key.Left:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous));
                    break;
                case Key.Right:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                    break;
                case Key.Up:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Up));
                    break;
                case Key.Down:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Down));
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region dgDatePickerColumn
    public class dgDatePickerColumn : DataGridTemplateColumn
    {
        protected override object PrepareCellForEdit(FrameworkElement editingElement, RoutedEventArgs editingEventArgs)
        {
            var contentPresenter = editingElement as ContentPresenter;
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(editingElement))
            {
                txt.SelectAll();
                txt.Focus();
                break;
            }
            return null;
        }
    }
    #endregion

    #region dgDatePicker
    public class dgDatePicker : bcDatePicker
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public dgDatePicker()
        {
            BorderThickness = new Thickness(0, 0, 0, 0);
            SizeChanged += OnSizeChanged;
        }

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
            }
            catch (Exception oEx)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCTEXTBOX", oEx);
            }
        }
        #endregion
    }
    #endregion

    public class originaldgTextBoxDecimal : dgTextBox
    {
        public originaldgTextBoxDecimal()
        {
            PreviewTextInput += OnPreviewTextInput;
            KeyUp += OnKeyUp;
        }

        #region PreviewTextInput
        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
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

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            var uiElement = e.OriginalSource as UIElement;
            switch (e.Key)
            {
                case Key.Left:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous));
                    break;
                case Key.Right:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                    break;
                case Key.Up:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Up));
                    break;
                case Key.Down:
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Down));
                    break;
            }
        }
        #endregion
    }
}
