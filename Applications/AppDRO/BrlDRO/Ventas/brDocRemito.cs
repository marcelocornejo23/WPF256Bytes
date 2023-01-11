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
        #region Imprime Pack Sin Detallar Series
        public List<EdlDRO.enDocRemito> GetComprobantes(List<EdlDRO.Ventas.rgDocDispatchNote> DispacthNote)
        {
            List<EdlDRO.enDocRemito> Comprobantes = new List<EdlDRO.enDocRemito>();
            try
            {
                foreach (EdlDRO.Ventas.rgDocDispatchNote item in DispacthNote)
                {
                    #region Header
                    EdlDRO.enDocRemito Comprobante = new EdlDRO.enDocRemito()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        ComprobanteCodigo = 91,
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
                        EdlDRO.enRemitoDesProd det = new EdlDRO.enRemitoDesProd()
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
        #endregion

        #region Imprime Series sin Detallar Pack
        public List<EdlDRO.enDocRemito> GetComprobantes(List<EdlDRO.Ventas.rgDocDispatchNote> DispacthNote, string UserLog)
        {
            List<EdlDRO.enDocRemito> Comprobantes = new List<EdlDRO.enDocRemito>();
            try
            {
                foreach (EdlDRO.Ventas.rgDocDispatchNote item in DispacthNote)
                {
                    #region Header
                    EdlDRO.enDocRemito Comprobante = new EdlDRO.enDocRemito()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        ComprobanteCodigo = 91,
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

                    #region Series
                    bool FlagPack = false;
                    item.Series.Clear();
                    foreach (EdlDRO.Ventas.dgDispatchNoteDetail detail in item.Detail)
                    {
                        if (detail.PackID != 0)
                        {
                            FlagPack = true;
                            brCrudProdPacks oBrPack = new brCrudProdPacks();
                            Edl256.FullObservableCollection<EdlDRO.dgProdPackSerie> oCollection = new Edl256.FullObservableCollection<EdlDRO.dgProdPackSerie>();
                            oBrPack.GetSeries(oCollection, detail.PackID, UserLog);
                            foreach (EdlDRO.dgProdPackSerie ites in oCollection.OrderBy(x => x.TraceCode))
                            {
                                EdlDRO.Ventas.dgDispatchNoteDetail serie = new EdlDRO.Ventas.dgDispatchNoteDetail()
                                {
                                    DocID = item.DocID,
                                    Item = detail.Item,
                                    ProductID = detail.ProductID,
                                    ProductName = detail.ProductName,
                                    Detail = detail.Detail,
                                    LaboratoryName = detail.LaboratoryName,
                                    Note = detail.Note,
                                    Batch = detail.Batch,
                                    ExpDate = detail.ExpDate,
                                    Quantity = ites.UnitItem,
                                    TraceCode = ites.TraceCode,
                                    SerialID = ites.SerialID
                                };
                                item.Series.Add(serie);
                            }
                        }
                        else
                        {
                            item.Series.Add(detail);
                        }
                    }
                    #endregion

                    #region Detail
                    int Item = 0;
                    foreach (EdlDRO.Ventas.dgDispatchNoteDetail detail in item.Series.OrderBy(x => x.Item))
                    {
                        Item++;
                        EdlDRO.enRemitoDesProd det = new EdlDRO.enRemitoDesProd()
                        {
                            DocID = item.DocID,
                            Item = FlagPack ? Item : detail.Item,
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
        #endregion
    }
}
