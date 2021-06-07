using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace AppDRO
{
    public partial class cnRepsSInvDocs : Wpf256.cnReps
    {
        private List<EdlERP.Comprobantes.enDocPrinted> oDocPrn = null;
        public cnRepsSInvDocs()
        {
            EdlERP.Deudores.rdInvoice def = new EdlERP.Deudores.rdInvoice();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rdInvoice();
            EdlERP.Deudores.rdInvoice obj = (EdlERP.Deudores.rdInvoice)_oEntContext;
            obj.Copie2 = true;
            obj.ImagePrn = true;
            ReportTypes.Add(new Edl256.edReportType { Name = "IMPRESION DE COMPROBANTES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "PENDIENTES DE IMPRESION" });
            ReportOrders = "COMPROBANTE,COPIA";
            InitializeComponent();
        }

        #region IniReport
        public override void IniReport()
        {
            EdlERP.Deudores.rdInvoice obj = (EdlERP.Deudores.rdInvoice)_oEntContext;
            obj.Report = 1;
        }
        #endregion

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.Deudores.rdInvoice obj = (EdlERP.Deudores.rdInvoice)_oEntContext;
            CustomerID.IsEnabled = obj.Report == 0 ? true : false;
            InvTypeID.IsEnabled = obj.Report == 0 ? true : false;
            GroupID.IsEnabled = obj.Report == 0 ? true : false;
            CustTypeID.IsEnabled = obj.Report == 0 ? true : false;
            SPersonID.IsEnabled = obj.Report == 0 ? true : false;
            ProvinceID.IsEnabled = obj.Report == 0 ? true : false;
            Doc.IsEnabled = obj.Report == 0 ? true : false;
            DateIni.IsEnabled = obj.Report == 0 ? true : false;
            DateEnd.IsEnabled = obj.Report == 0 ? true : false;
            if (obj.Report == 0)
            {
                obj.Copie1 = false;
            }
            else
            {
                obj.Copie1 = true;
            }
            obj.Copie2 = true;
            obj.Copie3 = false;
            obj.Copie4 = false;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                Reports.Deudores.dsComFactura.dtProductoDataTable dtProducts = new Reports.Deudores.dsComFactura.dtProductoDataTable();
                Reports.Deudores.dsComFactura.dtChequeDataTable dtCheque = new Reports.Deudores.dsComFactura.dtChequeDataTable();
                Reports.Deudores.dsComFactura.dtDetalleDataTable dtDetail = new Reports.Deudores.dsComFactura.dtDetalleDataTable();
                Reports.Deudores.dsComFactura.dtTributosDataTable dtTributos = new Reports.Deudores.dsComFactura.dtTributosDataTable();
                Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

                EdlERP.Deudores.rdInvoice obj = (EdlERP.Deudores.rdInvoice)_oEntContext;
                BrlDRO.Deudores.brRepInvDocs oBiz = new BrlDRO.Deudores.brRepInvDocs();
                EdlDRO.Deudores.enFacturas Comprobantes=null;

                oDocPrn = new List<EdlERP.Comprobantes.enDocPrinted>();
                if(obj.Report==0)
                {
                    Comprobantes = oBiz.RepData(obj.CustomerID,
                    obj.InvTypeID, obj.SPersonID, obj.GroupID, obj.CustTypeID, 
                    obj.ProvinceID, obj.Doc, obj.DateIni, obj.DateEnd,
                    Wpf256.bcApplication._UserLog);
                }
                else
                {
                    Comprobantes = oBiz.RepPPrn(Wpf256.bcApplication._UserLog);
                }

                #region DataTables
                foreach (EdlERP.Deudores.enDocFactura item in Comprobantes.Cabecera)
                {
                    //if (obj.Report == 1 & obj.RepTarget==2)
                    if (obj.Report == 1)
                            oDocPrn.Add(new EdlERP.Comprobantes.enDocPrinted() { DocID = item.DocID });
                    System.Drawing.Bitmap qrBitmap = Wpf256.ControlsHelper.GenQRBitmap(item.CAECodigoQR);
                    MemoryStream stream = new MemoryStream();
                    qrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Bmp);
                    Byte[] QRCodigo = stream.ToArray();

                    dtParent.AdddtComprobanteRow(
                       item.DocID,
                       "",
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
                       QRCodigo,
                       item.DetalleTipo,
                       item.ObsAdicionales1,
                       item.ObsAdicionales2,
                       item.ObsAdicionales3,
                       item.ObsAdicionales4,
                       item.ObsAdicionales5,
                       item.ObsAdicionales6,
                       item.Anulado,
                       item.Remito);
                }
                foreach (EdlERP.Deudores.enFacturaTributo det in Comprobantes.Tributos)
                {
                    dtTributos.AdddtTributosRow(
                        det.DocID,
                        det.Descripcion,
                        det.Observaciones,
                        det.BaseImponible,
                        det.Alicuota,
                        det.Importe);
                }
                foreach (EdlERP.Deudores.enFacturaDetalle det in Comprobantes.Detalle)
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
                foreach (EdlERP.Deudores.enFacturaDesCheck det in Comprobantes.Cheques)
                {
                    dtCheque.AdddtChequeRow(
                        det.DocID,
                        det.Item,
                        det.BankName,
                        det.City,
                        det.CheckNum,
                        det.CheckDate,
                        det.Amount,
                        det.AmountExp,
                        det.Total);
                }
                foreach (EdlDRO.Deudores.enFacturaDesProd det in Comprobantes.Productos)
                {
                    dtProducts.AdddtProductoRow(
                        det.DocID,
                        det.DisID,
                        det.RemDate,
                        det.RemPto,
                        det.RemNum,
                        det.Item,
                        det.ProductID,
                        det.Producto,
                        det.Laboratorio,
                        det.Obs,
                        det.Lote,
                        det.Vto,
                        det.PrecioBase,
                        det.Dto1,
                        det.Dto2,
                        det.PrecioUnitario,
                        det.Cantidad,
                        det.Total);
                }
                #endregion

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtTributos);
                dsSource.Tables.Add(dtDetail);
                dsSource.Tables.Add(dtCheque);
                dsSource.Tables.Add(dtProducts);

                string dsSort = "ComprobantePuntoVenta ASC, ComprobanteNumero ASC, Comprobante ASC";
                string Copies = (obj.Copie1 ? "1" : "") + (obj.Copie2 ? "2" : "") + (obj.Copie3 ? "3" : "") + (obj.Copie4 ? "4" : "");
                bool GroupCopy = obj.Orders == 1 ? true : false;

                string ReporteFactura = System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
                Type type = Type.GetType(ReporteFactura);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                FormRep.BuildReport(Report, dsSource, dsSort, Copies, GroupCopy);
                if (oDocPrn.Count > 0)
                {
                     oBiz.UpdPPrn(oDocPrn, Wpf256.bcApplication._UserLog);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}