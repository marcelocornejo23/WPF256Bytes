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
    #region ccPasswordBox
    public class ccPasswordBox : ccCommon
    {
        protected void ctrlGotFocus(object sender, RoutedEventArgs e)
        {
            PasswordBox pas = GetTemplateChild("pas") as PasswordBox;
            pas.Focus();
        }

        public override void OnApplyTemplate()
        {
            GotFocus += ctrlGotFocus;
            PasswordBox pas = GetTemplateChild("pas") as PasswordBox;
            if (pas != null)
            {
                pas.PasswordChanged += new RoutedEventHandler(PasswordBox_PasswordChanged);
                pas.LostFocus += new RoutedEventHandler(PasswordBox_LostFocus);
                pas.MouseDoubleClick += new MouseButtonEventHandler(PasswordBox_MouseDoubleClick);
            }
            Button btn = GetTemplateChild("btn") as Button;
            if (btn != null)
            {
                btn.PreviewMouseDown += new MouseButtonEventHandler(imgShowHide_PreviewMouseDown);
                btn.PreviewMouseUp += new MouseButtonEventHandler(imgShowHide_PreviewMouseUp);
                btn.MouseLeave += new MouseEventHandler(imgShowHide_MouseLeave);
            }
            base.OnApplyTemplate();
        }

        private void imgShowHide_PreviewMouseDown(System.Object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ShowPassword();
        }

        private void imgShowHide_PreviewMouseUp(System.Object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            HidePassword();
        }

        private void imgShowHide_MouseLeave(System.Object sender, System.Windows.Input.MouseEventArgs e)
        {
            HidePassword();
        }

        private void ShowPassword()
        {
            Style style = this.FindResource("btnHidePass") as Style;
            Button btn = GetTemplateChild("btn") as Button;
            btn.Style = style;
            PasswordBox pas = GetTemplateChild("pas") as PasswordBox;
            TextBox txt = GetTemplateChild("txt") as TextBox;
            txt.Visibility = Visibility.Visible;
            pas.Visibility = Visibility.Hidden;
            txt.Text = pas.Password;
        }

        private void HidePassword()
        {
            Style style = this.FindResource("btnShowPass") as Style;
            Button btn = GetTemplateChild("btn") as Button;
            btn.Style = style;
            PasswordBox pas = GetTemplateChild("pas") as PasswordBox;
            TextBox txt = GetTemplateChild("txt") as TextBox;
            txt.Visibility = Visibility.Hidden;
            pas.Visibility = Visibility.Visible;
            pas.Focus();
        }

        private void PasswordBox_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            try
            {
                PasswordBox pas = GetTemplateChild("pas") as PasswordBox;
                if(pas!=null)
                {
                    pas.Password = "";
                }
            }
            catch (Exception ex)
            {
                string toto = ex.Message;
            }
        }
        private void PasswordBox_PasswordChanged(System.Object sender, System.Windows.RoutedEventArgs e)
        {
            Button btn = GetTemplateChild("btn") as Button;
            PasswordBox pas = GetTemplateChild("pas") as PasswordBox;
            if (pas.Password.Length > 0)
            {
                btn.Visibility = Visibility.Visible;
            }
            else
            {
                btn.Visibility = Visibility.Hidden;
            }
            Value = pas.Password.ToString();
        }
        private void PasswordBox_LostFocus(System.Object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                if (!String.IsNullOrWhiteSpace(Value.ToString()))
                {
                    UserControl uc = ControlsHelper.FindParentUserControl(this);
                    if (uc != null)
                    {
                        ucValidateUser us = (ucValidateUser)uc;
                        us.ValidUserPass();
                    }
                    else
                    {
                        ControlsHelper.SendKey(Key.Enter);
                    }
                }
            }
            catch { }
        }
    }
    #endregion

    #region PasswordBoxAssistant
    public static class PasswordBoxAssistant
    {
        public static readonly DependencyProperty BoundPassword =
            DependencyProperty.RegisterAttached("BoundPassword", typeof(string), typeof(PasswordBoxAssistant), new PropertyMetadata(string.Empty, OnBoundPasswordChanged));

        public static readonly DependencyProperty BindPassword = DependencyProperty.RegisterAttached(
            "BindPassword", typeof(bool), typeof(PasswordBoxAssistant), new PropertyMetadata(false, OnBindPasswordChanged));

        private static readonly DependencyProperty UpdatingPassword =
            DependencyProperty.RegisterAttached("UpdatingPassword", typeof(bool), typeof(PasswordBoxAssistant), new PropertyMetadata(false));

        private static void OnBoundPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PasswordBox box = d as PasswordBox;

            // only handle this event when the property is attached to a PasswordBox
            // and when the BindPassword attached property has been set to true
            if (d == null || !GetBindPassword(d))
            {
                return;
            }

            // avoid recursive updating by ignoring the box's changed event
            box.PasswordChanged -= HandlePasswordChanged;

            string newPassword = (string)e.NewValue;

            if (!GetUpdatingPassword(box))
            {
                box.Password = newPassword;
            }

            box.PasswordChanged += HandlePasswordChanged;
        }

        private static void OnBindPasswordChanged(DependencyObject dp, DependencyPropertyChangedEventArgs e)
        {
            // when the BindPassword attached property is set on a PasswordBox,
            // start listening to its PasswordChanged event

            PasswordBox box = dp as PasswordBox;

            if (box == null)
            {
                return;
            }

            bool wasBound = (bool)(e.OldValue);
            bool needToBind = (bool)(e.NewValue);

            if (wasBound)
            {
                box.PasswordChanged -= HandlePasswordChanged;
            }

            if (needToBind)
            {
                box.PasswordChanged += HandlePasswordChanged;
            }
        }

        private static void HandlePasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordBox box = sender as PasswordBox;

            // set a flag to indicate that we're updating the password
            SetUpdatingPassword(box, true);
            // push the new password into the BoundPassword property
            SetBoundPassword(box, box.Password);
            SetUpdatingPassword(box, false);
        }

        public static void SetBindPassword(DependencyObject dp, bool value)
        {
            dp.SetValue(BindPassword, value);
        }

        public static bool GetBindPassword(DependencyObject dp)
        {
            return (bool)dp.GetValue(BindPassword);
        }

        public static string GetBoundPassword(DependencyObject dp)
        {
            return (string)dp.GetValue(BoundPassword);
        }

        public static void SetBoundPassword(DependencyObject dp, string value)
        {
            dp.SetValue(BoundPassword, value);
        }

        private static bool GetUpdatingPassword(DependencyObject dp)
        {
            return (bool)dp.GetValue(UpdatingPassword);
        }

        private static void SetUpdatingPassword(DependencyObject dp, bool value)
        {
            dp.SetValue(UpdatingPassword, value);
        }
    }
    #endregion
}
