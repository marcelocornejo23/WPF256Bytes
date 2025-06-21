using System;
using WebROS.Biz;
using WebROS.Classes;
using WebROS.Models;

namespace WebROS
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
    // NOTE: para iniciar el Cliente de prueba WCF para probar este servicio, seleccione Service1.svc o Service1.svc.cs en el Explorador de soluciones e inicie la depuración.
    public class WSPedidos : IWSPedidos
    {
        #region SolicitarPedidoPrueba
        public Pedido SolicitarPedidoPrueba(string Valor)
        {
            if (Valor == "1")
            {
                return new Pedido() { NroPedido = 1, Fecha = new DateTime(2024, 12, 1) };
            }
            else if (Valor == "2")
            {
                return new Pedido() { NroPedido = 2, Fecha = new DateTime(2024, 12, 2) };
            }
            else if (Valor == "3")
            {
                return new Pedido() { NroPedido = 3, Fecha = new DateTime(2024, 12, 3) };
            }
            else
            {
                return new Pedido() { Error = "Pedido no encontrado." };
            }
        }
        #endregion //SolicitarPedidoPrueba

        #region SolicitarPedido
        public string SolicitarPedido(string solicitud)
        {
            string RetVal = "";
            try
            {
                solicitud = xmlHelpers.RemoveXmlns(solicitud);
                SolicitudPedido obj = xmlHelpers.DeserializeXMLToObject<SolicitudPedido>(solicitud);
                enDocPedido Pedido = new enDocPedido()
                {
                    NumeroPedido = obj.NumeroPedido,
                    CodigoCliente = obj.CodigoCliente,
                    CodigoFacturacion = obj.CodigoFacturacion,
                    CodigoConvenio = obj.CodigoConvenio,
                    CriterioReposicion = obj.CriterioReposicion,
                    TipoPedido = obj.TipoPedido,
                    TipoEnvio = obj.TipoEnvio
                };

                foreach (SolicitudPedidoRenglon item in obj.Renglones.Renglon)
                {
                    Pedido.Renglones.Add(new enPedidoRenglon()
                    {
                        NumeroPedido = obj.NumeroPedido,
                        NumeroRenglon = item.NumeroRenglon,
                        CodigoAlfaBeta = item.Producto.CodigoAlfabeta,
                        CodigoBarras = item.Producto.CodigoBarras,
                        Troquel = item.Producto.Troquel,
                        PrecioPublico = item.Producto.PrecioPublico,
                        PrecioReferencia = item.Producto.PrecioReferencia,
                        CantidadPedida = item.Cantidad,
                        AutorizacionNumero = item.Autorizacion.NumeroAutorizacion,
                        AutorizacionNumeroRenglon = item.Autorizacion.RenglonAutorizacion
                    });
                }

                brPedidos oBiz = new brPedidos();
                RetVal = oBiz.UpdSolicitarPedidos(Pedido);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return RetVal;
        }
        #endregion

        #region SolicitarRespuestaPedido
        public string SolicitarRespuestaPedido(string solicitud)
        {
            string RetVal = "";
            try
            {
                solicitud = xmlHelpers.RemoveXmlns(solicitud);
                SolicitudPedido obj = xmlHelpers.DeserializeXMLToObject<SolicitudPedido>(solicitud);
                enDocPedido Pedido = new enDocPedido()
                {
                    NumeroPedido = obj.NumeroPedido,
                    CodigoCliente = obj.CodigoCliente,
                    CodigoFacturacion = obj.CodigoFacturacion,
                    CodigoConvenio = obj.CodigoConvenio,
                    CriterioReposicion = obj.CriterioReposicion,
                    TipoPedido = obj.TipoPedido,
                    TipoEnvio = obj.TipoEnvio
                };
                brPedidos oBiz = new brPedidos();
                RetVal = oBiz.GetRespuestaPedidos(Pedido);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region SolicitarDatosFacturacion
        public string SolicitarDatosFacturacion(string solicitud)
        {
            string RetVal = "";
            try
            {
                solicitud = xmlHelpers.RemoveXmlns(solicitud);
                SolicitudDatosFacturacion obj = xmlHelpers.DeserializeXMLToObject<SolicitudDatosFacturacion>(solicitud);
                enDocDatosFacturacion DatosFacturacion = new enDocDatosFacturacion()
                {
                    CodigoCliente = obj.CodigoCliente,
                    CodigoFacturacion = obj.CodigoFacturacion
                };
                foreach (SolicitudDatosFacturacionPedido item in obj.Pedidos.Pedido)
                {
                    DatosFacturacion.Pedidos.Add(new enDatosFacturacionPedido()
                    {
                        NumeroPedido = item.NumeroPedido,
                        NumeroReferencia = item.NumeroReferencia
                    });
                }
                brPedidos oBiz = new brPedidos();
                RetVal = oBiz.GetDatosFacturacion(DatosFacturacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region ConsultarDisponibilidadProductos
        public string ConsultarDisponibilidadProductos(string solicitud)
        {
            string RetVal = "";
            try
            {
                solicitud = xmlHelpers.RemoveXmlns(solicitud);
                solicitud = solicitud.Replace("<CodigoCliente />", "<CodigoCliente>0</CodigoCliente>");
                SolicitudConsultaDisponibilidadProductos obj = xmlHelpers.DeserializeXMLToObject<SolicitudConsultaDisponibilidadProductos>(solicitud);
                enDocConsultaDisponibilidad ConsultaDisponibilidadProducto = new enDocConsultaDisponibilidad()
                {
                    CodigoCliente = obj.CodigoCliente
                };
                foreach (SolicitudConsultaDisponibilidadProductosRenglon item in obj.Renglones.Renglon)
                {
                    ConsultaDisponibilidadProducto.Renglones.Add(new enConsultaDisponibilidadRenglon()
                    {
                        CodigoAlfaBeta = item.Producto.CodigoAlfabeta,
                        CodigoBarras = item.Producto.CodigoBarras,
                        Troquel = item.Producto.Troquel,
                        Cantidad = item.Cantidad
                    });
                }
                brPedidos oBiz = new brPedidos();
                RetVal = oBiz.GetConsultaDisponibilidad(ConsultaDisponibilidadProducto);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}