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
        private EdlDRO.rgAnmatTransacInformadas obj;
        public cnRegsWebSntInformadas()
        {
            _oEntContext = new EdlDRO.rgAnmatTransacInformadas();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            obj = (EdlDRO.rgAnmatTransacInformadas)_oEntContext;
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                dtgDetail.ItemsSource = "";
                obj.SumQtyReg = 0;
                obj.Detail.Clear();
                dtgDetail.ItemsSource = obj.Detail;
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
            if (string.IsNullOrEmpty(obj.Gtin) & string.IsNullOrEmpty(obj.GlnDestino) &
                string.IsNullOrEmpty(obj.GlnOrigen) & obj.TransNum==0 &
                string.IsNullOrEmpty(obj.Remito) & string.IsNullOrEmpty(obj.Factura) &
                obj.FechaOperacionDesde == new DateTime(2001, 01, 01) &
                obj.FechaOperacionHasta == new DateTime(2001, 01, 01) &
                obj.FechaTransaccionDesde == new DateTime(2001, 01, 01) &
                obj.FechaTransaccionHasta == new DateTime(2001, 01, 01) &
                obj.FechaVencimientoDesde == new DateTime(2001, 01, 01) &
                obj.FechaVencimientoHasta == new DateTime(2001, 01, 01) &
                obj.IdEvento == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                try
                {
                    pgbBegin(2);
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
                    pgbUpdate(1);
                    obj.Detail = SntDRO.WsSNTHelper.GetTransaccionesInformadas(obj.TransNum,
                        obj.GlnOrigen, obj.GlnDestino, obj.Gtin, obj.IdEvento, obj.IdEstado,
                        obj.Remito, obj.Factura,
                        obj.FechaOperacionDesde, obj.FechaOperacionHasta,
                        obj.FechaTransaccionDesde, obj.FechaTransaccionHasta,
                        obj.FechaVencimientoDesde, obj.FechaVencimientoHasta,
                        Wpf256.bcApplication._UserLog); ;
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
                pgbBegin(obj.Detail.Count);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(obj.Detail);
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
            EdlDRO.rgAnmatTransacInformadas obj = (EdlDRO.rgAnmatTransacInformadas)_oEntContext;
        }
    }
}
