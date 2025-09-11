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
        public List<EdlDRO.Deudores.enDocFactura> GetComprobantes(List<EdlDRO.Compras.cmDocOrder> Invoices)
        {
            List<EdlDRO.Deudores.enDocFactura> Comprobantes = new List<EdlDRO.Deudores.enDocFactura>();
            try
            {
                foreach (EdlDRO.Compras.cmDocOrder item in Invoices)
                {

                    #region Header
                    EdlDRO.Deudores.enDocFactura Comprobante = new EdlDRO.Deudores.enDocFactura()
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
                        //ClienteCondicionIva = item.IvaName,
                        //ClienteCuit = item.Cuit,
                        //ClienteDomicilio = item.Address,
                        ClienteLocalidad = item.CityName,
                        //ClienteProvincia = item.ProvinceName,
                        //ClienteCodigoPostal = item.PostalCode,
                        //CondicionVenta = item.PayTypeName,
                        //FormaPago = item.PayMethName,
                        DiasValores = item.DaysVal,
                        //ObservacionesCabecera = item.NoteHeader,
                        //ObservacionesPie = item.NoteFooter,
                        //DescuentoImporte1 = item.AmountDisc1,
                        //DescuentoImporte2 = item.AmountDisc2,
                        DescuentoGeneral = item.DiscountG,
                        DescuentoGeneralImporte = item.AmountDiscG,
                        //SubTotalDetalle = item.SubTotal + item.AmountDisc1 + item.AmountDisc2 + item.AmountDiscG,
                        Total = item.Amount,
                        Anulado = item.StdID == "A" ? true : false
                    };
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    #endregion

                    #region Detail
                    foreach (EdlDRO.Compras.dgOrderDetail detail in item.Detail)
                    {
                        EdlDRO.Deudores.enFacturaDesProd det = new EdlDRO.Deudores.enFacturaDesProd()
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
    }
}
