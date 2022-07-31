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
    public partial class cnRegsWebSntGtin : Wpf256.cnRegs
    {
        private EdlDRO.rgAnmatMedicamentos objReg;
        public cnRegsWebSntGtin()
        {
            _oEntContext = new EdlDRO.rgAnmatMedicamentos();
            EdlDRO.rgAnmatMedicamentos def = new EdlDRO.rgAnmatMedicamentos();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            InitializeComponent();
            objReg = (EdlDRO.rgAnmatMedicamentos)_oEntContext;
        }

        #region Init
        public override void Init()
        {
            try
            {
                dtgDetail.ItemsSource = "";
                objReg.SumQtyReg = 0;
                objReg.Detail.Clear();
                dtgDetail.ItemsSource = objReg.Detail;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                Gtin.IsEnabled = true;
                Cuit.IsEnabled = true;
                Descripcion.IsEnabled = true;
                MonodrogaID.IsEnabled = true;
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
            if (string.IsNullOrEmpty(objReg.Gtin) & string.IsNullOrEmpty(objReg.Cuit) &
                string.IsNullOrEmpty(objReg.Descripcion) & objReg.MonodrogaID == 0)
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
                    Cuit.IsEnabled = false;
                    Descripcion.IsEnabled = false;
                    MonodrogaID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    pgbUpdate(5);
                    objReg.Detail = SntDRO.WsSNTHelper.GetCatalogoElectronicoByGTIN(objReg.Gtin, objReg.Cuit, objReg.Descripcion,
                        objReg.MonodrogaID, Wpf256.bcApplication._UserLog);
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
                string XmlPath = "ArrayOfMedicamento/medicamento";
                int ProcTypeID = 1;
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
            EdlDRO.rgAnmatMedicamentos obj = (EdlDRO.rgAnmatMedicamentos)_oEntContext;
        }
    }
}
