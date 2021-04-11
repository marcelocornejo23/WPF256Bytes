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
        public List<EdlDRO.Ventas.enDocRemito> GetComprobantes(List<EdlDRO.Ventas.cmDocDispatchNote> DispacthNote)
        {
            List<EdlDRO.Ventas.enDocRemito> Comprobantes = new List<EdlDRO.Ventas.enDocRemito>();
            try
            {
                foreach (EdlDRO.Ventas.cmDocDispatchNote item in DispacthNote)
                {
                    #region Header
                    EdlDRO.Ventas.enDocRemito Comprobante = new EdlDRO.Ventas.enDocRemito()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        FechaEmision = item.DocDate,
                        EntidadCodigo = item.CustomerID,
                        Entidad = item.CustomerName,
                        EntidadCuit = item.Cuit,
                        EntidadLocalidad = item.CityName,
                        EntidadProvincia = item.ProvCode,
                        EntidadTipo = "C",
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
