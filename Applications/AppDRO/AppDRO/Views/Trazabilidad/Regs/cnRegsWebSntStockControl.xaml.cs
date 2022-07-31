using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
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
    public partial class cnRegsWebSntStockControl : Wpf256.cnRegs
    {
        private EdlDRO.rgAnmatStockControl objReg;
        public cnRegsWebSntStockControl()
        {
            _oEntContext = new EdlDRO.rgAnmatStockControl();
            EdlDRO.rgAnmatStockControl def = new EdlDRO.rgAnmatStockControl();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            InitializeComponent();
            objReg = (EdlDRO.rgAnmatStockControl)_oEntContext;
        }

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
                Gtin.IsEnabled = true;
                EstadoID.IsEnabled = true;
                btnSearch.IsEnabled = true;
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
            try
            {
                dtgDetail.ItemsSource = "";
                pgbBegin(10);
                Gtin.IsEnabled = false;
                EstadoID.IsEnabled = false;
                btnSearch.IsEnabled = false;
                pgbUpdate(5);
                BrlDRO.brAnmatStockControl oBrl = new BrlDRO.brAnmatStockControl();
                oBrl.GetList(objReg, Wpf256.bcApplication._UserLog);
                dtgDetail.ItemsSource = objReg.Detail;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                pgbEnd();
                if (objReg.Detail.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVIERON DATOS");
            }
            catch (Exception exCmd)
            {
                pgbEnd();
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            if (objReg.Detail.Count == 0)
                RetVal = "NO SE OBTUVIERON DATOS";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(objReg.Detail.Count);
                //string XmlCols = Brl256.brHelper.SerializeObjectToXML(obj.Detail);
                //string XmlPath = "ArrayOfMedicamento/medicamento";
                //int ProcTypeID = 1;
                //ErrMsg = SntDRO.WsSNTHelper.UpdWebService(ProcTypeID, XmlPath, XmlCols, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
        }
    }
}
