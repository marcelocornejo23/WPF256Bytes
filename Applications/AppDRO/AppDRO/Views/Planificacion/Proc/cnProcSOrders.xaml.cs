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
        EdlDRO.Planificacion.cmOrdProcess objPro;
        private bool _Process = false;
        public cnProcSOrders()
        {
            _oEntContext = new EdlDRO.Planificacion.cmOrdProcess();
            EdlDRO.Planificacion.cmOrdProcess def = new EdlDRO.Planificacion.cmOrdProcess();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DateIni = DateTime.ParseExact("20010101", "yyyyMMdd", null);
            def.DateEnd = DateTime.Now;
            def.DatePro = DateTime.Now;
            string[] Process = { "PROCESAR RESERVAS Y FACTURACION", "PROCESAR RESERVAS Y FACTURACION CON PRIORIDAD", 
                "PROCESAR SOLO RESERVAS", "PROCESA SOLO FACTURACION",
                "CANCELAR FACTURACION SIN PRIORIDAD", "CANCELAR FACTURACION TOTAL" ,
                "CANCELAR RESERVAS SIN PRIORIDAD", "CANCELAR RESERVAS TOTAL" };
            _oProcess = Process;
            InitializeComponent();
            objPro = (EdlDRO.Planificacion.cmOrdProcess)_oEntContext;
            dtgInvTypes.ItemsSource = objPro.OrdInvTypes;
            dtgCarriers.ItemsSource = objPro.OrdCarriers;
        }

        #region Init
        public override void Init()
        {
            base.Init();
            _Process = false;
            btnSearch.IsEnabled = true;
            btnSelect.IsEnabled = false;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BrlDRO.Planificacion.brOrdProcess oBrl = new BrlDRO.Planificacion.brOrdProcess();
                oBrl.GetOrdInvTypes(objPro, Wpf256.bcApplication._UserLog);
                oBrl.GetOrdCarriers(objPro, Wpf256.bcApplication._UserLog);
                if (objPro.OrdInvTypes.Count == 0 & objPro.OrdCarriers.Count == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN PEDIDOS PENDIENTES");
                }
                else
                {
                    btnSearch.IsEnabled = false;
                    btnSelect.IsEnabled = true;
                    ucParent.btnEnabled(true);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSelect
        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            _Process = _Process ? false : true;
            objPro.OrdInvTypes.Update(x => x.Process = _Process);
            objPro.OrdInvTypes.Update(x => x.ProCold = _Process);
            objPro.OrdCarriers.Update(x => x.Process = _Process);
            objPro.OrdCarriers.Update(x => x.ProCold = _Process);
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
                if (columnHeader.Content.ToString() == "P")
                {
                    objPro.OrdInvTypes.Update(x => x.Process = !x.Process);
                }
                else
                {
                    if (columnHeader.Content.ToString() == "F")
                    {
                        objPro.OrdInvTypes.Update(x => x.ProCold = !x.ProCold);
                    }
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
                if (columnHeader.Content.ToString() == "P")
                {
                    objPro.OrdCarriers.Update(x => x.Process = !x.Process);
                }
                else
                {
                    if (columnHeader.Content.ToString() == "F")
                    {
                        objPro.OrdCarriers.Update(x => x.ProCold = !x.ProCold);
                    }
                }
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess(int ProcID)
        {
            string RetVal = "";
            if (objPro.OrdInvTypes.Where(x => x.Process).Count() == 0 || objPro.OrdCarriers.Where(x => x.Process).Count() == 0)
                RetVal = "NO SE HAN SELECCIONADO PEDIDOS PARA PROCESAR";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process(int ProcID)
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                BrlDRO.Planificacion.brOrdProcess oBrl = new BrlDRO.Planificacion.brOrdProcess();
                pgbUpdate(5);
                oBrl.UpdOrdProcess(objPro, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion
    }
}


