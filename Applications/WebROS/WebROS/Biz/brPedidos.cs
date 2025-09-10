using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using WebROS.Classes;
using WebROS.Resources;

namespace WebROS.Biz
{
    public class brPedidos
    {
        #region UpdSolicitarPedidos
        public string UpdSolicitarPedidos(Models.enDocPedido oEntity)
        {
            string XmlRetVal = "";
            List<Models.RespuestaPedido> oCollection = new List<Models.RespuestaPedido>();
            try
            {
                string XmlEntity = xmlHelpers.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Renglones/enPedidoRenglon";

                List<enParametro> lParams = new List<enParametro>()
                                        {
                                            new enParametro("@XmlPath", XmlPath),
                                            new enParametro("@XmlEntity", XmlEntity),
                                            new enParametro("@XmlPathDetail", XmlPathDetail),
                                        };

                DataTable dt = DBDatos.ListarDataTable("[igm].[uspUpdSolicitudPedidos]", lParams);
                DataView dv = dt.DefaultView;
                dv.Sort = "NumeroPedido";
                DataTable dx = dv.ToTable();
                Models.RespuestaPedido oPedido = new Models.RespuestaPedido();
                List<Models.RespuestaPedidoRenglon> oRenglones = new List<Models.RespuestaPedidoRenglon>();
                foreach (DataRow dr in dx.Rows)
                {
                    int NumeroPedido = Convert.ToInt32(dr["NumeroPedido"]);
                    bool IsFound = false;
                    foreach (Models.RespuestaPedido item in oCollection.Where(x => x.NumeroPedido == NumeroPedido))
                    {
                        IsFound = true;
                    }
                    if (!IsFound)
                    {
                        setRespuestaPedidos(oCollection, oPedido, oRenglones);
                        oPedido = new Models.RespuestaPedido();
                        oPedido.NumeroPedido = Convert.ToInt32(dr["NumeroPedido"]);
                        oPedido.EstadoCliente = Convert.ToInt32(dr["IdEstadoCliente"]);
                        oPedido.NumeroComprobante = dr["NumeroComprobanteRemito"].ToString().Trim();
                        oPedido.NumeroReferencia = dr["NumeroReferencia"].ToString().Trim();
                        oPedido.FechaEntrega = ((DateTime)Helpers.GetValueSafely<DateTime>(dr, "FechaEntrega")).ToString("yyyyMMdd");
                        oPedido.YaSolicitado = Convert.ToInt32(dr["YaSolicitado"]);
                        oPedido.EstadoPedido = new Models.RespuestaEstadoPedido()
                        {
                            Codigo = Convert.ToInt32(dr["CodigoEstado"]),
                            MotivoRechazo = Convert.ToInt32(dr["IdMotivoRechazo"]),
                            DescripcionRechazo = dr["DescripcionMotivoRechazo"].ToString().Trim()
                        };
                        oRenglones.Clear();
                    }
                    Models.RespuestaPedidoProducto oProducto = new Models.RespuestaPedidoProducto();
                    oProducto.CodigoAlfabeta = Convert.ToInt32(dr["CodigoAlfaBeta"]);
                    oProducto.CodigoBarras = dr["CodigoBarras"].ToString().Trim();
                    oProducto.Troquel = dr["Troquel"].ToString().Trim();
                    oProducto.Nombre = dr["Producto"].ToString().Trim();
                    Models.RespuestaPedidoRenglon oRenglon = new Models.RespuestaPedidoRenglon();
                    oRenglon.Producto = oProducto;
                    oRenglon.NumeroRenglon = Convert.ToInt32(dr["NumeroRenglon"]);
                    oRenglon.NumeroReferencia = (int)Helpers.GetValueSafely<int>(dr, "NumeroReferenciaRenglon");
                    oRenglon.CantidadFacturada = (int)Helpers.GetValueSafely<int>(dr, "CantidadFacturada");
                    oRenglon.CantidadEnFalta = (int)Helpers.GetValueSafely<int>(dr, "CantidadEnFalta");
                    oRenglon.CantidadEnConflicto = (int)Helpers.GetValueSafely<int>(dr, "CantidadEnConflicto");
                    oRenglon.MotivoConflicto = (int)Helpers.GetValueSafely<int>(dr, "MotivoConflicto");
                    oRenglones.Add(oRenglon);
                }
                setRespuestaPedidos(oCollection, oPedido, oRenglones);
                //XmlRetVal = xmlHelpers.SerializeObjectToXML(oCollection);
                XmlRetVal = xmlHelpers.SerializeObjectToXML(oCollection[0]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return XmlRetVal;
        }
        #endregion

        #region GetRespuestaPedidos
        public string GetRespuestaPedidos(Models.enDocPedido oEntity)
        {
            string XmlRetVal = "";
            List<Models.RespuestaPedido> oCollection = new List<Models.RespuestaPedido>();
            try
            {
                string XmlEntity = xmlHelpers.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;

                List<enParametro> lParams = new List<enParametro>()
                                        {
                                            new enParametro("@XmlPath", XmlPath),
                                            new enParametro("@XmlEntity", XmlEntity),
                                        };
                DataTable dt = DBDatos.ListarDataTable("[igm].[uspGetRespuestaPedidos]", lParams);
                DataView dv = dt.DefaultView;
                dv.Sort = "NumeroPedido";
                DataTable dx = dv.ToTable();
                Models.RespuestaPedido oPedido = new Models.RespuestaPedido();
                List<Models.RespuestaPedidoRenglon> oRenglones = new List<Models.RespuestaPedidoRenglon>();
                foreach (DataRow dr in dx.Rows)
                {
                    int NumeroPedido = Convert.ToInt32(dr["NumeroPedido"]);
                    bool IsFound = false;
                    foreach (Models.RespuestaPedido item in oCollection.Where(x => x.NumeroPedido == NumeroPedido))
                    {
                        IsFound = true;
                    }
                    if (!IsFound)
                    {
                        setRespuestaPedidos(oCollection, oPedido, oRenglones);
                        oPedido = new Models.RespuestaPedido();
                        oPedido.NumeroPedido = Convert.ToInt32(dr["NumeroPedido"]);
                        oPedido.EstadoCliente = Convert.ToInt32(dr["IdEstadoCliente"]);
                        oPedido.NumeroComprobante = dr["NumeroComprobanteRemito"].ToString().Trim();
                        oPedido.NumeroReferencia = dr["NumeroReferencia"].ToString().Trim();
                        oPedido.FechaEntrega = ((DateTime)Helpers.GetValueSafely<DateTime>(dr, "FechaEntrega")).ToString("yyyyMMdd");
                        oPedido.YaSolicitado = Convert.ToInt32(dr["YaSolicitado"]);
                        oPedido.EstadoPedido = new Models.RespuestaEstadoPedido()
                        {
                            Codigo = Convert.ToInt32(dr["CodigoEstado"]),
                            MotivoRechazo = Convert.ToInt32(dr["IdMotivoRechazo"]),
                            DescripcionRechazo = dr["DescripcionMotivoRechazo"].ToString().Trim()
                        };
                        oRenglones.Clear();
                    }
                    Models.RespuestaPedidoProducto oProducto = new Models.RespuestaPedidoProducto();
                    oProducto.CodigoAlfabeta = Convert.ToInt32(dr["CodigoAlfaBeta"]);
                    oProducto.CodigoBarras = dr["CodigoBarras"].ToString().Trim();
                    oProducto.Troquel = dr["Troquel"].ToString().Trim();
                    oProducto.Nombre = dr["Producto"].ToString().Trim();
                    Models.RespuestaPedidoRenglon oRenglon = new Models.RespuestaPedidoRenglon();
                    oRenglon.Producto = oProducto;
                    oRenglon.NumeroRenglon = Convert.ToInt32(dr["NumeroRenglon"]);
                    oRenglon.NumeroReferencia = (int)Helpers.GetValueSafely<int>(dr, "NumeroReferencia");
                    oRenglon.NumeroReferenciaRenglon = (int)Helpers.GetValueSafely<int>(dr, "NumeroReferenciaRenglon");
                    oRenglon.CantidadFacturada = (int)Helpers.GetValueSafely<int>(dr, "CantidadFacturada");
                    oRenglon.CantidadEnFalta = (int)Helpers.GetValueSafely<int>(dr, "CantidadEnFalta");
                    oRenglon.CantidadEnConflicto = (int)Helpers.GetValueSafely<int>(dr, "CantidadEnConflicto");
                    oRenglon.MotivoConflicto = (int)Helpers.GetValueSafely<int>(dr, "MotivoConflicto");
                    oRenglon.FechaEntrega = ((DateTime)Helpers.GetValueSafely<DateTime>(dr, "FechaEntrega")).ToString("yyyyMMdd");
                    oRenglones.Add(oRenglon);
                }
                setRespuestaPedidos(oCollection, oPedido, oRenglones);
                //XmlRetVal = xmlHelpers.SerializeObjectToXML(oCollection);
                XmlRetVal = xmlHelpers.SerializeObjectToXML(oCollection[0]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return XmlRetVal;
        }
        #endregion

        #region setRespuestaPedidos
        private void setRespuestaPedidos(List<Models.RespuestaPedido> oCollection,
            Models.RespuestaPedido oPedido, List<Models.RespuestaPedidoRenglon> oRenglones)
        {
            if (oPedido.NumeroPedido > 0)
            {
                oPedido.Renglones = new Models.RespuestaPedidoRenglones();
                oPedido.Renglones.Renglon = new Models.RespuestaPedidoRenglon[oRenglones.Count];
                int index = 0;
                foreach (Models.RespuestaPedidoRenglon item in oRenglones)
                {
                    oPedido.Renglones.Renglon[index] = item;
                    index++;
                }
                oCollection.Add(oPedido);
            }
        }
        #endregion

        #region GetDatosFacturacion
        public string GetDatosFacturacion(Models.enDocDatosFacturacion oEntity)
        {
            string XmlRetVal = "";
            Models.RespuestaDatosFacturacion oRespuesta = new Models.RespuestaDatosFacturacion();
            oRespuesta.CodigoCliente = oEntity.CodigoCliente;
            try
            {
                string XmlEntity = xmlHelpers.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Pedidos/enDatosFacturacionPedido";

                List<enParametro> lParams = new List<enParametro>()
                                        {
                                            new enParametro("@XmlPath", XmlPath),
                                            new enParametro("@XmlEntity", XmlEntity),
                                            new enParametro("@XmlPathDetail", XmlPathDetail),
                                        };

                DataTable dt = DBDatos.ListarDataTable("[igm].[uspGetDatosFacturacion]", lParams);
                if (dt.Rows.Count > 0)
                {
                    DataView dv = dt.DefaultView;
                    dv.Sort = "NumeroPedido";
                    DataTable dx = dv.ToTable();
                    int PedidosCount = 0;
                    int NroPedido = 0;
                    foreach (DataRow dr in dx.Rows)
                    {
                        if (NroPedido != Convert.ToInt32(dr["NumeroPedido"]))
                        {
                            NroPedido = Convert.ToInt32(dr["NumeroPedido"]);
                            PedidosCount++;
                        }
                    }
                    oRespuesta.Pedidos = new Models.RespuestaDatosFacturacionPedidos();
                    oRespuesta.Pedidos.Pedido = new Models.RespuestaDatosFacturacionPedido[PedidosCount];
                    int IndexPedido = 0;
                    Models.RespuestaDatosFacturacionPedido oPedido = new Models.RespuestaDatosFacturacionPedido();
                    List<Models.RespuestaDatosFacturacionRenglon> oRenglones = new List<Models.RespuestaDatosFacturacionRenglon>();
                    foreach (DataRow dr in dx.Rows)
                    {
                        int NumeroPedido = Convert.ToInt32(dr["NumeroPedido"]);
                        if (oPedido.NumeroPedido > 0 & oPedido.NumeroPedido != NumeroPedido)
                        {
                            setRespuestaDatosFacturacion(oRespuesta, IndexPedido, oPedido, oRenglones);
                            oPedido = new Models.RespuestaDatosFacturacionPedido();
                            oRenglones.Clear();
                            IndexPedido++;
                        }
                        oPedido.NumeroPedido = Convert.ToInt32(dr["NumeroPedido"]);
                        oPedido.NumeroReferencia = dr["NumeroReferencia"].ToString().Trim();
                        oPedido.EstadoPedido = Convert.ToInt32(dr["EstadoPedido"]);
                        Models.RespuestaDatosFacturacionRenglon oRenglon = new Models.RespuestaDatosFacturacionRenglon();
                        Models.RespuestaDatosFacturacionProducto oProducto = new Models.RespuestaDatosFacturacionProducto();
                        oProducto.CodigoAlfabeta = Convert.ToInt32(dr["CodigoAlfaBeta"]);
                        oProducto.CodigoBarras = dr["CodigoBarras"].ToString().Trim();
                        oProducto.Troquel = dr["Troquel"].ToString().Trim();
                        oRenglon.Producto = oProducto;
                        Models.RespuestaDatosFacturacionFacturacion oFacturacion = new Models.RespuestaDatosFacturacionFacturacion();
                        oFacturacion.NumeroComprobante = dr["NumeroComprobanteFactura"].ToString().Trim();
                        //oFacturacion.FechaComprobante = ((DateTime)Helpers.GetValueSafely<DateTime>(dr, "FechaFactura")).ToString("yyyyMMdd");
                        oFacturacion.FechaComprobante = ((DateTime)Helpers.GetValueSafely<DateTime>(dr, "FechaFactura")).ToString("yyyy-MM-ddTHH:mm:ss.fffffff");
                        oFacturacion.CantidadFacturada = (int)Helpers.GetValueSafely<int>(dr, "CantidadFacturada");
                        oFacturacion.PrecioFacturado = (decimal)Helpers.GetValueSafely<decimal>(dr, "PrecioFacturado");
                        oFacturacion.CantidadEnFalta = (int)Helpers.GetValueSafely<int>(dr, "CantidadEnFalta");
                        oFacturacion.CantidadEnConflicto = (int)Helpers.GetValueSafely<int>(dr, "CantidadEnConflicto");
                        oFacturacion.MotivoConflicto = (int)Helpers.GetValueSafely<int>(dr, "MotivoConflicto");
                        oRenglon.NumeroRenglon = (int)Helpers.GetValueSafely<int>(dr, "NumeroRenglon");
                        oFacturacion.ImporteNetoRenglon = (decimal)Helpers.GetValueSafely<decimal>(dr, "ImporteNetoRenglon");
                        oFacturacion.ImporteTotalRenglon = (decimal)Helpers.GetValueSafely<decimal>(dr, "ImporteTotalRenglon");
                        oRenglon.Facturacion = oFacturacion;
                        oRenglones.Add(oRenglon);
                    }
                    setRespuestaDatosFacturacion(oRespuesta, IndexPedido, oPedido, oRenglones);
                }
                XmlRetVal = xmlHelpers.SerializeObjectToXML(oRespuesta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return XmlRetVal;
        }
        #endregion

        #region setRespuestaDatosFacturacion
        private void setRespuestaDatosFacturacion(Models.RespuestaDatosFacturacion oRespuesta, int IndexPedido,
            Models.RespuestaDatosFacturacionPedido oPedido, List<Models.RespuestaDatosFacturacionRenglon> oRenglones)
        {
            if (oPedido.NumeroPedido > 0)
            {
                oPedido.Renglones = new Models.RespuestaDatosFacturacionRenglones();
                oPedido.Renglones.Renglon = new Models.RespuestaDatosFacturacionRenglon[oRenglones.Count];
                int index = 0;
                foreach (Models.RespuestaDatosFacturacionRenglon item in oRenglones)
                {
                    oPedido.Renglones.Renglon[index] = item;
                    index++;
                }
                oRespuesta.Pedidos.Pedido[IndexPedido] = oPedido;
            }
        }
        #endregion

        #region GetConsultaDisponibilidad
        public string GetConsultaDisponibilidad(Models.enDocConsultaDisponibilidad oEntity)
        {
            string XmlRetVal = "";
            Models.RespuestaConsultaDisponibilidadProductos oRespuesta = new Models.RespuestaConsultaDisponibilidadProductos();
            oRespuesta.CodigoCliente = oEntity.CodigoCliente;
            try
            {
                string XmlEntity = xmlHelpers.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Renglones/enConsultaDisponibilidadRenglon";

                List<enParametro> lParams = new List<enParametro>()
                                        {
                                            new enParametro("@XmlPath", XmlPath),
                                            new enParametro("@XmlEntity", XmlEntity),
                                            new enParametro("@XmlPathDetail", XmlPathDetail),
                                        };

                DataTable dt = DBDatos.ListarDataTable("[igm].[uspGetConsultaDisponibilidad]", lParams);

                if (dt.Rows.Count > 0)
                {
                    oRespuesta.Renglones = new Models.RespuestaConsultaDisponibilidadProductosRenglones();
                    oRespuesta.Renglones.Renglon = new Models.RespuestaConsultaDisponibilidadProductosRenglon[dt.Rows.Count];
                    int index = 0;
                    foreach (DataRow dr in dt.Rows)
                    {
                        oRespuesta.CodigoFacturacion = Convert.ToInt32(dr["CodigoFacturacion"]);
                        Models.RespuestaConsultaDisponibilidadProductosProducto oProducto = new Models.RespuestaConsultaDisponibilidadProductosProducto();
                        oProducto.CodigoAlfabeta = Convert.ToInt32(dr["CodigoAlfaBeta"]);
                        oProducto.CodigoBarras = dr["CodigoBarras"].ToString().Trim();
                        oProducto.Troquel = dr["Troquel"].ToString().Trim();
                        oProducto.Nombre = dr["Producto"].ToString().Trim();
                        Models.RespuestaConsultaDisponibilidadProductosRenglon oRenglon = new Models.RespuestaConsultaDisponibilidadProductosRenglon();
                        oRenglon.Producto = oProducto;
                        oRenglon.CantidadDisponible = Convert.ToInt32(dr["CantidadDisponible"]);
                        oRenglon.PrecioAFacturar = Convert.ToDecimal(dr["PrecioAFacturar"]);
                        oRenglon.ConfirmacionDisponibilidad = Convert.ToInt32(dr["IdDisponibilidad"]);
                        oRespuesta.Renglones.Renglon[index] = oRenglon;
                        index++;
                    }
                }
                XmlRetVal = xmlHelpers.SerializeObjectToXML(oRespuesta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return XmlRetVal;
        }
        #endregion

    }
}