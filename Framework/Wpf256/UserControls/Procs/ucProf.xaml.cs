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
    public partial class ucProf : bcChildWindow
    {
        public string ProcessState = "";
        public string ProcessResult = "";
        public ucProf()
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
                pgbProcess.Begin(3);
                pgbProcess.Update(2);
                Edl256.cmProc obj = (Edl256.cmProc)DataContext;
                string ValidBegin = "";
                foreach (cnProf cnp in ControlsHelper.FindVisualChildren<cnProf>(this))
                {
                    ValidBegin=cnp.ValidBeginProcess(obj.ProcID);
                    break;
                }
                pgbProcess.End();
                if (ValidBegin.Length != 0)
                {
                    CustomControls.TaskDialog.ShowWarning("NO PUEDE INICIARSE ESTE PROCESO", ValidBegin);
                }
                else
                {
                    ProcID.Focus();
                    ProcID.IsEnabled = false;
                    dkpContainer.IsEnabled = false;
                    btnClose.IsEnabled = false;
                    btnProcess.IsEnabled = false;
                    string RetVal = "";
                    try
                    {
                        dkpProgress.Visibility = Visibility.Visible;
                        //LblProcRun.Key = "P R O C E S A N D O";
                        //LblProcRun.Value = "";
                        foreach (cnProf cnp in ControlsHelper.FindVisualChildren<cnProf>(this))
                        {
                            cnp.Execute(obj.ProcID);
                            break;
                        }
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
            ProcID.IsEnabled = true;
            dkpContainer.IsEnabled = true;
            btnClose.IsEnabled = true;
            btnProcess.IsEnabled = true;
            dtgProcRun.ItemsSource = "";
            dkpProgress.Visibility = Visibility.Collapsed;
            dkpResult.Visibility = Visibility.Collapsed;
        }
        #endregion

        #region dtgSelectionChanged
        private void dtgProcRun_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int Index = dtgProcRun.SelectedIndex;
            if (Index > -1)
            {
                LblProcRun.Value = DataGridHelper.GetDataGridTextColumn(dtgProcRun, Index, 3);
            }
        }
        #endregion 
    }
}

