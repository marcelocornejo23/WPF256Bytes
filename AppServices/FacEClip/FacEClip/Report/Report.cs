using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;
using System.Diagnostics;
using System.IO;

namespace FacEClip
{
    public class Impresion
    {
        #region PrintDocs
        private List<Report.enDocPrinted> oDocPrn = null;
        private CrystalDecisions.CrystalReports.Engine.ReportClass oCR;
        private DataTable oDT;
        public bool _ReportVisible = false;
        public Edl256.cmReps objRep = new Edl256.cmReps();
        public void PrintDocs()
        {
            try
            {
                string PrnTrayName = Program.Service.InitParams.Where(x => x.ParamName == "PrnTrayName").First().ParamValue.ToString();
                SetReport();
                if (oDT.Rows.Count != 0)
                {
                    if (!String.IsNullOrEmpty(PrnTrayName))
                    {
                        try
                        {
                            #region Impresion Directa
                            oCR.PrintOptions.PrinterName = PrnTrayName;
                            oCR.PrintToPrinter(objRep.PrnCopies, false, 0, 0);
                            #endregion
                        }
                        catch { }
                    }

                    Report.brInvDocs oBiz = new Report.brInvDocs();
                    oBiz.UpdPPrn(oDocPrn, "WS");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetReport
        private void SetReport()
        {
            try
            {
                oDocPrn = new List<Report.enDocPrinted>();

                Report.dsComFactura.dtProductoDataTable dtProducts = new Report.dsComFactura.dtProductoDataTable();
                Report.dsComFactura.dtChequeDataTable dtCheque = new Report.dsComFactura.dtChequeDataTable();
                Report.dsComFactura.dtDetalleDataTable dtDetail = new Report.dsComFactura.dtDetalleDataTable();
                Report.dsComFactura.dtTributosDataTable dtTributos = new Report.dsComFactura.dtTributosDataTable();
                Report.dsComFactura.dtComprobanteDataTable dtParent = new Report.dsComFactura.dtComprobanteDataTable();

                Report.brInvDocs oBiz = new Report.brInvDocs();
                Report.enFacturas Comprobantes = oBiz.RepPPrn("WS");

                #region DataTables
                foreach (Report.enDocFactura item in Comprobantes.Cabecera)
                {
                    //string condicionventa = item.CondicionVenta;
                    //int daysdiff = Bdl256.fnHelper.DaysDiff(item.FechaEmision, item.FechaVencimiento);
                    //if (item.Comprobante == "FC" & daysdiff > 0)
                    //    condicionventa = daysdiff.ToString().Trim() + " DIAS FECHA DE FACTURA";
                    //item.CondicionVenta = condicionventa;

                    oDocPrn.Add(new Report.enDocPrinted()
                    {
                        DocID = item.DocID,
                        CodCli = item.ClienteCodigo,
                        DocTip = item.Comprobante,
                        DocPto = item.ComprobantePuntoVenta,
                        DocNum = item.ComprobanteNumero,
                        TmpPto = item.TmpPto,
                        TmpNum = item.TmpNum
                    });

                    System.Drawing.Bitmap qrBitmap = FacEClip.Report.Helper.GenQRBitmap(item.CAECodigoQR);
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
                foreach (Report.ERP.enFacturaTributo det in Comprobantes.Tributos)
                {
                    dtTributos.AdddtTributosRow(
                        det.DocID,
                        det.Descripcion,
                        det.Observaciones,
                        det.BaseImponible,
                        det.Alicuota,
                        det.Importe);
                }
                foreach (Report.ERP.enFacturaDetalle det in Comprobantes.Detalle)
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
                foreach (Report.ERP.enFacturaDesCheck det in Comprobantes.Cheques)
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
                foreach (Report.enFacturaDesProd det in Comprobantes.Productos)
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
                string Copies = Program.Service.InitParams.Where(x => x.ParamName == "PrnCopies").First().ParamValue.ToString();
                bool GroupCopy = false;

                string ReporteFactura = System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
                Type type = Type.GetType(ReporteFactura);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                BuildReport(Report, dsSource, dsSort, Copies, GroupCopy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region BuildReport
        private void BuildReport(ReportClass rc, DataSet dsSource,
            string dsSort, string Copies, bool GroupCopy)
        {
            try
            {
                int MaxCopies = 7;
                oDT = dsSource.Tables[0];
                if (oDT.Rows.Count != 0)
                {
                    DataSet dsDat = new DataSet();
                    for (int i = 1; i <= MaxCopies; i++)
                    {
                        if (Copies.Contains(i.ToString()))
                        {
                            for (int j = 0; j < oDT.Rows.Count; j++)
                            {
                                oDT.Rows[j]["ComprobanteCopia"] = i;
                            }
                            DataSet dsCop = new DataSet();
                            dsCop.Tables.Add(oDT.Copy());
                            dsDat.Merge(dsCop);
                        }
                    }
                    dsSort = GroupCopy ? "ComprobanteCopia ASC," + dsSort : dsSort + ",ComprobanteCopia ASC";
                    dsDat.Tables[0].DefaultView.Sort = dsSort;
                    DataSet dsRep = new DataSet();
                    dsRep.Tables.Add(dsDat.Tables[0].DefaultView.ToTable());
                    for (int i = 1; i < dsSource.Tables.Count; i++)
                    {
                        dsRep.Tables.Add(dsSource.Tables[i].Copy());
                    }
                    oCR = rc;
                    oCR.SetDataSource(dsRep);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
