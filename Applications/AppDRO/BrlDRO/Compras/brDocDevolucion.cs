using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.Compras
{
    public class brDocDevolucion
    {
        public List<EdlDRO.enDocRemito> GetComprobantes(List<EdlDRO.Compras.cmDocDevolution> DispacthNote)
        {
            List<EdlDRO.enDocRemito> Comprobantes = new List<EdlDRO.enDocRemito>();
            try
            {
                foreach (EdlDRO.Compras.cmDocDevolution item in DispacthNote)
                {
                    #region Header
                    EdlDRO.enDocRemito Comprobante = new EdlDRO.enDocRemito()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        FechaEmision = item.DocDate,
                        EntidadCodigo = item.SupplierID,
                        Entidad = item.SupplierName,
                        EntidadCuit = item.Cuit,
                        EntidadLocalidad = item.CityName,
                        EntidadProvincia = item.ProvCode,
                        EntidadTipo = "P",
                        AgenteCodigo = item.AgentID,
                        Agente = item.AgentName,
                        AgenteGln = item.AgentGln,
                        AgenteDomicilio = item.AgentAddress,
                        AgenteLocalidad = item.AgentCityName,
                        AgenteProvincia = item.AgentProvCode,
                        AgenteCodigoPostal = item.AgentPostalCode,
                        Transporte = item.CarrierName,
                        ObservacionesCabecera = item.NoteHeader,
                        ObservacionesPie = item.NoteFooter,
                        CAE = item.Cai,
                        CAEFechaVencimiento = item.CaiExp,
                        DetalleTipo = 0,
                        ObsAdicionales1 = item.ObsAdicionales1,
                        ObsAdicionales2 = item.ObsAdicionales2,
                        ObsAdicionales3 = item.ObsAdicionales3,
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
                    #endregion

                    #region Detail
                    if (item.Detail.Count > 1)
                    {
                        if (item.Detail[0].Item == 0)
                        {
                            item.ItemsList();
                        }
                    }
                    foreach (EdlDRO.Compras.dgDevolutionDetail detail in item.Detail.OrderBy(x => x.Item))
                    {
                        EdlDRO.enRemitoDesProd det = new EdlDRO.enRemitoDesProd()
                        {
                            DocID = item.DocID,
                            Item = detail.Item,
                            ProductID = detail.ProductID,
                            Producto = detail.ProdDesc,
                            Laboratorio = detail.LaboratoryName,
                            Obs = "",
                            Lote = detail.Batch,
                            Vto = detail.ExpDate,
                            Cantidad = detail.Quantity,
                            Serie = detail.TraceGS1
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
