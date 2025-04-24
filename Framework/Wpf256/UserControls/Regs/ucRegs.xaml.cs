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
using System.Speech.Synthesis;

namespace Wpf256
{
    public partial class ucRegs : bcChildWindow
    {
        public ucRegs()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            InitializeComponent();
        }

        #region UnLoaded
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
            {
                cnp.Cancel();
                break;
            }
            --bcApplication._OpenForms;
        }
        #endregion

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.ucLoaded(sender, e);
            SetButtons();
            Init();
        }
        public void SetButtons()
        {
            if (_oPermission != null && !_oPermission.IsEnabledI)
            {
                btnProcess.Visibility = Visibility.Collapsed;
                btnCancel.Content = "FINALIZAR";
                btnCancel.ToolTip = "FINALIZAR";
            }
            pgbProcess.Width = this.ActualWidth - (btnCancel.Content.ToString() == "FINALIZAR" ? 110 : 180);
            pgbProcess.OriginalWidth = pgbProcess.Width;
        }
        #endregion

        #region Init
        public void Init()
        {
            btnCancel.Content = "CANCELAR";
            btnCancel.ToolTip = "Cancelar";
            dkpContainer.IsEnabled = true;
            btnEnabled(false, false);
            foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
            {
                if (cnp._oEntContext != null)
                {
                    if (cnp._oDefContext != null)
                        Edl256.InpcHelper.CopyObject(cnp._oDefContext, cnp._oEntContext);
                    else
                        Edl256.InpcHelper.ResetProperties(cnp._oEntContext);
                }
                break;
            }
        }
        #endregion

        #region btnCancel
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (btnCancel.Content.ToString() == "FINALIZAR")
            {
                foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
                {
                    cnp.Cancel();
                    break;
                }
                Init();
                foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
                {
                    cnp.Init();
                    break;
                }
            }
            else
            {
                if (CustomControls.TaskDialog.ShowNoYes("DESEA CANCELAR ESTE PROCESO") == MessageBoxResult.Yes)
                {
                    foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
                    {
                        cnp.Cancel();
                        break;
                    }
                    Init();
                    foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
                    {
                        cnp.Init();
                        break;
                    }
                }
            }
        }
        #endregion

        #region btnProcess
        private void btnProcess_Click(object sender, RoutedEventArgs e)
        {
            bool IsValid = true;
            string ValidRequired = "";
            string ValidBegin = "";
            string ValidAlert = "";
            foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
            {
                ValidRequired = cnp.ValidRequired();
                if (ValidRequired == "")
                    ValidBegin = cnp.ValidBeginProcess();
                break;
            }
            if (ValidRequired.Length != 0 || ValidBegin.Length != 0)
            {
                IsValid = false;
                if (ValidRequired.Length != 0)
                    CustomControls.TaskDialog.ShowWarning("DEBEN COMPLETARSE LOS SIGUIENTES DATOS", ValidRequired);
                else
                {
                    if (ValidBegin.Substring(0, 1) == "*")
                    {
                        IsValid = true;
                        ValidAlert = ValidBegin.Substring(1, ValidBegin.Length - 1);
                    }
                    else
                        CustomControls.TaskDialog.ShowWarning("NO PUEDE INICIARSE ESTE PROCESO", ValidBegin);
                }
            }
            if (IsValid)
            {
                if (String.IsNullOrEmpty(ValidAlert))
                {
                    if (CustomControls.TaskDialog.ShowNoYes("DESEA EJECUTAR ESE PROCESO") == MessageBoxResult.Yes)
                    {
                        string RetVal = "";
                        try
                        {
                            foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
                            {
                                cnp.Execute();
                                break;
                            }
                        }
                        catch (Exception exCmd)
                        {
                            RetVal = exCmd.Message;
                        }
                        btnEnabled(false, false);
                    }
                }
                else
                {
                    if (CustomControls.TaskDialog.ShowWarningNoYes(ValidAlert, "DESEA EJECUTAR ESE PROCESO") == MessageBoxResult.Yes)
                    {
                        string RetVal = "";
                        try
                        {
                            foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(this))
                            {
                                cnp.Execute();
                                break;
                            }
                        }
                        catch (Exception exCmd)
                        {
                            RetVal = exCmd.Message;
                        }
                        btnEnabled(false, false);
                    }
                }
            }
        }
        #endregion

        #region btnEnabled
        public void btnEnabled(bool canEnabled, bool proEnabled, string ErrMsg = "")
        {
            btnCancel.IsEnabled = canEnabled;
            btnProcess.IsEnabled = proEnabled;
            if (canEnabled & !proEnabled)
            {
                btnCancel.Content = "FINALIZAR";
                btnCancel.ToolTip = "Finalizar";
            }
        }
        #endregion
    }
}

