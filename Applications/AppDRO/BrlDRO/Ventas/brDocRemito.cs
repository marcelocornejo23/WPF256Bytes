using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.Ventas
{
    public class brDocRemito
    {
        public List<EdlDRO.Ventas.enDocRemito> GetComprobantes(List<EdlDRO.Ventas.cmDocDispatchNote> Invoices)
        {
            List<EdlDRO.Ventas.enDocRemito> Comprobantes = new List<EdlDRO.Ventas.enDocRemito>();
            try
            {
                foreach (EdlDRO.Ventas.cmDocDispatchNote item in Invoices)
                {
                    #region Header
                    //EdlDRO.Ventas.enDocRemito Comprobante = new EdlDRO.Ventas.enDocRemito()
                    //{
                    //    DocID = item.DocID,
                    //    ComprobanteConcepto = item.Concepto,
                    //    Comprobante = item.Doc,
                    //    ComprobanteLetra = item.DocLet,
                    //    ComprobantePuntoVenta = item.DocPto,
                    //    ComprobanteNumero = item.DocNum,
                    //    ComprobanteCodigo = item.CbteTipo,
                    //    FechaEmision = item.DocDate,
                    //    FechaVencimiento = item.DueDate,
                    //    FechaPeriodoDesde = item.PerSerIni,
                    //    FechaPeriodoHasta = item.PerSerEnd,
                    //    ClienteCodigo = item.CustomerID,
                    //    ClienteRazonSocial = item.CustomerName,
                    //    ClienteCondicionIva = item.IvaName,
                    //    ClienteCuit = item.Cuit,
                    //    ClienteGln = item.Gln,
                    //    ClienteDomicilio = item.Address,
                    //    ClienteLocalidad = item.CityName,
                    //    ClienteProvincia = item.ProvinceName,
                    //    ClienteCodigoPostal = item.PostalCode,
                    //    CondicionVenta = item.PayTypeName,
                    //    FormaPago = item.PayMethName,
                    //    DiasValores = item.DaysVal,
                    //    ObservacionesCabecera = item.NoteHeader,
                    //    ObservacionesPie = item.NoteFooter,
                    //    DescuentoImporte1 = item.AmountDisc1,
                    //    DescuentoImporte2 = item.AmountDisc2,
                    //    DescuentoGeneral = item.DiscountG,
                    //    DescuentoGeneralImporte = item.AmountDiscG,
                    //    DescuentoFinanciero = item.DiscFinc,
                    //    DescuentoFinancieroImporte = item.AmountDiscf,
                    //    DescuentoFinancieroLeyenda = "",
                    //    SubTotalDetalle = item.SubTotal + item.AmountDisc1 + item.AmountDisc2 + item.AmountDiscG,
                    //    ImpuestosInternos = item.AmountIInt,
                    //    ImporteIva = item.AmountIva,
                    //    PercepcionIva = item.AmountPIva,
                    //    PercepcionIngresosBrutos = item.AmountPIBr,
                    //    PercepcionMunicipal = item.AmountPMun,
                    //    OtrosTributos = item.AmountOTri,
                    //    Total = item.Amount,
                    //    CAE = item.Cai,
                    //    CAEFechaVencimiento = item.CaiExp,
                    //    DetalleTipo = item.DocTypeID,
                    //    ObsAdicionales1 = item.ObsAdicionales1,
                    //    ObsAdicionales2 = item.ObsAdicionales2,
                    //    ObsAdicionales3 = item.ObsAdicionales3,
                    //    ObsAdicionales4 = item.ObsAdicionales4,
                    //    ObsAdicionales5 = item.ObsAdicionales5,
                    //    ObsAdicionales6 = item.ObsAdicionales6,
                    //    Anulado = item.StdID == "A" ? true : false
                    //};
                    //BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    //Comprobante.CAECodificado = Comprobante.EmpresaCUIT +
                    //    Edl256.Helper.StrZero(Comprobante.ComprobanteCodigo, 3) +
                    //    Edl256.Helper.StrZero(Comprobante.ComprobantePuntoVenta, 5) +
                    //    Comprobante.CAE +
                    //    Edl256.Helper.DateToYYYYMMDD(Comprobante.CAEFechaVencimiento);
                    //string[] RetVal = Brl256.BarCodeHelper.StringToInterleaved2of5(Comprobante.CAECodificado);
                    //Comprobante.CAECodificado = RetVal[0];
                    //Comprobante.CAECodigoBarras = RetVal[1];
                    #endregion

                    #region Detail
                    foreach (EdlDRO.Ventas.dgDispatchNoteDetail detail in item.Detail)
                    {
                        EdlDRO.Ventas.enRemitoDesProd det = new EdlDRO.Ventas.enRemitoDesProd()
                        {
                            DocID = item.DocID,
                            Item = detail.Item,
                            ProductID = detail.ProductID,
                            Producto = detail.ProdDesc,
                            Laboratorio = detail.LaboratoryName,
                            Obs = detail.Note,
                            Lote = detail.Batch,
                            Vto = detail.ExpDate,
                            PrecioBase = detail.UnitPrice,
                            Dto1 = detail.Disc1,
                            Dto2 = detail.Disc2,
                            PrecioUnitario = detail.Price,
                            Cantidad = detail.Quantity
                        };
                        //Comprobante.Remito = det.RemNum;
                        //Comprobante.Productos.Add(det);
                    }
                    #endregion

                    //Comprobantes.Add(Comprobante);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Comprobantes;
        }
    }
}
