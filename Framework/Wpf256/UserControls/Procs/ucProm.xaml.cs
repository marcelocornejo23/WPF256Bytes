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
    public partial class ucProm : bcChildWindow
    {
        public string ProcessState = "";
        public string ProcessResult = "";
        public Edl256.cmBaseINPC _oEntContext;
        public bool btnInitEnabled = false;
        public ucProm()
        {
            Loaded += base.ucLoaded;
            Unloaded += base.ucUnLoaded;
            InitializeComponent();
        }

        #region btnCancel
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            foreach (cnProm cnp in ControlsHelper.FindVisualChildren<cnProm>(this))
            {
                cnp.Init();
                break;
            }
        }
        #endregion

        #region btnProcess
        private void btnProcess_Click(object sender, RoutedEventArgs e)
        {
            _oFiles.Clear();
            Edl256.cmProc obj = (Edl256.cmProc)DataContext;
            string ValidBegin = "";
            foreach (cnProm cnp in ControlsHelper.FindVisualChildren<cnProm>(this))
            {
                ValidBegin = cnp.ValidBeginProcess(obj.ProcID);
                break;
            }
            if (ValidBegin.Length != 0)
            {
                CustomControls.TaskDialog.ShowWarning("NO PUEDE INICIARSE ESTE PROCESO", ValidBegin);
            }
            else
            {
                if (CustomControls.TaskDialog.ShowNoYes("DESEA EJECUTAR ESE PROCESO") == MessageBoxResult.Yes)
                {
                    ProcID.Focus();
                    ProcID.IsEnabled = false;
                    SetContainerEnabled(false);
                    btnEnabled(false);
                    string RetVal = "";
                    try
                    {
                        dkpBtnProc.Visibility = Visibility.Collapsed;
                        //dkpProcRun.Visibility = Visibility.Visible;
                        //LblProcRun.Key = "P R O C E S A N D O";
                        //LblProcRun.Value = "";
                        foreach (cnProm cnp in ControlsHelper.FindVisualChildren<cnProm>(this))
                        {
                            cnp.Execute(obj.ProcID);
                            break;
                        }
                        UpdFilesAttachments(0);
                    }
                    catch (Exception exCmd)
                    {
                        RetVal = exCmd.Message;
                    }
                }
            }
        }
        #endregion

        #region btnContinue
        private void btnContinue_Click(object sender, RoutedEventArgs e)
        {
            foreach (cnProm cnp in ControlsHelper.FindVisualChildren<cnProm>(this))
            {
                cnp.Init();
                break;
            }
            ProcID.IsEnabled = true;
            SetContainerEnabled(true);
            btnEnabled(btnInitEnabled);
            dkpBtnProc.Visibility = Visibility.Visible;
            //dkpProcRun.Visibility = Visibility.Collapsed;
            dkpResult.Visibility = Visibility.Collapsed;
        }
        #endregion

        #region btnEnabled
        public void btnEnabled(bool Enabled)
        {
            btnCancel.IsEnabled = Enabled;
            btnProcess.IsEnabled = Enabled;
        }
        #endregion

        #region SetContainerEnabled
        private void SetContainerEnabled(bool ctrlsEnabled)
        {
            foreach (Wpf256.CustomControls.bcDataGrid ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.bcDataGrid>(dkpContainer))
            {
                ctrl.IsReadOnly = !ctrlsEnabled;
            }
            foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(dkpContainer))
            {
                ctrl.IsEnabled= ctrlsEnabled;
            }
        }
        #endregion
    }
}

