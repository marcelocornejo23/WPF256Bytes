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
using System.Speech.Synthesis;

namespace Wpf256.CustomControls
{
    public class bcMaskedTextBox : bcTextBox
    {
        //public bcMaskedTextBox()
        //{
        //    BorderThickness = new Thickness(0, 0, 0, 0);
        //}

        #region MaskProperty
        /// <summary>
        /// Gets/Sets the desired mask
        /// </summary>
        public string Mask
        {
            get
            {
                if (_mprovider != null) return _mprovider.Mask;
                else return "";
            }
            set
            {
                _mprovider = new System.ComponentModel.MaskedTextProvider(value);
                this.Text = _mprovider.ToDisplayString();
            }
        }
        #endregion

        #region PrivateProperties
        private System.ComponentModel.MaskedTextProvider _mprovider = null;

        private bool PreviousInsertState = false;

        private bool _InsertIsON = false;
        private bool _stayInFocusUntilValid = true;

        /// <summary>
        /// Sets whether the focus should stay on the control until the contents are valid
        /// </summary>
        public bool StayInFocusUntilValid
        {
            get { return _stayInFocusUntilValid; }
            set { _stayInFocusUntilValid = value; }
        }

        private bool _NewTextIsOk = false;
        /// <summary>
        /// Defines whether the next entered input text is ok according to the mask
        /// </summary>
        public bool NewTextIsOk
        {
            get { return _NewTextIsOk; }
            set { _NewTextIsOk = value; }
        }

        private bool _ignoreSpace = true;
        /// <summary>
        /// Sets whether space should be ignored
        /// </summary>
        public bool IgnoreSpace
        {
            get { return _ignoreSpace; }
            set { _ignoreSpace = value; }
        }
        #endregion

        #region OnPreviewKeyDown
        /// <summary>
        /// Stops the effect of some common keys
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (this.SelectionLength > 1)
            {
                this.SelectionLength = 0;
                e.Handled = true;
            }
            if (e.Key == Key.Insert || e.Key == Key.Delete || e.Key == Key.Back || (e.Key == Key.Space && _ignoreSpace))
            {
                e.Handled = true;
            }
            base.OnPreviewKeyDown(e);

        }
        #endregion

        #region OnPreviewTextInput
        /// <summary>
        /// We check whether we are ok
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPreviewTextInput(System.Windows.Input.TextCompositionEventArgs e)
        {
            System.ComponentModel.MaskedTextResultHint hint;
            int TestPosition;

            if (e.Text.Length == 1)
                this._NewTextIsOk = _mprovider.VerifyChar(e.Text[0], this.CaretIndex, out hint);
            else
                this._NewTextIsOk = _mprovider.VerifyString(e.Text, out TestPosition, out hint);

            base.OnPreviewTextInput(e);

        }
        #endregion

        #region OnTextInput
        /// <summary>
        /// When text is received by the TextBox we check whether to accept it or not
        /// </summary>
        /// <param name="e"></param>
        protected override void OnTextInput(System.Windows.Input.TextCompositionEventArgs e)
        {
            string PreviousText = this.Text;
            if (NewTextIsOk)
            {
                base.OnTextInput(e);
                if (_mprovider.VerifyString(this.Text) == false) this.Text = PreviousText;
                while (!_mprovider.IsEditPosition(this.CaretIndex) && _mprovider.Length > this.CaretIndex) this.CaretIndex++;

            }
            else
                e.Handled = true;
        }
        #endregion

        #region OnGotFocus
        /// <summary>
        /// When the TextBox takes the focus we make sure that the Insert is set to Replace
        /// </summary>
        /// <param name="e"></param>
        protected override void OnGotFocus(RoutedEventArgs e)
        {
            base.OnGotFocus(e);
            ControlsHelper.SendKey(Key.Right);
            SelectionStart = 0;
            if (!_InsertIsON)
            {
                PressKey(Key.Insert);
                _InsertIsON = true;
            }
        }
        #endregion

        #region OnPreviewLostKeyboardFocus
        /// <summary>
        /// When the textbox looses the keyboard focus we may want to verify (based on the StayInFocusUntilValid) whether
        /// the control has a valid value (fully complete)
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPreviewLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
        {
            if (StayInFocusUntilValid)
            {
                _mprovider.Clear();
                _mprovider.Add(this.Text);
                if (!_mprovider.MaskFull) e.Handled = true;
            }

            base.OnPreviewLostKeyboardFocus(e);
        }
        #endregion

        #region OnLostFocus
        /// <summary>
        /// When the textbox looses its focus we need to return the Insert Key state to its previous state
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLostFocus(RoutedEventArgs e)
        {
            base.OnLostFocus(e);

            if (PreviousInsertState != System.Windows.Input.Keyboard.PrimaryDevice.IsKeyToggled(System.Windows.Input.Key.Insert))
                PressKey(Key.Insert);
        }
        #endregion

        #region PressKey
        /// <summary>
        /// Simulates pressing a key
        /// </summary>
        /// <param name="key">The key to be pressed</param>
        private void PressKey(Key key)
        {
            KeyEventArgs eInsertBack = new KeyEventArgs(Keyboard.PrimaryDevice,
                                                        Keyboard.PrimaryDevice.ActiveSource,
                                                        0, key);
            eInsertBack.RoutedEvent = KeyDownEvent;
            InputManager.Current.ProcessInput(eInsertBack);
        }
        #endregion
    }

    /// <summary>
    /// En este control se reemplaza el textbox de la clase base DatePicker
    /// por el control bcMaskedTextBox y de ese modo se puede establecer
    /// la mascara 00/00/00
    /// El evento SelectDateChanged actualiza el valor del textbox
    /// El evento txtKeyUp del textbox actualiza el valor del DatePicker
    /// </summary>
    public class bcDatePicker : System.Windows.Controls.DatePicker
    {
        public bool dtpDateNow = false;
        public bcDatePicker()
        {
            Loaded += OnLoaded;
            KeyUp += OnKeyUp;
            SelectedDateChanged += OnSelectDateChanged;
            CalendarOpened += OnCalendarOpened;
            MouseDoubleClick += OnMouseDoubleClick;
            
        }

        #region OnMouseDoubleClick
        private void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //primero se ejecuta el evento global mousedoubleclick donde text=""
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(this))
            {
                SelectedDate = new DateTime(2001, 01, 01);
                txt.Text = ((DateTime)SelectedDate).ToString("dd/MM/yy");
                break;
            }
        }
        #endregion

        #region OnCalendarOpened
        private void OnCalendarOpened(object sender, RoutedEventArgs e)
        {
            if (dtpDateNow & (SelectedDate == null ||
                ((DateTime)SelectedDate).ToString("dd/MM/yy") == "01/01/01"))
                SelectedDate = DateTime.Now;
            else
            {
                if (SelectedDate == null ||
                ((DateTime)SelectedDate).ToString("dd/MM/yy") == "01/01/01")
                    SelectedDate = DateTime.Now;
            }
        }
        #endregion

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(this))
            {
                string Value = txt.Text.ToString();
                if (!Value.Contains("_"))
                {
                    try
                    {
                        DateTime date = Convert.ToDateTime(Value);
                        SelectedDate = SelectedDate = date;
                    }
                    catch
                    {
                        if (txt.SelectionStart == 6)
                        {
                            CustomControls.TaskDialog.ShowWarning("LA FECHA INGRESADA ES INVALIDA");
                            SelectedDate = new DateTime(2001, 01, 01);
                            txt.Text = ((DateTime)SelectedDate).ToString("dd/MM/yy");
                        }
                    }
                }
                break;
            }
        }
        #endregion

        #region OnSelectDateChanged
        private void OnSelectDateChanged(object sender, SelectionChangedEventArgs e)
        {
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(this))
            {
                string displayvalue = "";
                if (SelectedDate != null)
                {
                    txt.Text = ((DateTime)SelectedDate).ToString("dd/MM/yy");
                    displayvalue = txt.Text;
                }
                ccLblBase ctr = ControlsHelper.FindParentccLblBase(this);
                if (ctr != null)
                {
                    ctr.DisplayValue = displayvalue;
                }
                break;
            }
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(this))
            {
                if (SelectedDate == null || ((DateTime)SelectedDate).ToString("dd/MM/yy") == "01/01/01")
                {
                    if (dtpDateNow)
                        SelectedDate = DateTime.Now;
                    else
                        SelectedDate = new DateTime(2001, 01, 01);
                }
                txt.Text = ((DateTime)SelectedDate).ToString("dd/MM/yy");
                break;
            }
        }
        #endregion
    }

    public class bcDateCalendar : System.Windows.Controls.Calendar
    {
        public bool dtpDateNow = false;
        public bcDateCalendar()
        {
            Loaded += OnLoaded;
            KeyUp += OnKeyUp;
            SelectedDatesChanged += OnSelectDatesChanged;
            MouseDoubleClick += OnMouseDoubleClick;

        }

        #region OnMouseDoubleClick
        private void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //primero se ejecuta el evento global mousedoubleclick donde text=""
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(this))
            {
                SelectedDate = new DateTime(2001, 01, 01);
                txt.Text = ((DateTime)SelectedDate).ToString("dd/MM/yy");
                break;
            }
        }
        #endregion

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(this))
            {
                string Value = txt.Text.ToString();
                if (!Value.Contains("_"))
                {
                    try
                    {
                        DateTime date = Convert.ToDateTime(Value);
                        SelectedDate = SelectedDate = date;
                    }
                    catch
                    {
                        if (txt.SelectionStart == 6)
                        {
                            CustomControls.TaskDialog.ShowWarning("LA FECHA INGRESADA ES INVALIDA");
                            SelectedDate = new DateTime(2001, 01, 01);
                            txt.Text = ((DateTime)SelectedDate).ToString("dd/MM/yy");
                        }
                    }
                }
                break;
            }
        }
        #endregion

        #region OnSelectDatesChanged
        private void OnSelectDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(this))
            {
                string displayvalue = "";
                if (SelectedDate != null)
                {
                    txt.Text = ((DateTime)SelectedDate).ToString("dd/MM/yy");
                    displayvalue = txt.Text;
                }
                ccLblBase ctr = ControlsHelper.FindParentccLblBase(this);
                if (ctr != null)
                {
                    ctr.DisplayValue = displayvalue;
                }
                break;
            }
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            foreach (bcMaskedTextBox txt in ControlsHelper.FindVisualChildren<bcMaskedTextBox>(this))
            {
                if (SelectedDate == null || ((DateTime)SelectedDate).ToString("dd/MM/yy") == "01/01/01")
                {
                    if (dtpDateNow)
                        SelectedDate = DateTime.Now;
                    else
                        SelectedDate = new DateTime(2001, 01, 01);
                }
                txt.Text = ((DateTime)SelectedDate).ToString("dd/MM/yy");
                break;
            }
        }
        #endregion
    }
}
