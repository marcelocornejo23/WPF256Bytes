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
    public partial class cnRegsSPrnWorkOrders : Wpf256.cnRegs
    {
        public cnRegsSPrnWorkOrders()
        {
            _oEntContext = new EdlDRO.cmOrdSchedulingQueue();
            EdlDRO.cmOrdSchedulingQueue def = new EdlDRO.cmOrdSchedulingQueue();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.cmOrdSchedulingQueue obj = (EdlDRO.cmOrdSchedulingQueue)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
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
                EdlDRO.cmOrdSchedulingQueue obj = (EdlDRO.cmOrdSchedulingQueue)_oEntContext;
                ScheduleID.IsEnabled = true;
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
            EdlDRO.cmOrdSchedulingQueue obj = (EdlDRO.cmOrdSchedulingQueue)_oEntContext;
            ScheduleID.IsEnabled = false;
            btnSearch.IsEnabled = false;
            dtgDetail.IsEnabled = true;
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            BrlDRO.brOrdSchedulingDetail oBrl = new BrlDRO.brOrdSchedulingDetail();
            oBrl.ErrorEvent += (s, ev) => Wpf256.CustomControls.TaskDialog.ShowEventHandler(ev.Message, ev.Ex);
            oBrl.GetData(obj.Detail,obj.ScheduleID,Wpf256.bcApplication._UserLog);
            if (obj.Detail.Count == 0)
                Init();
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

        #region ScheduleID
        private void ScheduleID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmOrdSchedulingQueue obj = (EdlDRO.cmOrdSchedulingQueue)_oEntContext;
            if (obj.ScheduleID == 0)
            {
                obj.DMon = null;
                obj.DTue = null;
                obj.DWed = null;
                obj.DThu = null;
                obj.DFri = null;
                obj.DSat = null;
                obj.HourIni = "";
                obj.HourEnd = "";
            }
            else
            {
                obj.DMon = ScheduleID.oEntity.DMon;
                obj.DTue = ScheduleID.oEntity.DTue;
                obj.DWed = ScheduleID.oEntity.DWed;
                obj.DThu = ScheduleID.oEntity.DThu;
                obj.DFri = ScheduleID.oEntity.DFri;
                obj.DSat = ScheduleID.oEntity.DSat;
                obj.HourIni = ScheduleID.oEntity.HourIni;
                obj.HourEnd = ScheduleID.oEntity.HourEnd;
            }
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.cmOrdSchedulingQueue obj = (EdlDRO.cmOrdSchedulingQueue)_oEntContext;
        }
    }
}
