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
    public partial class cnRegsWebSntNoConfirmadas : Wpf256.cnRegs
    {
        private EdlDRO.rgAnmatTransacNoConfirmadas objReg;
        public cnRegsWebSntNoConfirmadas()
        {
            _oEntContext = new EdlDRO.rgAnmatTransacNoConfirmadas();
            EdlDRO.rgAnmatTransacNoConfirmadas def = new EdlDRO.rgAnmatTransacNoConfirmadas();
            Edl256.InpcHelper.ResetProperties(def);
            def.FechaOperacionDesde = DateTime.Now;
            def.FechaOperacionHasta = DateTime.Now;
            _oDefContext = def;
            InitializeComponent();
            objReg = (EdlDRO.rgAnmatTransacNoConfirmadas)_oEntContext;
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
                GlnInformador.IsEnabled = true;
                GlnOrigen.IsEnabled = true;
                IdEvento.IsEnabled = true;
                IdEstado.IsEnabled = true;
                IdTransNum.IsEnabled = true;
                Remito.IsEnabled = true;
                Factura.IsEnabled = true;
                Lote.IsEnabled = true;
                Gtin.IsEnabled = true;
                Serie.IsEnabled = true;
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
            if (string.IsNullOrEmpty(objReg.Gtin) & string.IsNullOrEmpty(objReg.GlnInformador) &
                string.IsNullOrEmpty(objReg.GlnOrigen) & objReg.TransNum==0 &
                string.IsNullOrEmpty(objReg.Remito) & string.IsNullOrEmpty(objReg.Factura) &
                string.IsNullOrEmpty(objReg.Lote) & string.IsNullOrEmpty(objReg.Serie) &
                objReg.FechaOperacionDesde == new DateTime(2001, 01, 01) &
                objReg.FechaOperacionHasta == new DateTime(2001, 01, 01) &
                objReg.FechaTransaccionDesde == new DateTime(2001, 01, 01) &
                objReg.FechaTransaccionHasta == new DateTime(2001, 01, 01) &
                objReg.FechaVencimientoDesde == new DateTime(2001, 01, 01) &
                objReg.FechaVencimientoHasta == new DateTime(2001, 01, 01) &
                objReg.IdEvento == 0 & objReg.IdEstado == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                try
                {
                    pgbBegin(10);
                    dtgDetail.ItemsSource = "";
                    GlnInformador.IsEnabled = false;
                    GlnOrigen.IsEnabled = false;
                    IdEvento.IsEnabled = false;
                    IdEstado.IsEnabled = false;
                    IdTransNum.IsEnabled = false;
                    Remito.IsEnabled = false;
                    Factura.IsEnabled = false;
                    Lote.IsEnabled = false;
                    Gtin.IsEnabled = false;
                    Serie.IsEnabled = false;
                    FechaOperacionDesde.IsEnabled = false;
                    FechaOperacionHasta.IsEnabled = false;
                    FechaTransaccionDesde.IsEnabled = false;
                    FechaTransaccionHasta.IsEnabled = false;
                    FechaVencimientoDesde.IsEnabled = false;
                    FechaVencimientoHasta.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    pgbUpdate(5);
                    objReg.Detail = SntDRO.WsSNTHelper.GetTransaccionesNoConfirmadas(objReg.TransNum,
                        objReg.GlnInformador, objReg.GlnOrigen, objReg.Gtin, objReg.IdEvento, objReg.IdEstado,
                        objReg.Remito, objReg.Factura, objReg.Lote, objReg.Serie,
                        objReg.FechaOperacionDesde, objReg.FechaOperacionHasta,
                        objReg.FechaTransaccionDesde, objReg.FechaTransaccionHasta,
                        objReg.FechaVencimientoDesde, objReg.FechaVencimientoHasta,
                        Wpf256.bcApplication._UserLog);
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
                string XmlPath = "ArrayOfTransacnoconfirmada/transacnoconfirmada";
                int ProcTypeID = 4;
                ErrMsg = SntDRO.WsSNTHelper.UpdWebService(ProcTypeID, XmlPath, XmlCols, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region dtgDetail_MouseClick
        private void dtgDetail_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;
                if(IndexCol==9)
                {
                    objReg.Detail.Update(x => x.Alertar = !x.Alertar);
                }
            }
        }
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            int i = dtgDetail.SelectedIndex;
            if (i > -1)
            {
                objReg.Detail[i].Alertar = !objReg.Detail[i].Alertar;
            }
        }
        #endregion
        public override void Debug()
        {

        }
    }
}
