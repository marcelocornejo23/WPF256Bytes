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
    public partial class cnRegsSWorkOrdersPrn : Wpf256.cnRegs
    {
        EdlDRO.Ventas.cmRegWorkOrderPrn objReg;
        public cnRegsSWorkOrdersPrn()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegWorkOrderPrn();
            EdlDRO.Ventas.cmRegWorkOrderPrn def = new EdlDRO.Ventas.cmRegWorkOrderPrn();
            Edl256.InpcHelper.ResetProperties(def);
            def.PrnQty = 20;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegWorkOrderPrn)_oEntContext;
            dtgDetail.ItemsSource = objReg.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.SetPrinter(true);
            }
            dtgDetail._Action = Wpf256.Forms.Action.Insert;
            dtgDetail.IsReadOnlyChanged();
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
                CarrierID.IsEnabled = true;
                InvTypeID.IsEnabled = true;
                ScheduleID.IsEnabled = true;
                PrnNum.IsEnabled = true;
                PrnQty.IsEnabled = true;
                PrinterDoc.IsEnabled = false;
                btnSearch.IsEnabled = true;
                btnPrn0.IsEnabled = true;
                btnPrn1.IsEnabled = true;
                btnPrn2.IsEnabled = true;
                btnPrn3.IsEnabled = true;
                btnPrn4.IsEnabled = true;
                btnPrn5.IsEnabled = true;
                btnPrn6.IsEnabled = true;
                btnPrn7.IsEnabled = true;
                btnPrn8.IsEnabled = true;
                btnPrn9.IsEnabled = true;
                dtgDetail.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnPrn0_Click(object sender, RoutedEventArgs e)
        {
            Search(0);
        }
        private void btnPrn1_Click(object sender, RoutedEventArgs e)
        {
            Search(1);
        }
        private void btnPrn2_Click(object sender, RoutedEventArgs e)
        {
            Search(2);
        }
        private void btnPrn3_Click(object sender, RoutedEventArgs e)
        {
            Search(3);
        }
        private void btnPrn4_Click(object sender, RoutedEventArgs e)
        {
            Search(4);
        }
        private void btnPrn5_Click(object sender, RoutedEventArgs e)
        {
            Search(5);
        }
        private void btnPrn6_Click(object sender, RoutedEventArgs e)
        {
            Search(6);
        }
        private void btnPrn7_Click(object sender, RoutedEventArgs e)
        {
            Search(7);
        }
        private void btnPrn8_Click(object sender, RoutedEventArgs e)
        {
            Search(8);
        }
        private void btnPrn9_Click(object sender, RoutedEventArgs e)
        {
            Search(9);
        }
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            Search(objReg.PrnNum);
        }
        private void Search(int prnnum)
        {
            PrinterDoc.UpdList(MenuID, PrinterDoc.cboParameter);
            PrinterDoc.IsEnabled = true;
            objReg.PrnNum = prnnum;
            CarrierID.IsEnabled = false;
            InvTypeID.IsEnabled = false;
            ScheduleID.IsEnabled = false;
            PrnNum.IsEnabled = false;
            PrnQty.IsEnabled = false;
            btnSearch.IsEnabled = false;
            btnPrn0.IsEnabled = false;
            btnPrn1.IsEnabled = false;
            btnPrn2.IsEnabled = false;
            btnPrn3.IsEnabled = false;
            btnPrn4.IsEnabled = false;
            btnPrn5.IsEnabled = false;
            btnPrn6.IsEnabled = false;
            btnPrn7.IsEnabled = false;
            btnPrn8.IsEnabled = false;
            btnPrn9.IsEnabled = false;
            dtgDetail.IsEnabled = true;
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            BrlDRO.Ventas.brSWorkOrders oBrl = new BrlDRO.Ventas.brSWorkOrders();
            oBrl.ErrorEvent += (s, ev) => Wpf256.CustomControls.TaskDialog.ShowEventHandler(ev.Message, ev.Ex);
            oBrl.GetWorkOrdersPrn(objReg, Wpf256.bcApplication._UserLog);
            if (objReg.Detail.Count == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ORDENES PENDIENTES");
                Init();
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            pgbBegin(10);
            List<EdlDRO.Ventas.enWorkOrder> oCollection = new List<EdlDRO.Ventas.enWorkOrder>();
            oCollection.AddRange(objReg.Detail.Where(x => x.PrnNum == 0).
                Select(y => new EdlDRO.Ventas.enWorkOrder { WorkID = y.WorkID }).ToList());
            pgbUpdate(5);
            if (oCollection.Count > 0)
            {
                BrlDRO.Ventas.brSWorkOrders oBrl = new BrlDRO.Ventas.brSWorkOrders();
                RetVal = oBrl.UpdWorkOrdersPrn(oCollection, Wpf256.bcApplication._UserLog);
                oBrl.ErrorEvent += (s, ev) => Wpf256.CustomControls.TaskDialog.ShowEventHandler(ev.Message, ev.Ex);
                int prnnum = Convert.ToInt32(RetVal);
                objReg.Detail.Where(x => x.PrnNum == 0).Update(x => x.PrnNum = prnnum);
                objReg.Detail.Where(x => x.PrnNum == prnnum).Update(x => x.PrnDate = DateTime.Now);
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

        #region PrintDoc
        public override void PrintDoc()
        {
            try
            {
                Reports.Ventas.dsWorkOrders.dtComprobanteDataTable dtc = new Reports.Ventas.dsWorkOrders.dtComprobanteDataTable();
                var SortedListC = objReg.Detail.OrderBy(x => x.WorkID);
                foreach (EdlDRO.Ventas.dgWorkOrderPrn item in SortedListC)
                {
                    dtc.AdddtComprobanteRow(item.WorkID, item.PrnNum, item.PrnDate,
                        item.InvTypeID, item.InvTypeName, item.StockName,
                        item.CustomerID, item.CustomerName, item.AgentName,
                        item.AgentProvCode, item.AgentCityName, item.CarrierName);
                }

                Reports.Ventas.dsWorkOrders.dtProductoDataTable dtp = new Reports.Ventas.dsWorkOrders.dtProductoDataTable();
                var SortedListP = objReg.Products.OrderByDescending(x => x.Cold).ThenBy(x => x.Location)
                    .ThenBy(x => x.ProductName).ThenBy(x => x.Detail)
                    .ThenBy(x => x.ProductID).ThenBy(x => x.ExpDate);
                foreach (EdlDRO.Ventas.enWorkOrderPrn item in SortedListP)
                {
                    dtp.AdddtProductoRow(item.WorkID, item.Location, item.ProductID,
                        item.ProductName, item.Detail, item.LaboratoryName,
                        item.Cold ? "(F)" : "", item.ExpDate, item.Quantity);
                }

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtc);
                dsSource.Tables.Add(dtp);
                PrintReport(new Reports.Ventas.rpWorkOrders(), dsSource, objReg.PrinterDoc, 1);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("ERROR EN EL PROCESO DE IMPRESION", ex);
            }
        }
        #endregion

        public override void Debug()
        {

        }
    }
}
