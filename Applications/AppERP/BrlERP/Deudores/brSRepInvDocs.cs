using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brRepInvDocs
    {
        #region RepData
        public EdlERP.Deudores.enFacturas RepData(int CustomerID,
            int InvTypeID, int SPersonID,
            int GroupID, int CustTypeID, int ProvinceID,string Doc,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            EdlERP.Deudores.enFacturas Comprobantes = new EdlERP.Deudores.enFacturas();
            try
            {
                string doc = String.IsNullOrEmpty(Doc) ? "" : Doc;
                DalERP.Deudores.daRepInvDocs oDal = new DalERP.Deudores.daRepInvDocs();
                int Rows = 0;

                #region Headers
                DataTable dtHeaders = oDal.GetDocsHeaders(CustomerID, 
                    InvTypeID, SPersonID, 
                    GroupID, CustTypeID, ProvinceID, doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                Rows = dtHeaders.Rows.Count;
                foreach (DataRow dr in dtHeaders.Rows)
                {
                    EdlERP.Deudores.enDocFactura Header = new EdlERP.Deudores.enDocFactura();
                    Header.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    Header.DetalleTipo = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    Header.ComprobanteConcepto = Bdl256.fnHelper.ConvertToInt32(dr["Concepto"]);
                    Header.ComprobanteLetra = dr["DocLet"].ToString().Trim();
                    Header.Comprobante = dr["Doc"].ToString().Trim();
                    Header.ComprobantePuntoVenta = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    Header.ComprobanteNumero = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    Header.ComprobanteCodigo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    Header.FechaEmision = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    Header.FechaVencimiento = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    Header.FechaPeriodoDesde = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerIni"]);
                    Header.FechaPeriodoHasta = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerEnd"]);
                    Header.ClienteCodigo = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    Header.ClienteRazonSocial = dr["CustomerName"].ToString().Trim();
                    Header.ClienteCondicionIva = dr["IvaName"].ToString().Trim();
                    Header.ClienteCuit = dr["Cuit"].ToString().Trim();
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
                    Header.Anulado = dr["StdID"].ToString().Trim() == "A" ? true : false;
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Header);
                    Header.CAECodificado = Header.EmpresaCUIT +
                        Edl256.Helper.StrZero(Header.ComprobanteCodigo, 3) +
                        Edl256.Helper.StrZero(Header.ComprobantePuntoVenta, 5) +
                        Header.CAE +
                        Edl256.Helper.DateToYYYYMMDD(Header.CAEFechaVencimiento);
                    string[] RetVal = Edl256.BarCodeHelper.StringToInterleaved2of5(Header.CAECodificado);
                    Header.CAECodificado = RetVal[0];
                    Header.CAECodigoBarras = RetVal[1];
                    Comprobantes.Cabecera.Add(Header);
                }
                #endregion

                if (Rows > 0)
                {
                    #region Details
                    DataTable dtDetails = oDal.GetDocsDesDetail(CustomerID,
                        InvTypeID, SPersonID,
                        GroupID, CustTypeID, ProvinceID, doc,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                    foreach (DataRow dr in dtDetails.Rows)
                    {
                        EdlERP.Deudores.enFacturaDetalle Detail = new EdlERP.Deudores.enFacturaDetalle();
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
                    DataTable dtCheques = oDal.GetDocsDesCheck(CustomerID,
                        InvTypeID, SPersonID,
                        GroupID, CustTypeID, ProvinceID, doc,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                    foreach (DataRow dr in dtCheques.Rows)
                    {
                        EdlERP.Deudores.enFacturaDesCheck Cheque = new EdlERP.Deudores.enFacturaDesCheck();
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

                    #region TaxBook
                    DataTable dtTaxBook = oDal.GetDocsTaxBook(CustomerID,
                        InvTypeID, SPersonID,
                        GroupID, CustTypeID, ProvinceID, doc,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                    foreach (DataRow dr in dtTaxBook.Rows)
                    {
                        EdlERP.Deudores.enFacturaTributo Tributo = new EdlERP.Deudores.enFacturaTributo();
                        Tributo.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        Tributo.Descripcion = dr["TaxName"].ToString().Trim();
                        Tributo.Observaciones = "";
                        Tributo.BaseImponible = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                        Tributo.Alicuota = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                        Tributo.Importe = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                        Comprobantes.Tributos.Add(Tributo);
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
    }
}
