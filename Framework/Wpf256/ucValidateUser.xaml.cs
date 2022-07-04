using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256
{
    public partial class ucValidateUser : UserControl
    {
        #region Properties
        public static DependencyProperty IsWinLogonProperty =
            DependencyProperty.Register("IsWinLogon", typeof(bool), typeof(UserControl), new UIPropertyMetadata(true));
        public bool IsWinLogon
        {
            get { return (bool)base.GetValue(IsWinLogonProperty); }
            set { SetValue(IsWinLogonProperty, value); }
        }
        public static DependencyProperty IsWinCancelProperty =
            DependencyProperty.Register("IsWinCancel", typeof(bool), typeof(UserControl), new UIPropertyMetadata(false));
        public bool IsWinCancel
        {
            get { return (bool)base.GetValue(IsWinCancelProperty); }
            set { SetValue(IsWinCancelProperty, value); }
        }
        #endregion
        public ucValidateUser()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;

            InitializeComponent();
        }

        #region OnLoaded
        public void OnLoaded(object sender, RoutedEventArgs e)
        {
            bcApplication._ShowLogin = true;
            NotifyCapsLock();
            var win = Window.GetWindow(this);
            win.KeyDown += HandleKeyPress;
            var txtDomain = (Wpf256.CustomControls.ccLblTextBox)FindName("domain");
            if (txtDomain != null)
                txtDomain.Value = Environment.UserDomainName.ToUpper();
            var txtDomainmsg = (Wpf256.CustomControls.ccLblTextBox)FindName("domainmsg");
            if (txtDomainmsg != null)
                txtDomainmsg.Value = Environment.UserDomainName.ToUpper();
            var txtUserName = (Wpf256.CustomControls.ccLblTextBox)FindName("username");
            if(!IsWinLogon)
            {
                txtDomainmsg.Visibility = IsWinCancel ? Visibility.Visible : Visibility.Visible;
                txtDomain.Visibility = IsWinCancel ? Visibility.Visible : Visibility.Collapsed;
                btnCancel.Visibility = IsWinCancel ? Visibility.Visible : Visibility.Collapsed;
                btnLogin.ToolTip = IsWinCancel ? "Aprobar" : "Ingresar";
                btnCancel.ToolTip = IsWinCancel ? "Volver" : "Salir";
            }
            else
            {
                txtDomainmsg.Visibility = Visibility.Collapsed;
                txtDomain.Visibility = Visibility.Visible;
                btnCancel.Visibility = Visibility.Visible;
            }
            if (txtUserName != null)
            {
                if (bcApplication._UserLog.Length > 0)
                    txtUserName.Value = bcApplication._UserLog;
                else
                    txtUserName.Value = bcApplication.GetEnviromentUser();
                if (IsWinLogon)
                {
                    if (bcApplication._UserLog == txtUserName.Value.ToString())
                        txtUserName.IsEnabled = false;
                }
                var txtPassword = (Wpf256.CustomControls.ccPasswordBox)FindName("Password");
                txtPassword.Value = "";
                txtPassword.Focus();
            }
        }
        #endregion

        #region OnUnLoaded
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            bcApplication._ShowLogin = false;
        }
        #endregion

        #region btnCancel
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ValidCancel();
        }
        #endregion

        #region btnLogin
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            ValidUserPass();
        }
        #endregion

        #region PasswordBox
        public virtual void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
                ValidUserPass();
        }
        #endregion

        #region NotifyCapsLock
        private void NotifyCapsLock()
        {
            var lbl = (TextBlock)FindName("lblCapsLock");
            if (Console.CapsLock)
            {
                lbl.Text = "EL BLOQUEO DE MAYUSCULAS ESTA ACTIVADO";
                Style style = this.FindResource("LoginCapsLockOn") as Style;
                lbl.Style = style;
            }
            else
            {
                lbl.Text = IsWinLogon ? "Ingrese sus Credenciales de Windows para Acceder a la Aplicacion" :
                    "Ingrese sus Credenciales de Windows para Desbloquear este Mensaje";
                Style style = this.FindResource("LoginCapsLockOff") as Style;
                lbl.Style = style;
            }
        }
        #endregion

        #region HandleKeyPress
        private void HandleKeyPress(object sender, KeyEventArgs e)
        {
            NotifyCapsLock();
        }
        #endregion

        #region ValidCancel
        public void ValidCancel()
        {
            var win = Window.GetWindow(this);
            if (IsWinCancel)
            {
                win.DialogResult = false;
            }
            else
            {
                if (bcApplication._OpenForms > 0)
                {
                    string openforms = "Existe un Formulario Abierto";
                    if (bcApplication._OpenForms > 1)
                        openforms = "Existen " + bcApplication._OpenForms.ToString() + " Formularios Abiertos";
                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes(openforms, "Esta Seguro que Desea Abandonar la Aplicacion") == MessageBoxResult.Yes)
                    {
                        win.DialogResult = false;
                    }
                }
                else
                {
                    win.DialogResult = false;
                }
            }
        }
        #endregion

        #region ValidUserPass
        public void ValidUserPass()
        {
            var win = Window.GetWindow(this);
            var txtDomain = (Wpf256.CustomControls.ccLblTextBox)FindName("domain");
            var txtUserName = (Wpf256.CustomControls.ccLblTextBox)FindName("username");
            var txtPassword = (Wpf256.CustomControls.ccPasswordBox)FindName("Password");
            ADHelper ad = new ADHelper();
            if (!bcApplication.DebugTesting)
            {
                if (ad.AuthenticateUser(txtDomain.Value.ToString(),
                      txtUserName.Value.ToString(), txtPassword.Value.ToString()))
                {
                    bcApplication._UserLog = txtUserName.Value.ToString().Trim().ToUpper();
                    win.DialogResult = true;
                }
                else
                {
                    txtPassword.Value = "";
                    txtPassword.Focus();
                }
            }
            else
            {
                bcApplication._UserLog = txtUserName.Value.ToString().Trim().ToUpper();
                try
                {
                    win.DialogResult = true;
                }
                catch { }
            }
        }
        #endregion
    }
}
