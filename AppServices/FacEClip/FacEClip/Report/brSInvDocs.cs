using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Globalization;
using System.Data.Odbc;
using FacEClip.Report.ERP;
using System.Runtime.Remoting.Messaging;

namespace FacEClip.Report
{
    public class brInvDocs
    {
        #region RepPPrn
        public Report.enFacturas RepPPrn(string UserLog)
        {
            Report.enFacturas Comprobantes = new Report.enFacturas();
            try
            {
                Report.daInvPPrn oDal = new Report.daInvPPrn();
                int Rows = 0;
                #region Headers
                DataTable dtHeaders = oDal.GetPPrnHeaders(UserLog);
                Rows = dtHeaders.Rows.Count;
                foreach (DataRow dr in dtHeaders.Rows)
                {
                    Report.enDocFactura Header = new Report.enDocFactura();
                    Header.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    Header.DetalleTipo = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    Header.ComprobanteConcepto = Bdl256.fnHelper.ConvertToInt32(dr["Concepto"]);
                    Header.ComprobanteLetra = dr["DocLet"].ToString().Trim();
                    Header.Comprobante = dr["Doc"].ToString().Trim();
                    Header.ComprobantePuntoVenta = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    Header.ComprobanteNumero = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    Header.ComprobanteCodigo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    Header.FechaEmision = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    Header.FechaVencimiento = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    Header.FechaPeriodoDesde = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerIni"]);
                    Header.FechaPeriodoHasta = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerEnd"]);
                    Header.ClienteCodigo = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    Header.ClienteRazonSocial = dr["CustomerName"].ToString().Trim();
                    Header.ClienteCondicionIva = dr["IvaName"].ToString().Trim();
                    Header.ClienteCuit = dr["Cuit"].ToString().Trim();
                    Header.ClienteGln = dr["Gln"].ToString().Trim();
                    Header.ClienteDomicilio = dr["Address"].ToString().Trim();
                    Header.ClienteLocalidad = dr["CityName"].ToString().Trim();
                    Header.ClienteProvincia = dr["ProvinceName"].ToString().Trim();
                    Header.ClienteCodigoPostal = dr["CodigoPostal"].ToString().Trim();
                    Header.CondicionVenta = dr["PayTypeName"].ToString().Trim();
                    Header.FormaPago = dr["PayMethName"].ToString().Trim();
                    Header.DiasValores = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    Header.ObservacionesCabecera = dr["NoteHeader"].ToString().Trim();
                    Header.ObservacionesPie = dr["NoteFooter"].ToString().Trim();
                    Header.CAE = dr["Cai"].ToString().Trim();
                    Header.CAEFechaVencimiento = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    Header.ImpuestosInternos = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIInt"]);
                    Header.ImporteIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIva"]);
                    Header.OtrosTributos = Bdl256.fnHelper.ConvertToDecimal(dr["AmountOTri"]);
                    Header.PercepcionIngresosBrutos = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPibr"]);
                    Header.PercepcionIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPiva"]);
                    Header.PercepcionMunicipal = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPMun"]);
                    Header.Total = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    Header.DescuentoGeneral = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    Header.DescuentoFinanciero = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    Header.ObsAdicionales1 = dr["ObsAdicionales1"].ToString().Trim();
                    Header.ObsAdicionales2 = dr["ObsAdicionales2"].ToString().Trim();
                    Header.ObsAdicionales3 = dr["ObsAdicionales3"].ToString().Trim();
                    Header.ObsAdicionales4 = dr["ObsAdicionales4"].ToString().Trim();
                    Header.ObsAdicionales5 = dr["ObsAdicionales5"].ToString().Trim();
                    Header.ObsAdicionales6 = dr["ObsAdicionales6"].ToString().Trim();
                    Header.TmpPto = Bdl256.fnHelper.ConvertToInt32(dr["TmpPto"]);
                    Header.TmpNum = Bdl256.fnHelper.ConvertToInt32(dr["TmpNum"]);
                    Header.Anulado = dr["StdID"].ToString().Trim() == "A" ? true : false;
                    ComprobanteHelper.GetEmpresa(Header);
                    Header.CAECodificado = Header.EmpresaCUIT +
                        Edl256.Helper.StrZero(Header.ComprobanteCodigo, 3) +
                        Edl256.Helper.StrZero(Header.ComprobantePuntoVenta, 5) +
                        Header.CAE +
                        Edl256.Helper.DateToYYYYMMDD(Header.CAEFechaVencimiento);
                    string[] RetVal = Brl256.BarCodeHelper.StringToInterleaved2of5(Header.CAECodificado);
                    Header.CAECodificado = RetVal[0];
                    Header.CAECodigoBarras = RetVal[1];

                    #region QRCode
                    Report.ERP.cmQRBarCodeAfip oQR = new Report.ERP.cmQRBarCodeAfip()
                    {
                        DocDate = DateTime.Now,
                        CuitEmisor = Header.EmpresaCUIT,
                        DocPto = Header.ComprobantePuntoVenta,
                        CbteTipo = Header.ComprobanteCodigo,
                        DocNum = Header.ComprobanteNumero,
                        Amount = Header.Total,
                        CuitReceptor = Header.ClienteCuit,
                        Cae = Header.CAE
                    };
                    Header.CAECodigoQR = oQR.QRText;
                    #endregion

                    Header.DescuentoFinancieroLeyenda = "";
                    if (Header.DescuentoFinanciero > 0 & Header.Total > 0)
                    {
                        decimal amountfinc = Header.Total - Math.Round(Header.Total * Header.DescuentoFinanciero / 100, 2);
                        Header.DescuentoFinancieroLeyenda = Header.ObsAdicionales6 + " " +
                            Bdl256.fnHelper.ConvertToDD_MM_YY(Header.FechaVencimiento) +
                            "      $ " + amountfinc.ToString("N", new CultureInfo("is-IS"));
                    }
                    Comprobantes.Cabecera.Add(Header);
                }
                #endregion

                if (Rows > 0)
                {
                    #region Details
                    DataTable dtDetails = oDal.GetPPrnDesDetail(UserLog);
                    foreach (DataRow dr in dtDetails.Rows)
                    {
                        Report.ERP.enFacturaDetalle Detail = new Report.ERP.enFacturaDetalle();
                        Detail.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        Detail.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                        Detail.Descripcion = dr["Description"].ToString().Trim();
                        Detail.Observaciones = "";
                        Detail.Precio = Bdl256.fnHelper.ConvertToDecimal(dr["Price"]);
                        Detail.Cantidad = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                        Comprobantes.Detalle.Add(Detail);
                    }
                    #endregion

                    #region Cheques
                    DataTable dtCheques = oDal.GetPPrnDesCheck(UserLog);
                    foreach (DataRow dr in dtCheques.Rows)
                    {
                        Report.ERP.enFacturaDesCheck Cheque = new Report.ERP.enFacturaDesCheck();
                        Cheque.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        Cheque.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                        Cheque.BankName = dr["BankName"].ToString().Trim();
                        Cheque.City = dr["City"].ToString().Trim();
                        Cheque.CheckNum = dr["CheckNum"].ToString().Trim();
                        Cheque.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                        Cheque.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                        Cheque.AmountExp = Bdl256.fnHelper.ConvertToDecimal(dr["AmountExp"]);
                        Comprobantes.Cheques.Add(Cheque);
                    }
                    #endregion

                    #region Productos
                    DataTable dtProducts = oDal.GetPPrnDesProds(UserLog);
                    foreach (DataRow dr in dtProducts.Rows)
                    {
                        Report.enFacturaDesProd Producto = new Report.enFacturaDesProd();
                        Producto.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        Producto.DisID = Bdl256.fnHelper.ConvertToInt32(dr["DisID"]);
                        Producto.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                        Producto.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                        Producto.Producto = dr["ProdDesc"].ToString().Trim();
                        Producto.Laboratorio = dr["LaboratoryName"].ToString().Trim();
                        Producto.Lote = dr["Batch"].ToString().Trim();
                        Producto.Vto = dr["ExpDate"].ToString().Trim();
                        Producto.Obs = dr["Note"].ToString().Trim();
                        Producto.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                        Producto.PrecioBase = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                        Producto.Dto1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                        Producto.Dto2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                        Producto.Cantidad = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                        Producto.RemDate = Bdl256.fnHelper.ConvertToDateTime(dr["RemDate"]);
                        Producto.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                        Producto.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                        Producto.PrecioUnitario = 0;
                        Producto.PrecioUnitario = Producto.PrecioBase - Math.Round(Producto.PrecioBase * Producto.Dto1 / 100, Producto.DecPrice);
                        Producto.PrecioUnitario = Producto.PrecioUnitario - Math.Round(Producto.PrecioUnitario * Producto.Dto2 / 100, Producto.DecPrice);
                        Comprobantes.Productos.Add(Producto);
                    }
                    #endregion

                    #region Descuentos Productos
                    int Remito = 0;
                    int DocID = 0;
                    decimal AmountDisc1 = 0;
                    decimal AmountDisc2 = 0;
                    foreach (Report.enFacturaDesProd prod in Comprobantes.Productos.OrderBy(x => x.DocID))
                    {
                        if (prod.DocID != DocID)
                        {
                            foreach (Report.enDocFactura item in Comprobantes.Cabecera)
                            {
                                if (item.DocID == DocID)
                                {
                                    if (item.DescuentoFinanciero == 0)
                                    {
                                        item.DescuentoImporte1 = AmountDisc1;
                                        item.DescuentoImporte2 = AmountDisc2;
                                        item.SubTotalDetalle = item.SubTotal + item.DescuentoImporte1 + item.DescuentoImporte2;
                                    }
                                    item.Remito = Remito;
                                    break;
                                }
                            }
                            DocID = prod.DocID;
                            Remito = prod.RemNum;
                            AmountDisc1 = 0;
                            AmountDisc2 = 0;
                        }
                        AmountDisc1 = AmountDisc1 + Math.Round(prod.Total * prod.Dto1 / 100, prod.DecPrice);
                        AmountDisc2 = AmountDisc2 + ((prod.Total - Math.Round(prod.Total * prod.Dto1 / 100, prod.DecPrice)) * prod.Dto2 / 100);
                    }
                    foreach (Report.enDocFactura item in Comprobantes.Cabecera)
                    {
                        if (item.DocID == DocID)
                        {
                            if (item.DescuentoFinanciero == 0)
                            {
                                item.DescuentoImporte1 = AmountDisc1;
                                item.DescuentoImporte2 = AmountDisc2;
                                item.SubTotalDetalle = item.SubTotal + item.DescuentoImporte1 + item.DescuentoImporte2;
                            }
                            item.Remito = Remito;
                            break;
                        }
                    }
                    #endregion

                    #region TaxBook
                    DataTable dtTaxBook = oDal.GetPPrnTaxBook(UserLog);
                    bool taxiva = false;
                    foreach (DataRow dr in dtTaxBook.Rows)
                    {
                        Report.ERP.enFacturaTributo Tributo = new Report.ERP.enFacturaTributo();
                        Tributo.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        Tributo.Descripcion = dr["TaxName"].ToString().Trim();
                        Tributo.Observaciones = "";
                        Tributo.BaseImponible = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                        Tributo.Alicuota = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                        Tributo.Importe = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                        Comprobantes.Tributos.Add(Tributo);
                    }
                    #endregion

                    #region IVA
                    foreach (Report.enDocFactura item in Comprobantes.Cabecera)
                    {
                        Report.ERP.enFacturaTributo det = new Report.ERP.enFacturaTributo()
                        {
                            DocID = item.DocID,
                            Descripcion = "Régimen de Transparencia Fiscal al Consumidor (Ley 27.743): I.V.A. Contenido $:",
                            Observaciones = "",
                        };
                        Comprobantes.Tributos.Add(det);
                        Report.ERP.enFacturaTributo dex = new Report.ERP.enFacturaTributo()
                        {
                            DocID = item.DocID,
                            Descripcion = "Otros Impuestos Nacionales Indirectos $:",
                            Observaciones = ""
                        };
                        Comprobantes.Tributos.Add(dex);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Comprobantes;
        }
        #endregion

        #region UpdClip
        public void UpdClip(List<Report.enDocPrinted> oCollection)
        {
            try
            {
                Program.SrvLog.Params = "UpdInvoices";
                string Path = Program.Service.InitParams.Where(x => x.ParamName == "PathClipperData").First().ParamValue.ToString();
                string NET = Path + "NETBOS";
                string sBase = NET;
                string CMDBase = "INSERT INTO " + NET + " (CODCLI,DOCTIP,DOCPTO,DOCNUM,TMPPTO,TMPNUM) VALUES (";
                string sConn = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;Dbq=" +
                    System.IO.Path.GetDirectoryName(sBase);
                using (System.Data.Odbc.OdbcConnection dbConn = new System.Data.Odbc.OdbcConnection(sConn))
                {
                    try
                    {
                        dbConn.Open();
                        foreach (Report.enDocPrinted item in oCollection)
                        {
                            string dbCmd = CMDBase +
                                item.CodCli.ToString() + ",'" +
                                item.DocTip.ToString() + "'," +
                                item.DocPto.ToString() + "," +
                                item.DocNum.ToString() + "," +
                                item.TmpPto.ToString() + "," +
                                item.TmpNum.ToString() + ")";
                            System.Data.Odbc.OdbcCommand oCmd = new System.Data.Odbc.OdbcCommand(dbCmd, dbConn);
                            oCmd.ExecuteNonQuery();
                        }
                        dbConn.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdPPrn
        public int UpdPPrn(List<Report.enDocPrinted> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                Report.daInvPPrn oDal = new Report.daInvPPrn();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnDocPrinted/enDocPrinted";
                Flag = oDal.UpdPPrn(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
