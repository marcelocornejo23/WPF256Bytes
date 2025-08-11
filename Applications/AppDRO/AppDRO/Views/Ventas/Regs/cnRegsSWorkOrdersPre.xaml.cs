using System;
using System.Collections.Generic;
using System.Data;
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

namespace AppDRO
{
    public partial class cnRegsSWorkOrdersPre : Wpf256.cnRegs
    {
        EdlDRO.Ventas.cmRegWorkOrderPre objReg;
        public cnRegsSWorkOrdersPre()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegWorkOrderPre();
            EdlDRO.Ventas.cmRegWorkOrderPre def = new EdlDRO.Ventas.cmRegWorkOrderPre();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegWorkOrderPre)_oEntContext;
            dtgOrders.ItemsSource = objReg.Orders;
            dtgDetail.ItemsSource = objReg.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgDetail.FormAction = Wpf256.Forms.Action.Insert;
            dtgDetail.IsReadOnlyChanged();
            objReg.UserID = Wpf256.bcApplication._oUserLog.UserID;
            objReg.UserLog = Wpf256.bcApplication._UserLog;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                btnSearch.IsEnabled = true;
                dtgDetail.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            btnSearch.IsEnabled = false;
            dtgDetail.IsEnabled = true;
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            BrlDRO.Ventas.brSWorkOrders oBrl = new BrlDRO.Ventas.brSWorkOrders();
            oBrl.ErrorEvent += (s, ev) => Wpf256.CustomControls.TaskDialog.ShowEventHandler(ev.Message, ev.Ex);
            oBrl.GetWorkOrdersPre(objReg, Wpf256.bcApplication._UserLog);
            if (objReg.Orders.Count == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ORDENES PENDIENTES");
                Init();
            }
            else
            {
                dtgDetail.IsEnabled = true;
                dtgDetail.SelectedIndex = 0;
                DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgDetail, 0, 0);
                if (FirstCell != null) FirstCell.Focus();
            }
        }
        #endregion

        #region dtgDetail
        private void dtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            string WorkNum = objReg.Detail[objReg.Detail.Count - 1].WorkNum.ToString();
            if (!String.IsNullOrEmpty(WorkNum))
            {
                bool IsFound = false;
                foreach (EdlDRO.Ventas.cmWorkOrderPre item in objReg.Orders)
                {
                    if (WorkNum == item.WorkNum)
                    {
                        if (item.QtyPre > 0)
                        {
                            dtgDetail.ValidErrorMsg = "ESTA ORDEN YA FUE LEIDA " + WorkNum;
                            break;
                        }
                        else
                        {
                            item.QtyPre = item.QtyPrn;
                            objReg.Detail[objReg.Detail.Count - 1].CustomerName = item.CustomerName;
                        }
                        IsFound = true;
                        break;
                    }
                }
                if (!IsFound)
                    dtgDetail.ValidErrorMsg = "ESTA ORDEN NO SE ENCUENTRA PENDIENTE " + WorkNum;
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            pgbBegin(10);
            List<EdlDRO.Ventas.enWorkOrder> oCollection = new List<EdlDRO.Ventas.enWorkOrder>();
            oCollection.AddRange(objReg.Detail.Where(x => x.WorkID > 0 & !String.IsNullOrEmpty(x.CustomerName)).
                Select(y => new EdlDRO.Ventas.enWorkOrder { WorkID = y.WorkID }).ToList());
            pgbUpdate(5);
            if (oCollection.Count > 0)
            {
                BrlDRO.Ventas.brSWorkOrders oBrl = new BrlDRO.Ventas.brSWorkOrders();
                RetVal = oBrl.UpdWorkOrdersPre(oCollection, objReg.UserLog);
                oBrl.ErrorEvent += (s, ev) => Wpf256.CustomControls.TaskDialog.ShowEventHandler(ev.Message, ev.Ex);
            }
            pgbEnd();
            return RetVal;
        }
        #endregion

        #region btnExit
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                chw.Close();
            }
        }
        #endregion

        public override void Debug()
        {

        }
    }
}
