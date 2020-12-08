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
        public cnRegsWebSntGln()
        {
            _oEntContext = new EdlDRO.rgAnmatAgentes();
            InitializeComponent();
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
        }

        #region Init
        public override void Init()
        {
            try
            {
                dtgDetail.ItemsSource = "";
                EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
                obj.SumQtyReg = 0;
                obj.Detail.Clear();
                dtgDetail.ItemsSource = obj.Detail;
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
                    pgbBegin(3);
                    dtgDetail.ItemsSource = "";
                    Gln.IsEnabled = false;
                    Cuit.IsEnabled = false;
                    Descripcion.IsEnabled = false;
                    ATypeID.IsEnabled = false;
                    ProvinciaID.IsEnabled = false;
                    LocalidadID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    pgbUpdate(1);
                    SntDRO.brWebService oBrl = new SntDRO.brWebService();
                    List<SntDRO.agente> Agentes = oBrl.GetAnmatAgentes(obj.Gln, obj.Cuit, Wpf256.bcApplication._UserLog);
                    if(Agentes.Count==1)
                    {
                        obj.Gln = Agentes[0].gln;
                        obj.Cuit = Agentes[0].cuit;
                        obj.LocalidadID = Edl256.Helper.ConvertToInt32(Agentes[0].id_localidad);
                        obj.ProvinciaID = Edl256.Helper.ConvertToInt32(Agentes[0].id_provincia);
                        obj.ATypeID = Edl256.Helper.ConvertToInt32(Agentes[0].id_tipo_agente);
                    }
                    pgbUpdate(2);
                    obj.Detail = SntDRO.WsSNTHelper.GetCatalogoElectronicoByGLN(obj.Gln, obj.Cuit, obj.Descripcion,
                        obj.ATypeID, obj.ProvinciaID, obj.LocalidadID, Wpf256.bcApplication._UserLog);
                    dtgDetail.ItemsSource = obj.Detail;
                    obj.SumQtyReg = obj.Detail.Count();
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    pgbEnd();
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

        public override void Debug()
        {
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
        }
    }
}
