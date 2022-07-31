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
    public partial class cnRegsWebSntStock : Wpf256.cnRegs
    {
        private EdlDRO.rgAnmatStock objReg;
        public cnRegsWebSntStock()
        {
            _oEntContext = new EdlDRO.rgAnmatStock();
            EdlDRO.rgAnmatStock def = new EdlDRO.rgAnmatStock();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            InitializeComponent();
            objReg = (EdlDRO.rgAnmatStock)_oEntContext;
        }

        #region Init
        public override void Init()
        {
            try
            {
                dtgDetail.ItemsSource = "";
                objReg.Detail.Clear();
                dtgDetail.ItemsSource = objReg.Detail;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                Gtin.IsEnabled = true;
                NombreMedicamento.IsEnabled = true;
                PresentacionMedicamento.IsEnabled = true;
                Gln.IsEnabled = true;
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
            if (string.IsNullOrEmpty(objReg.Gtin) & string.IsNullOrEmpty(objReg.Gln) &
                string.IsNullOrEmpty(objReg.NombreMedicamento) &
                string.IsNullOrEmpty(objReg.PresentacionMedicamento) & 
                objReg.CantidadMedicamento == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                try
                {
                    pgbBegin(10);
                    dtgDetail.ItemsSource = "";
                    Gtin.IsEnabled = false;
                    NombreMedicamento.IsEnabled = false;
                    PresentacionMedicamento.IsEnabled = false;
                    Gln.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    pgbUpdate(5);
                    objReg.Detail = SntDRO.WsSNTHelper.GetConsultaStock(objReg.Gtin, objReg.Gln, 
                        objReg.NombreMedicamento, objReg.PresentacionMedicamento, 
                        objReg.CantidadMedicamento, Wpf256.bcApplication._UserLog);
                    dtgDetail.ItemsSource = objReg.Detail;
                    objReg.SumQtyReg = objReg.Detail.Count();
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
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(objReg.Detail);
                string XmlPath = "ArrayOfStock/stock";
                int ProcTypeID = 2;
                ErrMsg = SntDRO.WsSNTHelper.UpdWebService(ProcTypeID, XmlPath, XmlCols, Wpf256.bcApplication._UserLog);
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
