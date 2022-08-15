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
        private EdlDRO.rgAnmatAgentes objReg;
        public cnRegsWebSntGln()
        {
            _oEntContext = new EdlDRO.rgAnmatAgentes();
            EdlDRO.rgAnmatAgentes def = new EdlDRO.rgAnmatAgentes();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            InitializeComponent();
            objReg = (EdlDRO.rgAnmatAgentes)_oEntContext;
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
            bool Search = true;
            if (string.IsNullOrEmpty(objReg.Gln) & string.IsNullOrEmpty(objReg.Cuit) & objReg.ATypeID == 0 &
                string.IsNullOrEmpty(objReg.Descripcion) & objReg.ProvinciaID == 0 & objReg.LocalidadID == 0)
            {
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA ACTUALIZAR TODO EL CATALOGO") == MessageBoxResult.No)
                    Search = false;
            }
            if(Search)
            {
                try
                {
                    pgbBegin(10);
                    dtgDetail.ItemsSource = "";
                    Gln.IsEnabled = false;
                    Cuit.IsEnabled = false;
                    Descripcion.IsEnabled = false;
                    ATypeID.IsEnabled = false;
                    ProvinciaID.IsEnabled = false;
                    LocalidadID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    pgbUpdate(5);
                    SntDRO.brWebService oBrl = new SntDRO.brWebService();
                    List<SntDRO.agente> Agentes = oBrl.GetAnmatAgentes(objReg.Gln, objReg.Cuit, Wpf256.bcApplication._UserLog);
                    if (Agentes.Count == 1)
                    {
                        objReg.Gln = Agentes[0].gln;
                        objReg.Cuit = Agentes[0].cuit;
                        objReg.LocalidadID = Edl256.Helper.ConvertToInt32(Agentes[0].id_localidad);
                        objReg.ProvinciaID = Edl256.Helper.ConvertToInt32(Agentes[0].id_provincia);
                        objReg.ATypeID = Edl256.Helper.ConvertToInt32(Agentes[0].id_tipo_agente);
                    }
                    pgbUpdate(7);
                    objReg.Detail = SntDRO.WsSNTHelper.GetCatalogoElectronicoByGLN(objReg.Gln, objReg.Cuit, objReg.Descripcion,
                        objReg.ATypeID, objReg.ProvinciaID, objReg.LocalidadID, Wpf256.bcApplication._UserLog);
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
                string XmlPath = "ArrayOfAgente/agente";
                int ProcTypeID = 0;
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
