using Edl256.Srv;
using EdlROS;
using EdlROS.Xml03S;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Serialization;

namespace AppROS
{
    public partial class ucTesting0 : Wpf256.bcChildWindow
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
        private string TerminalNumero = "60005702";

        private ar.com.activiaweb.wsconectado.WSActiviaC ws;
        public ucTesting0()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ws = new ar.com.activiaweb.wsconectado.WSActiviaC();
        }
        #endregion

        #region btnTransaction03S
        private void btnTransaction03S_Click(object sender, RoutedEventArgs e)
        {
            List<EdlROS.enRespuesta03S> Respuestas03S = new List<EdlROS.enRespuesta03S>();
            string Msg = "";
            try
            {
                BrlROS.brActivia oBiz = new BrlROS.brActivia();
                List<EdlROS.enAfiliado> colAfiliados = oBiz.GetAfiliados(Wpf256.bcApplication._UserLog);
                foreach (EdlROS.enAfiliado item in colAfiliados)
                {
                    Msg = oBiz.Transaction03S(item.NroAfiliado);
                    MessageBox.Show(Msg, item.NroAfiliado);
                    EdlROS.Xml03S.Mensaje xmlMensaje = Bdl256.bdHelper.DeserializeXMLToObject<EdlROS.Xml03S.Mensaje>(Msg);
                    EdlROS.Xml03S.MensajeEncabezadoMensaje Mensaje = new EdlROS.Xml03S.MensajeEncabezadoMensaje();
                    Mensaje = (EdlROS.Xml03S.MensajeEncabezadoMensaje)xmlMensaje.Items[0];
                    EdlROS.enRespuesta03S Respuesta = new EdlROS.enRespuesta03S();
                    if (Mensaje != null) 
                    {
                        EdlROS.Xml03S.MensajeEncabezadoMensajeInicioTrx[] InicioTrx = new EdlROS.Xml03S.MensajeEncabezadoMensajeInicioTrx[1];
                        InicioTrx = Mensaje.InicioTrx;
                        EdlROS.Xml03S.MensajeEncabezadoMensajeTerminal[] Terminal = new EdlROS.Xml03S.MensajeEncabezadoMensajeTerminal[1];
                        Terminal = Mensaje.Terminal;
                        EdlROS.Xml03S.MensajeEncabezadoMensajeValidador[] Validador=new EdlROS.Xml03S.MensajeEncabezadoMensajeValidador[1];
                        Validador = Mensaje.Validador;
                        EdlROS.Xml03S.MensajeEncabezadoMensajePrestador[] Prestador=new EdlROS.Xml03S.MensajeEncabezadoMensajePrestador[1]; 
                        Prestador= Mensaje.Prestador;
                        EdlROS.Xml03S.MensajeEncabezadoMensajeRta[] Rta = new EdlROS.Xml03S.MensajeEncabezadoMensajeRta[1];
                        Rta = Mensaje.Rta;
                        Respuesta.Fecha = InicioTrx[0].Fecha;
                        Respuesta.Hora = InicioTrx[0].Hora;
                        Respuesta.PrestadorCuit = Prestador[0].Cuit;
                        Respuesta.RtaDescripcion = Rta[0].Descripcion;
                        Respuesta.RtaCod = Rta[0].CodRtaGeneral;
                        Respuesta.NroReferencia = Mensaje.NroReferencia;
                    }
                    EdlROS.Xml03S.MensajeEncabezadoReceta Receta = new EdlROS.Xml03S.MensajeEncabezadoReceta();
                    Receta = (EdlROS.Xml03S.MensajeEncabezadoReceta)xmlMensaje.Items[1];
                    if (Receta != null)
                    {
                        EdlROS.Xml03S.MensajeEncabezadoRecetaCredencial[] Credencial = new EdlROS.Xml03S.MensajeEncabezadoRecetaCredencial[1];
                        Credencial = Receta.Credencial;
                        Respuesta.Credencial = Credencial[0].Numero;
                    }
                    Respuesta.MsgID = Respuesta.Credencial.Trim() + Respuesta.Fecha + Respuesta.Hora;
                    EdlROS.Xml03S.MensajeRecetas Recetas = new EdlROS.Xml03S.MensajeRecetas();
                    if (xmlMensaje.Items.Count() == 3)
                    {
                        Recetas = (EdlROS.Xml03S.MensajeRecetas)xmlMensaje.Items[2];
                        if (Recetas != null && Recetas.Receta.Count() > 0)
                        {
                            List<EdlROS.enRespuesta03SRecetas> recetas = new List<EdlROS.enRespuesta03SRecetas>();
                            foreach (EdlROS.Xml03S.MensajeRecetasReceta iter in Recetas.Receta)
                            {
                                EdlROS.enRespuesta03SRecetas receta = new EdlROS.enRespuesta03SRecetas();
                                EdlROS.Xml03S.MensajeRecetasRecetaFormulario[] formulario = new MensajeRecetasRecetaFormulario[1];
                                formulario = iter.Formulario;
                                receta.MsgID = Respuesta.MsgID;
                                receta.NroReceta = iter.NroReceta;
                                receta.Prescriptor = iter.Prescriptor;
                                receta.FormularioFecha = formulario[0].Fecha;
                                receta.FormularioNumero = formulario[0].Numero;
                                receta.FormularioTipo = formulario[0].Tipo;
                                receta.FormularioSerie = formulario[0].Serie;
                                EdlROS.Xml03S.MensajeRecetasRecetaDetalleRecetaItem[] det = new MensajeRecetasRecetaDetalleRecetaItem[iter.DetalleReceta.Count()];
                                for (int i = 0; i < iter.DetalleReceta.Count(); i++)
                                {
                                    det[i] = iter.DetalleReceta[i];
                                    EdlROS.enRespuesta03SRecetasDetalle detalle = new EdlROS.enRespuesta03SRecetasDetalle();
                                    detalle.Item = det[i].Value;
                                    detalle.MsgID = receta.MsgID;
                                    detalle.FormularioNumero = receta.FormularioNumero;
                                    receta.Detalle.Add(detalle);
                                }
                                recetas.Add(receta);
                            }
                            Respuesta.Recetas = recetas;
                        }
                    }
                    Respuestas03S.Add(Respuesta);   
                }
                oBiz.UpdTransaction03S(Respuestas03S, Wpf256.bcApplication._UserLog);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnTransaction03R
        private void btnTransaction03R_Click(object sender, RoutedEventArgs e)
        {
            string Msg = "";
            try
            {
                MsgCodAccion = "490120";    // 03S
                string NroAfiliado = "06207086301";
                string NroReceta = "248464534";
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
                xml = xml.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
                Msg = ws.ExecuteFileTransaction("0000", xml);
                MessageBox.Show(Msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnTransaction02F
        private void btnTransaction02F_Click(object sender, RoutedEventArgs e)
        {
            string Msg = "";
            try
            {
                MsgCodAccion = "290020";    // 02F
                string NroAfiliado = "06207086301";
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
                xml = xml.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
                Msg = ws.ExecuteFileTransaction("0000", xml);
                MessageBox.Show(Msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnTransaction03S
        //private void btnTransaction03S_Click(object sender, RoutedEventArgs e)
        //{
        //    string Msg = "";
        //    try
        //    {
        //        string NroAfiliado = "60310178901";
        //        BrlROS.brActivia oBiz = new BrlROS.brActivia();
        //        Msg = oBiz.Transaction03S(NroAfiliado);

        //        //MsgCodAccion = "490220";    // 03S

        //        //EdlROS.R_WSConectado.Mensaje oConsulta = new EdlROS.R_WSConectado.Mensaje();
        //        //TrxFecha = Edl256.Helper.DateToYYYYMMDD(DateTime.Now);
        //        //TrxHora = Edl256.Helper.DateToHH_MM_SS(DateTime.Now);
        //        //TrxHora = TrxHora.Substring(0, 2) + TrxHora.Substring(3, 2);
        //        //EdlROS.R_WSConectado.InicioTrx iniciotrx = new EdlROS.R_WSConectado.InicioTrx()
        //        //{ Fecha = TrxFecha, Hora = TrxHora };
        //        //EdlROS.R_WSConectado.Terminal terminal = new EdlROS.R_WSConectado.Terminal() { Numero = TerminalNumero };
        //        //EdlROS.R_WSConectado.Validador validador = new EdlROS.R_WSConectado.Validador();
        //        //EdlROS.R_WSConectado.Prestador prestador = new EdlROS.R_WSConectado.Prestador()
        //        //{ Codigo = RosfarCodigo, Cuit = RosfarCuit, RazonSocial = RosfarRazonSocial, Sucursal = RosfarSucursal };
        //        //EdlROS.R_WSConectado.EncabezadoMensaje encabezadoMensaje = new EdlROS.R_WSConectado.EncabezadoMensaje();
        //        //encabezadoMensaje.CodAccion = MsgCodAccion;
        //        //encabezadoMensaje.TipoMsg = MsgTipoMsg;
        //        //encabezadoMensaje.IdMsg = MsgIdMsg;
        //        //encabezadoMensaje.InicioTrx = iniciotrx;
        //        //encabezadoMensaje.Terminal = terminal;
        //        //encabezadoMensaje.Validador = validador;
        //        //encabezadoMensaje.Prestador = prestador;
        //        //oConsulta.EncabezadoMensaje = encabezadoMensaje;

        //        //EdlROS.R_WSConectado.Beneficiario beneficiario = new EdlROS.R_WSConectado.Beneficiario();
        //        //EdlROS.R_WSConectado.Financiador financiador = new EdlROS.R_WSConectado.Financiador();
        //        //EdlROS.R_WSConectado.Credencial credencial = new EdlROS.R_WSConectado.Credencial() { Numero = NroAfiliado };
        //        //EdlROS.R_WSConectado.Formulario formulario = new EdlROS.R_WSConectado.Formulario();
        //        //EdlROS.R_WSConectado.EncabezadoReceta encabezadoReceta = new EdlROS.R_WSConectado.EncabezadoReceta();
        //        //encabezadoReceta.Beneficiario = beneficiario;
        //        //encabezadoReceta.Financiador = financiador;
        //        //encabezadoReceta.Credencial = credencial;
        //        //encabezadoReceta.Formulario = formulario;
        //        //oConsulta.EncabezadoReceta = encabezadoReceta;

        //        //XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
        //        //ns.Add("", "");
        //        //XmlSerializer xsSubmit = new XmlSerializer(typeof(EdlROS.R_WSConectado.Mensaje));
        //        //var subReq = oConsulta;
        //        //var xml = "";
        //        //using (var sww = new StringWriter())
        //        //{
        //        //    using (XmlWriter writer = XmlWriter.Create(sww))
        //        //    {
        //        //        xsSubmit.Serialize(writer, subReq, ns);
        //        //        xml = sww.ToString();
        //        //    }
        //        //}
        //        //xml = xml.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
        //        //Msg = ws.ExecuteFileTransaction("0000", xml);

        //        MessageBox.Show(Msg);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}
        #endregion

    }
}