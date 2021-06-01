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
    public partial class cnProcSOrders : Wpf256.cnProm
    {
        public cnProcSOrders()
        {
            EdlERP.Contabilidad.cmAppFile def = new EdlERP.Contabilidad.cmAppFile();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DateIni = DateTime.Now;
            def.DateEnd = DateTime.Now;
            _oEntContext = new EdlERP.Contabilidad.cmAppFile();
            string[] Process = { "PROCESAR RESERVAS Y FACTURACION", "PROCESAR RESERVAS Y F.PRIORIDAD", 
                "PROCESAR SOLO RESERVAS", "PROCESA SOLO FACTURACION",
                "CANCELAR FACTURACION SIN PRIORIDAD", "CANCELAR FACTURACION TOTAL" ,
                "CANCELAR RESERVAS SIN PRIORIDAD", "CANCELAR RESERVAS TOTAL" };
            _oProcess = Process;
            InitializeComponent();
            Loaded += OnLoaded;
            //EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
            //dtgFileTypes.ItemsSource = obj.FileTypes;
            //dtgFiles.ItemsSource = obj.Files;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        #region Init
        public override void Init()
        {
            base.Init();
            //btnSearch.IsEnabled = true;
            //dtgFileTypes.IsEnabled = true;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;

            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region MouseDoubleClick
        private void dtgInvTypes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                    EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
                    obj.FileTypes.Update(x => x.Process = !x.Process);
                }
            }
        }
        private void dtgCarriers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                    EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
                    obj.FileTypes.Update(x => x.Process = !x.Process);
                }
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess(int ProcID)
        {
            string RetVal = "";
            //EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
            //if (obj.ShipmentFileSum.Where(x => x.Process).Count() == 0)
            //    RetVal = "NO SE HA SELECCIONADO NINGUN DESPACHO";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            try
            {
                EdlERP.Contabilidad.cmAppFile obj = (EdlERP.Contabilidad.cmAppFile)_oEntContext;
                //oProcRun.Clear();
                //pgbBegin(obj.Files.Count());
                //int Index = 0;
                //foreach (EdlERP.Contabilidad.dgFiles item in obj.Files)
                //{

                //    string flag = String.IsNullOrEmpty(item.ErrorMsg) ? "green" : "red";
                //    obj.Files.Where(x => x.FileName == item.FileName).Update(x => x.Flag = flag);
                //    Index++;
                //    Dispatcher.Invoke(() =>
                //    {
                //        dtgFiles.Items.Refresh();
                //        dtgFiles.SelectedIndex = Index;
                //        if (dtgFiles.SelectedItem != null)
                //        {
                //            dtgFiles.ScrollIntoView(dtgFiles.SelectedItem);
                //        }
                //        pgbUpdate(Index);
                //    });
                //    oProcRun.Add(new Edl256.edProcess { ErrorMsg = item.ErrorMsg });
                //}
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            finally
            {
                //Dispatcher.Invoke(() =>
                //{
                //    dtgFiles.Items.Refresh();
                //});
            }
            return RetVal;
        }
        #endregion
    }
}


