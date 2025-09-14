using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.Compras
{
    public class brDocOC
    {
        #region GetComprobantes
        public List<EdlDRO.Acreedores.enDocFactura> GetComprobantes(List<EdlDRO.Compras.cmDocOrder> Invoices)
        {
            List<EdlDRO.Acreedores.enDocFactura> Comprobantes = new List<EdlDRO.Acreedores.enDocFactura>();
            try
            {
                foreach (EdlDRO.Compras.cmDocOrder item in Invoices)
                {

                    #region Header
                    EdlDRO.Acreedores.enDocFactura Comprobante = new EdlDRO.Acreedores.enDocFactura()
                    {
                        DocID = item.DocID,
                        ComprobanteCodigo = 2,
                        ComprobanteConcepto = 0,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = "X",
                        ComprobantePuntoVenta = 1,
                        ComprobanteNumero = item.DocID,
                        FechaEmision = item.DocDate,
                        ClienteCodigo = item.SupplierID,
                        ClienteRazonSocial = item.SupplierName,
                        ClienteCondicionIva = item.IvaName,
                        ClienteCuit = item.Cuit,
                        ClienteDomicilio = item.Address,
                        ClienteLocalidad = item.CityName,
                        ClienteProvincia = item.ProvinceName,
                        ClienteCodigoPostal = item.PostalCode,
                        CondicionVenta = item.PayTypeName,
                        DiasVencimiento = item.DaysDue,
                        FormaPago = item.PayMethName,
                        DiasValores = item.DaysVal,
                        DiasEntrega=item.DaysDel,
                        ObservacionesCabecera = item.NoteHeader,
                        ObservacionesPie = item.NoteFooter,
                        DescuentoGeneral = item.DiscountG,
                        DescuentoGeneralImporte = item.AmountDiscG,
                        SubTotalDetalle = item.SumTotOrd,
                        Total = item.Amount,
                        Anulado = item.StdID == "A" ? true : false
                    };
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    #endregion

                    #region Detail
                    foreach (EdlDRO.Compras.dgOrderDetail detail in item.Detail)
                    {
                        EdlDRO.Acreedores.enFacturaDesProd det = new EdlDRO.Acreedores.enFacturaDesProd()
                        {
                            DocID = item.DocID,
                            Item = detail.Item,
                            ProductID = detail.ProductID,
                            Producto = detail.ProdDesc,
                            Laboratorio = detail.LaboratoryName,
                            Obs = detail.Note,
                            Vto = detail.ExpDate,
                            PrecioBase = detail.UnitPrice,
                            Dto1 = detail.Disc1,
                            Dto2 = detail.Disc2,
                            PrecioUnitario = detail.Price,
                            Cantidad = detail.QtyOrd
                        };
                        Comprobante.Productos.Add(det);
                    }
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
        #endregion
    }

    public class brDocPC
    {
        #region GetComprobantes
        public List<EdlDRO.Acreedores.enDocFactura> GetComprobantes(List<EdlDRO.Compras.cmDocQuoteRequest> Invoices)
        {
            List<EdlDRO.Acreedores.enDocFactura> Comprobantes = new List<EdlDRO.Acreedores.enDocFactura>();
            try
            {
                foreach (EdlDRO.Compras.cmDocQuoteRequest item in Invoices)
                {

                    #region Header
                    EdlDRO.Acreedores.enDocFactura Comprobante = new EdlDRO.Acreedores.enDocFactura()
                    {
                        DocID = item.DocID,
                        ComprobanteCodigo = 2,
                        ComprobanteConcepto = 0,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = "X",
                        ComprobantePuntoVenta = 1,
                        ComprobanteNumero = item.DocID,
                        FechaEmision = item.DocDate,
                        ClienteCodigo = item.SupplierID,
                        ClienteRazonSocial = item.SupplierName,
                        ClienteCondicionIva = item.IvaName,
                        ClienteCuit = item.Cuit,
                        ClienteDomicilio = item.Address,
                        ClienteLocalidad = item.CityName,
                        ClienteProvincia = item.ProvinceName,
                        ClienteCodigoPostal = item.PostalCode,
                        CondicionVenta = item.PayTypeName,
                        DiasVencimiento = item.DaysDue,
                        FormaPago = item.PayMethName,
                        DiasValores = item.DaysVal,
                        DiasEntrega = item.DaysDel,
                        ObservacionesCabecera = item.NoteHeader,
                        ObservacionesPie = item.NoteFooter,
                        DescuentoGeneral = item.DiscountG,
                        DescuentoGeneralImporte = item.AmountDiscG,
                        SubTotalDetalle = item.SumTotOrd,
                        Total = item.Amount,
                        Anulado = item.StdID == "A" ? true : false
                    };
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    #endregion

                    #region Detail
                    foreach (EdlDRO.Compras.dgQuoteRequestDetail detail in item.Detail)
                    {
                        EdlDRO.Acreedores.enFacturaDesProd det = new EdlDRO.Acreedores.enFacturaDesProd()
                        {
                            DocID = item.DocID,
                            Item = detail.Item,
                            ProductID = detail.ProductID,
                            Producto = detail.ProdDesc,
                            Laboratorio = detail.LaboratoryName,
                            Obs = detail.Note,
                            Vto = detail.ExpDate,
                            PrecioBase = detail.UnitPrice,
                            Dto1 = detail.Disc1,
                            Dto2 = detail.Disc2,
                            PrecioUnitario = detail.Price,
                            Cantidad = detail.QtyOrd
                        };
                        Comprobante.Productos.Add(det);
                    }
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
        #endregion
    }
}
