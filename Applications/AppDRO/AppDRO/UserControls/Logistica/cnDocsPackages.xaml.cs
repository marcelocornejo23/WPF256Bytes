using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsPackages : Wpf256.cnDocs
    {
        public cnDocsPackages()
        {
            _IsCnDocs = true;
            EdlDRO.cmPackage def = new EdlDRO.cmPackage();
            Wpf256.InpcHelper.ResetProperties(def);
            def.ShipTypeID = 5;
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmPackage();
            _oBrl = new BrlERP.Acreedores.brDocsInvDes();
            InitializeComponent();
            EdlDRO.cmPackage obj = (EdlDRO.cmPackage)_oEntContext;
        }

        #region ShipTypeID
        private void ShipTypeID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (ShipTypeID.IsEnabled)
            {
                EdlDRO.cmPackage obj = (EdlDRO.cmPackage)_oEntContext;
                dtgDetail.Visibility = obj.ShipTypeID == 5 ? Visibility.Collapsed : Visibility.Visible;
                bool enabled = obj.ShipTypeID == 5 ? true : false;
                LogAgentName.IsEnabled = enabled;
                EntityName.IsEnabled = enabled;
                Address.IsEnabled = enabled;
                AddressNote.IsEnabled = enabled;
                CityID.IsEnabled = enabled;
                PostalCode.IsEnabled = enabled;
                DeliveryPayment.IsEnabled = enabled;
                LargeVolume.IsEnabled = enabled;
                ColdType.IsEnabled = enabled;
                Priority.IsEnabled = enabled;
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Deudores.dsComFactura.dtDetalleDataTable dtDetail = new Reports.Deudores.dsComFactura.dtDetalleDataTable();
                Reports.Deudores.dsComFactura.dtTributosDataTable dtTributos = new Reports.Deudores.dsComFactura.dtTributosDataTable();
                Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

                List<EdlERP.Deudores.cmDocInvDes> objDocs = new List<EdlERP.Deudores.cmDocInvDes>();
                EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
                objDocs.Add(obj);
                BrlERP.Deudores.brDocFactura oBiz = new BrlERP.Deudores.brDocFactura();
                List<EdlERP.Deudores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlERP.Deudores.enDocFactura item in Comprobantes)
                {
                    dtParent.AdddtComprobanteRow(
                        item.DocID,
                        item.EmpresaRazonSocial,
                        item.EmpresaNombreFantasia,
                        item.EmpresaDomicilio,
                        item.EmpresaLocalidad,
                        item.EmpresaProvincia,
                        item.EmpresaCodigoPostal,
                        item.EmpresaCondicionIva,
                        item.EmpresaCUIT,
                        item.EmpresaGLN,
                        item.EmpresaCondicionIngresosBrutos,
                        item.EmpresaInscripcionIngresosBrutos,
                        item.EmpresaFechaInicioActividades,
                        item.EmpresaLogoCabecera,
                        item.EmpresaLogoDetalle,
                        item.ComprobanteConcepto,
                        item.ComprobanteCopia,
                        item.ComprobanteLetra,
                        item.ComprobanteCodigo,
                        item.Comprobante,
                        item.ComprobantePuntoVenta,
                        item.ComprobanteNumero,
                        item.ComprobanteCodigoBarras,
                        item.FechaEmision,
                        item.FechaVencimiento,
                        item.CondicionVenta,
                        item.PlazoVencimiento,
                        item.FormaPago,
                        item.PlazoValores,
                        item.FechaPeriodoDesde,
                        item.FechaPeriodoHasta,
                        item.ClienteCodigo,
                        item.ClienteCondicionIva,
                        item.ClienteCuit,
                        item.ClienteGln,
                        item.ClienteRazonSocial,
                        item.ClienteDomicilio,
                        item.ClienteLocalidad,
                        item.ClienteProvincia,
                        item.ClienteCodigoPostal,
                        item.ObservacionesCabecera,
                        item.ObservacionesPie,
                        item.SubTotalDetalle,
                        item.DescuentoFinanciero,
                        item.DescuentoFinancieroImporte,
                        item.DescuentoFinancieroLeyenda,
                        item.DescuentoImporte1,
                        item.DescuentoImporte2,
                        item.DescuentoGeneral,
                        item.DescuentoGeneralImporte,
                        item.SubTotal,
                        item.IvaTasa1,
                        item.IvaImporte1,
                        item.IvaTasa2,
                        item.IvaImporte2,
                        item.PercepcionIva,
                        item.PercepcionIngresosBrutos,
                        item.PercepcionMunicipal,
                        item.OtrosTributos,
                        item.Total,
                        item.CAE,
                        item.CAEFechaVencimiento,
                        item.CAECodificado,
                        item.CAECodigoBarras,
                        item.DetalleTipo,
                        item.ObsAdicionales1,
                        item.ObsAdicionales2,
                        item.ObsAdicionales3,
                        item.ObsAdicionales4,
                        item.ObsAdicionales5,
                        item.ObsAdicionales6,
                        item.Anulado,
                        item.Remito);
                    foreach (EdlERP.Deudores.enFacturaTributo det in item.Tributos)
                    {
                        dtTributos.AdddtTributosRow(
                            det.DocID,
                            det.Descripcion,
                            det.Observaciones,
                            det.BaseImponible,
                            det.Alicuota,
                            det.Importe);
                    }
                    foreach (EdlERP.Deudores.enFacturaDetalle det in item.Detalle)
                    {
                        dtDetail.AdddtDetalleRow(
                            det.DocID,
                            det.Item,
                            det.Descripcion,
                            det.Observaciones,
                            det.Precio,
                            det.Cantidad,
                            det.Total);
                    }
                }
                #endregion

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtTributos);
                dsSource.Tables.Add(dtDetail);

                string ReporteFactura = System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
                Type type = Type.GetType(ReporteFactura);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                FormRep.BuildReport(Report, obj.DocNum, dsSource,
                    dsSort, obj.PrnDocCopie, true);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
        public override void Debug()
        {
            EdlDRO.cmPackage obj = (EdlDRO.cmPackage)_oEntContext;
        }
    }
}

