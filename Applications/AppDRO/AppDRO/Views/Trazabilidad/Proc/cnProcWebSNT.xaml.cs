using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnProcWebSNT : Wpf256.cnProm
    {
        public cnProcWebSNT()
        {
            EdlDRO.cmWebSNT def = new EdlDRO.cmWebSNT();
            Wpf256.InpcHelper.ResetProperties(def);
            _oEntContext = new EdlDRO.cmWebSNT();
            string[] Process = { "WEBSERVICE TRAZABILIDAD" };
            _oProcess = Process;
            InitializeComponent();
            EdlDRO.cmWebSNT obj = (EdlDRO.cmWebSNT)_oEntContext;
            dtgProcTypes.ItemsSource = obj.ProcTypes;
            dtgProcess.ItemsSource = obj.Process;
        }

        #region Init
        public override void Init()
        {
            base.Init();
            dtgProcTypes.IsEnabled = true;
        }
        #endregion

        #region MouseDoubleClick
        private void dtgProcTypes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (columnHeader.Content.ToString() == "PRO")
                {
                    EdlDRO.cmWebSNT obj = (EdlDRO.cmWebSNT)_oEntContext;
                    obj.ProcTypes.Update(x => x.Process = !x.Process);
                }
            }
        }
        #endregion

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            try
            {
                EdlDRO.cmWebSNT obj = (EdlDRO.cmWebSNT)_oEntContext;
                oProcRun.Clear();
                pgbBegin(obj.Process.Count());
                int Index = 0;
                foreach (EdlDRO.dgProcess item in obj.Process)
                {
                    //GenFile(obj, item);
                    string flag = String.IsNullOrEmpty(item.ErrorMsg) ? "green" : "red";
                    obj.Process.Where(x => x.ProcTypeID == item.ProcTypeID).Update(x => x.Flag = flag);
                    Index++;
                    Dispatcher.Invoke(() =>
                    {
                        dtgProcess.Items.Refresh();
                        dtgProcess.SelectedIndex = Index;
                        if (dtgProcess.SelectedItem != null)
                        {
                            dtgProcess.ScrollIntoView(dtgProcess.SelectedItem);
                        }
                        pgbUpdate(Index);
                    });
                    oProcRun.Add(new Edl256.edProcess { ErrorMsg = item.ErrorMsg });
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            finally
            {
                Dispatcher.Invoke(() =>
                {
                    dtgProcess.Items.Refresh();
                });
            }
            return RetVal;
        }
        #endregion
    }
}


