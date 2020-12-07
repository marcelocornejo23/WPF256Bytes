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
    public partial class cnRegsWebSntGln : Wpf256.cnRegs
    {

        List<SntDRO.dgTransmission> objTrans = new List<SntDRO.dgTransmission>();
        public cnRegsWebSntGln()
        {
            _oEntContext = new EdlDRO.rgAnmatAgentes();
            InitializeComponent();
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
        }

        #region Init
        public override void Init()
        {
            try
            {
                EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                Gln.IsEnabled = true;
                Cuit.IsEnabled = true;
                Descripcion.IsEnabled = true;
                ATypeID.IsEnabled = true;
                ProvinciaID.IsEnabled = true;
                LocalidadID.IsEnabled = true;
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
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
            if (string.IsNullOrEmpty(obj.Gln) & string.IsNullOrEmpty(obj.Cuit) &
                string.IsNullOrEmpty(obj.Descripcion) & obj.ProvinciaID == 0 & obj.LocalidadID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                try
                {
                    Gln.IsEnabled = false;
                    Cuit.IsEnabled = false;
                    Descripcion.IsEnabled = false;
                    ATypeID.IsEnabled = false;
                    ProvinciaID.IsEnabled = false;
                    LocalidadID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    obj.Detail = SntDRO.WsSNTHelper.GetCatalogoElectronicoByGLN(obj.Gln, obj.Cuit, obj.Descripcion,
                        obj.ATypeID, obj.ProvinciaID, obj.LocalidadID, Wpf256.bcApplication._UserLog);
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    if (obj.Detail.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVIERON DATOS");
                }
                catch (Exception exCmd)
                {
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
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
            if (obj.Detail.Count == 0)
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
                EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
                pgbBegin(obj.Detail.Count);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(obj.Detail);
                string XmlPath = "ArrayOfAgente/agente";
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
    }
}
