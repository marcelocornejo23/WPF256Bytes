using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Deudores
{
    public class brDocFactura
    {
        public List<EdlERP.Deudores.enDocFactura> GetComprobantes(List<EdlERP.Deudores.cmDocInvDes> Invoices)
        {
            List<EdlERP.Deudores.enDocFactura> Comprobantes = new List<EdlERP.Deudores.enDocFactura>();
            try
            {
                foreach (EdlERP.Deudores.cmDocInvDes item in Invoices)
                {
                    string dtofincleyenda = "";
                    if(item.DiscFinc>0 & item.Amount>0)
                    {
                        dtofincleyenda = item.ObsAdicionales6 + " " +
                            Bdl256.fnHelper.ConvertToDD_MM_YY(item.DueDate) +
                            "      $ " + item.AmountFinc.ToString("N", new CultureInfo("is-IS"));
                    }

                    #region Header
                    EdlERP.Deudores.enDocFactura Comprobante = new EdlERP.Deudores.enDocFactura()
                    {
                        DocID = item.DocID,
                        ComprobanteConcepto = item.Concepto,
                        Comprobante = item.Doc,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        ComprobanteCodigo = item.CbteTipo,
                        FechaEmision = item.DocDate,
                        FechaVencimiento = item.DueDate,
                        FechaPeriodoDesde = item.PerSerIni,
                        FechaPeriodoHasta = item.PerSerEnd,
                        ClienteCodigo = item.CustomerID,
                        ClienteRazonSocial = item.CustomerName,
                        ClienteCondicionIva = item.IvaName,
                        ClienteCuit = item.Cuit,
                        ClienteDomicilio = item.Address,
                        ClienteLocalidad = item.CityName,
                        ClienteProvincia = item.ProvinceName,
                        ClienteCodigoPostal = item.PostalCode,
                        CondicionVenta = item.PayTypeName,
                        FormaPago=item.PayMethName,
                        DiasValores=item.DaysVal,
                        ObservacionesCabecera = item.NoteHeader,
                        ObservacionesPie = item.NoteFooter,
                        DescuentoGeneral = item.DiscountG,
                        DescuentoGeneralImporte = item.AmountDiscG,
                        DescuentoFinanciero = item.DiscFinc,
                        DescuentoFinancieroImporte = item.AmountDiscf,
                        DescuentoFinancieroLeyenda=dtofincleyenda,
                        ImpuestosInternos = item.AmountIInt,
                        ImporteIva = item.AmountIva,
                        PercepcionIva = item.AmountPIva,
                        PercepcionIngresosBrutos = item.AmountPIBr,
                        PercepcionMunicipal = item.AmountPMun,
                        OtrosTributos = item.AmountOTri,
                        Total = item.Amount,
                        CAE = item.Cai,
                        CAEFechaVencimiento = item.CaiExp,
                        DetalleTipo = item.DocTypeID,
                        ObsAdicionales1 = item.ObsAdicionales1,
                        ObsAdicionales2 = item.ObsAdicionales2,
                        ObsAdicionales3 = item.ObsAdicionales3,
                        ObsAdicionales4 = item.ObsAdicionales4,
                        ObsAdicionales5 = item.ObsAdicionales5,
                        ObsAdicionales6 = item.ObsAdicionales6,
                        Anulado = item.StdID == "A" ? true : false
                    };
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    Comprobante.CAECodificado = Comprobante.EmpresaCUIT +
                        Edl256.Helper.StrZero(Comprobante.ComprobanteCodigo, 3) +
                        Edl256.Helper.StrZero(Comprobante.ComprobantePuntoVenta, 5) +
                        Comprobante.CAE +
                        Edl256.Helper.DateToYYYYMMDD(Comprobante.CAEFechaVencimiento);
                    string[] RetVal = Brl256.BarCodeHelper.StringToInterleaved2of5(Comprobante.CAECodificado);
                    Comprobante.CAECodificado = RetVal[0];
                    Comprobante.CAECodigoBarras = RetVal[1];

                    #region QRCode
                    EdlERP.Deudores.cmQRBarCodeAfip oQR = new EdlERP.Deudores.cmQRBarCodeAfip()
                    {
                        DocDate = DateTime.Now,
                        CuitEmisor = Comprobante.EmpresaCUIT,
                        DocPto = item.DocPto,
                        CbteTipo = item.CbteTipo,
                        DocNum = item.DocNum,
                        Amount = item.Amount,
                        CuitReceptor = item.Cuit,
                        Cae = item.Cai
                    };
                    Comprobante.CAECodigoQR = oQR.QRText;
                    #endregion

                    #endregion

                    #region Detail
                    foreach (EdlERP.Deudores.dgInvDesDetail detail in item.Detail)
                    {
                        EdlERP.Deudores.enFacturaDetalle det = new EdlERP.Deudores.enFacturaDetalle()
                        {
                            DocID = item.DocID,
                            Item = detail.Item,
                            Descripcion = detail.Description,
                            Observaciones = "",
                            Precio = item.DocLet == "A" ? detail.Price : detail.Price + Math.Round(detail.Price * detail.IvaTasa / 100, 2),
                            Cantidad = detail.Quantity
                        };
                        //DIREFENCIA FACTURA 00000003 ROSFAR 141283.71 Y 141283.74
                        //EdlERP.Deudores.enFacturaDetalle det = new EdlERP.Deudores.enFacturaDetalle()
                        //{
                        //    DocID = item.DocID,
                        //    Item = detail.Item,
                        //    Descripcion = detail.Description,
                        //    Observaciones = "",
                        //    Precio = item.DocLet == "A" ? detail.Price : detail.Price + detail.Price * detail.IvaTasa / 100,
                        //    Cantidad = detail.Quantity
                        //};
                        Comprobante.Detalle.Add(det);
                    }
                    #endregion

                    #region Taxes
                    decimal ivatasa1 = 0;
                    decimal ivaimporte1 = 0;
                    decimal ivatasa2 = 0;
                    decimal ivaimporte2 = 0;
                    bool taxiva=false;
                    foreach (EdlERP.enTaxBook tax in item.TaxBook)
                    {
                        if (tax.AccountName == "IVA DEBITO FISCAL")
                        {
                            taxiva = true;
                        }
                        EdlERP.Deudores.enFacturaTributo det = new EdlERP.Deudores.enFacturaTributo()
                        {
                            DocID = item.DocID,
                            Descripcion = tax.AccountName == "IVA DEBITO FISCAL" ? "Régimen de Transparencia Fiscal al Consumidor (Ley 27.743): I.V.A. Contenido $:" : tax.AccountName,
                            Observaciones = "",
                            BaseImponible = tax.AmountGrav,
                            Alicuota = tax.Tasa,
                            Importe = tax.AmountTax
                        };
                        if (tax.AccountName.ToLower().Contains("iva") & ivatasa1 == 0)
                        {
                            ivatasa1 = tax.Tasa;
                            ivaimporte1 = tax.AmountTax;
                        }
                        else
                        {
                            if (tax.AccountName.ToLower().Contains("iva") & ivatasa2 == 0 & item.DocLet == "A")
                            {
                                ivatasa2 = tax.Tasa;
                                ivaimporte2 = tax.AmountTax;
                            }
                        }
                        Comprobante.Tributos.Add(det);
                    }
                    if(!taxiva)
                    {
                        EdlERP.Deudores.enFacturaTributo det = new EdlERP.Deudores.enFacturaTributo()
                        {
                            DocID = item.DocID,
                            Descripcion = "Régimen de Transparencia Fiscal al Consumidor (Ley 27.743): I.V.A. Contenido $:",
                            Observaciones = "",
                        };
                        Comprobante.Tributos.Add(det);
                    }
                    EdlERP.Deudores.enFacturaTributo dex = new EdlERP.Deudores.enFacturaTributo()
                    {
                        DocID = item.DocID,
                        Descripcion = "Otros Impuestos Nacionales Indirectos $:",
                        Observaciones = ""
                    };
                    Comprobante.Tributos.Add(dex);
                    Comprobante.IvaTasa1 = ivatasa1;
                    Comprobante.IvaImporte1 = ivaimporte1;
                    Comprobante.IvaTasa2 = ivatasa2;
                    Comprobante.IvaImporte2 = ivaimporte2;
                    #endregion

                    Comprobantes.Add(Comprobante);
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
