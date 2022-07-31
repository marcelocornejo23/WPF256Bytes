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
    public partial class cnRegsWebSntInformadas : Wpf256.cnRegs
    {
        private EdlDRO.rgAnmatTransacInformadas objReg;
        public cnRegsWebSntInformadas()
        {
            _oEntContext = new EdlDRO.rgAnmatTransacInformadas();
            EdlDRO.rgAnmatTransacInformadas def = new EdlDRO.rgAnmatTransacInformadas();
            Edl256.InpcHelper.ResetProperties(def);
            def.FechaOperacionDesde = DateTime.Now;
            def.FechaOperacionHasta = DateTime.Now;
            _oDefContext = def;
            InitializeComponent();
            objReg = (EdlDRO.rgAnmatTransacInformadas)_oEntContext;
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
                GlnDestino.IsEnabled = true;
                GlnOrigen.IsEnabled = true;
                IdEvento.IsEnabled = true;
                IdEstado.IsEnabled = true;
                IdTransNum.IsEnabled = true;
                Remito.IsEnabled = true;
                Factura.IsEnabled = true;
                Gtin.IsEnabled = true;
                FechaOperacionDesde.IsEnabled = true;
                FechaOperacionHasta.IsEnabled = true;
                FechaTransaccionDesde.IsEnabled = true;
                FechaTransaccionHasta.IsEnabled = true;
                FechaVencimientoDesde.IsEnabled = true;
                FechaVencimientoHasta.IsEnabled = true;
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
            if (string.IsNullOrEmpty(objReg.Gtin) & string.IsNullOrEmpty(objReg.GlnDestino) &
                string.IsNullOrEmpty(objReg.GlnOrigen) & objReg.TransNum==0 &
                string.IsNullOrEmpty(objReg.Remito) & string.IsNullOrEmpty(objReg.Factura) &
                objReg.FechaOperacionDesde == new DateTime(2001, 01, 01) &
                objReg.FechaOperacionHasta == new DateTime(2001, 01, 01) &
                objReg.FechaTransaccionDesde == new DateTime(2001, 01, 01) &
                objReg.FechaTransaccionHasta == new DateTime(2001, 01, 01) &
                objReg.FechaVencimientoDesde == new DateTime(2001, 01, 01) &
                objReg.FechaVencimientoHasta == new DateTime(2001, 01, 01) &
                objReg.IdEvento == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                try
                {
                    pgbBegin(10);
                    dtgDetail.ItemsSource = "";
                    GlnDestino.IsEnabled = false;
                    GlnOrigen.IsEnabled = false;
                    IdEvento.IsEnabled = false;
                    IdEstado.IsEnabled = false;
                    IdTransNum.IsEnabled = false;
                    Remito.IsEnabled = false;
                    Factura.IsEnabled = false;
                    Gtin.IsEnabled = false;
                    FechaOperacionDesde.IsEnabled = false;
                    FechaOperacionHasta.IsEnabled = false;
                    FechaTransaccionDesde.IsEnabled = false;
                    FechaTransaccionHasta.IsEnabled = false;
                    FechaVencimientoDesde.IsEnabled = false;
                    FechaVencimientoHasta.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    pgbUpdate(5);
                    objReg.Detail = SntDRO.WsSNTHelper.GetTransaccionesInformadas(objReg.TransNum,
                        objReg.GlnOrigen, objReg.GlnDestino, objReg.Gtin, objReg.IdEvento, objReg.IdEstado,
                        objReg.Remito, objReg.Factura,
                        objReg.FechaOperacionDesde, objReg.FechaOperacionHasta,
                        objReg.FechaTransaccionDesde, objReg.FechaTransaccionHasta,
                        objReg.FechaVencimientoDesde, objReg.FechaVencimientoHasta,
                        Wpf256.bcApplication._UserLog); ;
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
                string XmlPath = "ArrayOfTransacinformada/transacinformada";
                int ProcTypeID = 5;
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
