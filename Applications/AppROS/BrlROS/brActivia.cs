using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;
using System.Data;
using EdlROS;

namespace BrlROS
{
    public class brActivia
    {
        private string RosfarRazonSocial = "DROGUERIA ROSFAR S.A.";
        private string RosfarCuit = "30698255141";
        private string RosfarCodigo = "1890";
        private string RosfarSucursal = "";
        private string MsgCodAccion = "";
        private string MsgTipoMsg = "200";
        private string MsgIdMsg = "";
        private string TrxFecha;
        private string TrxHora;
        private string TerminalNumero = "";
        //private string TerminalNumero = "60005702";

        private ar.com.activiaweb.wsconectado.WSActiviaC ws;

        public brActivia()
        {
            ws = new ar.com.activiaweb.wsconectado.WSActiviaC();
        }

        #region Transaction03S
        public string Transaction03S(string NroAfiliado)
        {
            string Msg = "";
            try
            {
                MsgCodAccion = "490220";    // 03S
                EdlROS.R_WSConectado.Mensaje oConsulta = new EdlROS.R_WSConectado.Mensaje();
                TrxFecha = Edl256.Helper.DateToYYYYMMDD(DateTime.Now);
                TrxHora = Edl256.Helper.DateToHH_MM_SS(DateTime.Now);
                TrxHora = TrxHora.Substring(0, 2) + TrxHora.Substring(3, 2);
                EdlROS.R_WSConectado.InicioTrx iniciotrx = new EdlROS.R_WSConectado.InicioTrx()
                { Fecha = TrxFecha, Hora = TrxHora };
                EdlROS.R_WSConectado.Terminal terminal = new EdlROS.R_WSConectado.Terminal() { Numero = TerminalNumero };
                EdlROS.R_WSConectado.Validador validador = new EdlROS.R_WSConectado.Validador();
                EdlROS.R_WSConectado.Prestador prestador = new EdlROS.R_WSConectado.Prestador()
                { Codigo = RosfarCodigo, Cuit = RosfarCuit, RazonSocial = RosfarRazonSocial, Sucursal = RosfarSucursal };
                EdlROS.R_WSConectado.EncabezadoMensaje encabezadoMensaje = new EdlROS.R_WSConectado.EncabezadoMensaje();
                encabezadoMensaje.CodAccion = MsgCodAccion;
                encabezadoMensaje.TipoMsg = MsgTipoMsg;
                encabezadoMensaje.IdMsg = MsgIdMsg;
                encabezadoMensaje.InicioTrx = iniciotrx;
                encabezadoMensaje.Terminal = terminal;
                encabezadoMensaje.Validador = validador;
                encabezadoMensaje.Prestador = prestador;
                oConsulta.EncabezadoMensaje = encabezadoMensaje;

                EdlROS.R_WSConectado.Beneficiario beneficiario = new EdlROS.R_WSConectado.Beneficiario();
                EdlROS.R_WSConectado.Financiador financiador = new EdlROS.R_WSConectado.Financiador();
                EdlROS.R_WSConectado.Credencial credencial = new EdlROS.R_WSConectado.Credencial() { Numero = NroAfiliado };
                EdlROS.R_WSConectado.Formulario formulario = new EdlROS.R_WSConectado.Formulario();
                EdlROS.R_WSConectado.EncabezadoReceta encabezadoReceta = new EdlROS.R_WSConectado.EncabezadoReceta();
                encabezadoReceta.Beneficiario = beneficiario;
                encabezadoReceta.Financiador = financiador;
                encabezadoReceta.Credencial = credencial;
                encabezadoReceta.Formulario = formulario;
                oConsulta.EncabezadoReceta = encabezadoReceta;

                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                XmlSerializer xsSubmit = new XmlSerializer(typeof(EdlROS.R_WSConectado.Mensaje));
                var subReq = oConsulta;
                var xml = "";
                using (var sww = new StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(sww))
                    {
                        xsSubmit.Serialize(writer, subReq, ns);
                        xml = sww.ToString();
                    }
                }
                //xml = xml.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
                Msg = ws.ExecuteFileTransaction("0000", xml);
                Msg = Msg.Replace("utf-16", "utf-8");
            }
            catch (Exception ex)
            {
                Msg = (ex.Message);
            }
            return Msg;
        }
        #endregion

        #region Transaction03R
        public string Transaction03R(string NroAfiliado, string NroReceta)
        {
            string Msg = "";
            try
            {
                MsgCodAccion = "490120";    // 03S
                EdlROS.R_WSConectado.Mensaje oConsulta = new EdlROS.R_WSConectado.Mensaje();
                TrxFecha = Edl256.Helper.DateToYYYYMMDD(DateTime.Now);
                TrxHora = Edl256.Helper.DateToHH_MM_SS(DateTime.Now);
                TrxHora = TrxHora.Substring(0, 2) + TrxHora.Substring(3, 2);
                EdlROS.R_WSConectado.InicioTrx iniciotrx = new EdlROS.R_WSConectado.InicioTrx()
                { Fecha = TrxFecha, Hora = TrxHora };
                EdlROS.R_WSConectado.Terminal terminal = new EdlROS.R_WSConectado.Terminal() { Numero = TerminalNumero };
                EdlROS.R_WSConectado.Validador validador = new EdlROS.R_WSConectado.Validador();
                EdlROS.R_WSConectado.Prestador prestador = new EdlROS.R_WSConectado.Prestador()
                { Codigo = RosfarCodigo, Cuit = RosfarCuit, RazonSocial = RosfarRazonSocial, Sucursal = RosfarSucursal };
                EdlROS.R_WSConectado.EncabezadoMensaje encabezadoMensaje = new EdlROS.R_WSConectado.EncabezadoMensaje();
                encabezadoMensaje.CodAccion = MsgCodAccion;
                encabezadoMensaje.TipoMsg = MsgTipoMsg;
                encabezadoMensaje.IdMsg = MsgIdMsg;
                encabezadoMensaje.InicioTrx = iniciotrx;
                encabezadoMensaje.Terminal = terminal;
                encabezadoMensaje.Validador = validador;
                encabezadoMensaje.Prestador = prestador;
                oConsulta.EncabezadoMensaje = encabezadoMensaje;

                EdlROS.R_WSConectado.Beneficiario beneficiario = new EdlROS.R_WSConectado.Beneficiario();
                EdlROS.R_WSConectado.Financiador financiador = new EdlROS.R_WSConectado.Financiador();
                EdlROS.R_WSConectado.Credencial credencial = new EdlROS.R_WSConectado.Credencial() { Numero = NroAfiliado };
                EdlROS.R_WSConectado.Formulario formulario = new EdlROS.R_WSConectado.Formulario() { Numero = NroReceta };
                EdlROS.R_WSConectado.EncabezadoReceta encabezadoReceta = new EdlROS.R_WSConectado.EncabezadoReceta();
                encabezadoReceta.Beneficiario = beneficiario;
                encabezadoReceta.Financiador = financiador;
                encabezadoReceta.Credencial = credencial;
                encabezadoReceta.Formulario = formulario;
                oConsulta.EncabezadoReceta = encabezadoReceta;

                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                XmlSerializer xsSubmit = new XmlSerializer(typeof(EdlROS.R_WSConectado.Mensaje));
                var subReq = oConsulta;
                var xml = "";
                using (var sww = new StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(sww))
                    {
                        xsSubmit.Serialize(writer, subReq, ns);
                        xml = sww.ToString();
                    }
                }
                //xml = xml.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
                Msg = ws.ExecuteFileTransaction("0000", xml);
                Msg = Msg.Replace("utf-16", "utf-8");
            }
            catch (Exception ex)
            {
                Msg = (ex.Message);
            }
            return Msg;
        }
        #endregion

        #region Transaction02F
        public string Transaction02F(dgRemitosOrdenes Remito, List<dgRemitoProductos> Productos)
        {
            string Msg = "";
            try
            {
                string NroAfiliado = Remito.MemberCode;
                string RecetaFecha = Remito.RecElectFec;
                string RecetaNumero = Remito.RecElectNum;

                MsgCodAccion = "290020";    // 02F
                EdlROS.F_WSConectado.Mensaje oConsulta = new EdlROS.F_WSConectado.Mensaje();
                TrxFecha = Edl256.Helper.DateToYYYYMMDD(DateTime.Now);
                TrxHora = Edl256.Helper.DateToHH_MM_SS(DateTime.Now);
                TrxHora = TrxHora.Substring(0, 2) + TrxHora.Substring(3, 2);
                EdlROS.F_WSConectado.InicioTrx iniciotrx = new EdlROS.F_WSConectado.InicioTrx()
                { Fecha = TrxFecha, Hora = TrxHora };
                EdlROS.F_WSConectado.Terminal terminal = new EdlROS.F_WSConectado.Terminal() { Numero = TerminalNumero };
                EdlROS.F_WSConectado.Validador validador = new EdlROS.F_WSConectado.Validador();
                EdlROS.F_WSConectado.Prestador prestador = new EdlROS.F_WSConectado.Prestador()
                { Codigo = RosfarCodigo, Cuit = RosfarCuit, RazonSocial = RosfarRazonSocial, Sucursal = RosfarSucursal };
                EdlROS.F_WSConectado.EncabezadoMensaje encabezadoMensaje = new EdlROS.F_WSConectado.EncabezadoMensaje();
                encabezadoMensaje.CodAccion = MsgCodAccion;
                encabezadoMensaje.TipoMsg = MsgTipoMsg;
                encabezadoMensaje.IdMsg = MsgIdMsg;
                encabezadoMensaje.InicioTrx = iniciotrx;
                encabezadoMensaje.Terminal = terminal;
                encabezadoMensaje.Validador = validador;
                encabezadoMensaje.Prestador = prestador;
                encabezadoMensaje.TrazabilidadPrestadorAdicional = Remito.Gln;
                oConsulta.EncabezadoMensaje = encabezadoMensaje;

                EdlROS.F_WSConectado.Prescriptor prescriptor = new EdlROS.F_WSConectado.Prescriptor()
                {
                    NroMatricula = Remito.PrescriptorMatricula,
                    TipoMatricula = "",
                    TipoPrescriptor = Remito.PrescriptorTipo
                };
                EdlROS.F_WSConectado.Beneficiario beneficiario = new EdlROS.F_WSConectado.Beneficiario();
                EdlROS.F_WSConectado.Financiador financiador = new EdlROS.F_WSConectado.Financiador();
                EdlROS.F_WSConectado.Credencial credencial = new EdlROS.F_WSConectado.Credencial() { Numero = NroAfiliado, Cvc2 = "000" };
                EdlROS.F_WSConectado.Formulario formulario = new EdlROS.F_WSConectado.Formulario() { Fecha = RecetaFecha, Numero = RecetaNumero };
                EdlROS.F_WSConectado.EncabezadoReceta encabezadoReceta = new EdlROS.F_WSConectado.EncabezadoReceta();

                encabezadoReceta.Prescriptor = prescriptor;
                encabezadoReceta.Beneficiario = beneficiario;
                encabezadoReceta.Financiador = financiador;
                encabezadoReceta.Credencial = credencial;
                encabezadoReceta.Formulario = formulario;
                oConsulta.EncabezadoReceta = encabezadoReceta;

                oConsulta.DetalleReceta = new EdlROS.F_WSConectado.Item[Productos.Count];
                int Item = 0;
                foreach (dgRemitoProductos item in Productos)
                {
                    Item++;
                    EdlROS.F_WSConectado.Item producto = new EdlROS.F_WSConectado.Item()
                    {
                        NroItem = Item.ToString(),
                        CodTroquel = item.Troquel,
                        CantidadSolicitada = item.Quantity.ToString(),
                        Generico = "",
                        NroTrazabilidadSerie = item.Serie,
                        NroTrazabilidadLote = item.Lote,
                        NroTrazabilidadGTIN = item.Gtin
                    };
                    oConsulta.DetalleReceta[Item - 1] = producto;
                }

                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                XmlSerializer xsSubmit = new XmlSerializer(typeof(EdlROS.F_WSConectado.Mensaje));
                var subReq = oConsulta;
                var xml = "";
                using (var sww = new StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(sww))
                    {
                        xsSubmit.Serialize(writer, subReq, ns);
                        xml = sww.ToString();
                    }
                }
                //xml = xml.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
                Msg = ws.ExecuteFileTransaction("0000", xml);
                Msg = Msg.Replace("utf-16", "utf-8");
            }
            catch (Exception ex)
            {
                Msg = (ex.Message);
            }
            return Msg;
        }
        #endregion

        #region GetAfiliados
        public List<EdlROS.enAfiliado> GetAfiliados(string UserLog)
        {
            List<EdlROS.enAfiliado> oEntities = new List<EdlROS.enAfiliado>();
            try
            {
                DalROS.daActivia oDal = new DalROS.daActivia();
                DataTable dt = oDal.GetAfiliados(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlROS.enAfiliado oEntity = new EdlROS.enAfiliado();
                    oEntity.NroAfiliado = dr["MemberCode"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region UpdTransaction03S
        public string UpdTransaction03S(List<EdlROS.enRespuesta03S> oCollection, string UserLog)
        {
            string RetVal = "";
            DalROS.daActivia oDal = new DalROS.daActivia();
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnRespuesta03S/enRespuesta03S";
                string XmlPathRecetas = XmlPath + "/Recetas/enRespuesta03SRecetas";
                string XmlPathDetalle = XmlPathRecetas + "/Detalle/enRespuesta03SRecetasDetalle";
                string XmlPathProductos = XmlPathRecetas + "/Productos/enRespuesta03RRecetasProducto";
                RetVal = oDal.UpdTransaction03S(XmlPath, XmlCollection, XmlPathRecetas, XmlPathDetalle, XmlPathProductos, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion

        #region UpdTransaction02F
        public string UpdTransaction02F(List<EdlROS.enRespuesta02F> oCollection, string UserLog)
        {
            string RetVal = "";
            DalROS.daActivia oDal = new DalROS.daActivia();
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnRespuesta02F/enRespuesta02F";
                string XmlPathRemitos = XmlPath + "/Remitos/enRespuesta02FRemitos";
                string XmlPathProductos = XmlPathRemitos + "/Productos/enRespuesta02FRemitosProducto";
                RetVal = oDal.UpdTransaction02F(XmlPath, XmlCollection, XmlPathRemitos, XmlPathProductos, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion
    }
}
