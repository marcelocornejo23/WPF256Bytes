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
    public partial class ucProc : bcChildWindow
    {
        public string ProcessState = "";
        public string ProcessResult = "";
        public Edl256.cmBaseINPC _oEntContext;
        public ucProc()
        {
            Loaded += base.ucLoaded;
            Unloaded += base.ucUnLoaded;
            InitializeComponent();
        }

        #region btnClose
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        #endregion

        #region btnProcess
        private void btnProcess_Click(object sender, RoutedEventArgs e)
        {
            _oFiles.Clear();
            if (CustomControls.TaskDialog.ShowNoYes("DESEA EJECUTAR ESE PROCESO") == MessageBoxResult.Yes)
            {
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
                    ProcID.Focus();
                    dkpContainer.IsEnabled = false;
                    ProcID.IsEnabled = false;
                    btnClose.IsEnabled = false;
                    btnProcess.IsEnabled = false;
                    string RetVal = "";
                    pgbProcess.Begin(5);
                    try
                    {
                        pgbProcess.Update(2);
                        foreach (cnProc cnp in ControlsHelper.FindVisualChildren<cnProc>(this))
                        {
                            int proc = 0;
                            if (ProcID.Value != null)
                                proc = (int)ProcID.Value;
                            cnp.Execute(proc);
                            break;
                        }
                        UpdFilesAttachments(0);
                        pgbProcess.Update(4);
                    }
                    catch (Exception exCmd)
                    {
                        RetVal = exCmd.Message;
                    }
                    finally
                    {
                        pgbProcess.End();
                    }
                }
            }
        }
        #endregion

        #region btnContinue
        private void btnContinue_Click(object sender, RoutedEventArgs e)
        {
            ProcID.IsEnabled = true;
            dkpContainer.IsEnabled = true;
            btnClose.IsEnabled = true;
            btnProcess.IsEnabled = true;
            dkpResult.Visibility = Visibility.Collapsed;
        }
        #endregion
    }
}

