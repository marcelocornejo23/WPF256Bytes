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
            def.PrnQty = 25;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegWorkOrderPrn)_oEntContext;
            dtgDetail.ItemsSource = objReg.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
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
                btnSearch.IsEnabled = true;
                dtgDetail.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            pgbBegin(10);
            EdlDRO.cmOrdSchedulingQueue obj = (EdlDRO.cmOrdSchedulingQueue)_oEntContext;
            pgbUpdate(5);
            BrlDRO.brOrdSchedulingDetail oBrl = new BrlDRO.brOrdSchedulingDetail();
            RetVal = oBrl.UpdData(obj, Wpf256.bcApplication._UserLog);
            oBrl.ErrorEvent += (s, ev) => Wpf256.CustomControls.TaskDialog.ShowEventHandler(ev.Message, ev.Ex);
            pgbEnd();
            return RetVal;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            CarrierID.IsEnabled = false;
            InvTypeID.IsEnabled = false;
            ScheduleID.IsEnabled = false;
            PrnNum.IsEnabled = false;
            PrnQty.IsEnabled = false;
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
            oBrl.GetWorkOrdersPrn(objReg,Wpf256.bcApplication._UserLog);
            if (objReg.Detail.Count == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ORDENES PENDIENTES");
                Init();
            }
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
