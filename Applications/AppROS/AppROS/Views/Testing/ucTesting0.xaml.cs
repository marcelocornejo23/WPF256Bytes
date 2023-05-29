using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public ucTesting0()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        #region btnTesting
        private void btnTesting_Click(object sender, RoutedEventArgs e)
        {
            string Msg = "";
            try
            {
                EdlROS.R_WSConectado.Mensaje oConsulta=new EdlROS.R_WSConectado.Mensaje();

                EdlROS.R_WSConectado.InicioTrx iniciotrx = new EdlROS.R_WSConectado.InicioTrx() { Fecha="20230529", Hora="17:20"};
                EdlROS.R_WSConectado.Terminal terminal = new EdlROS.R_WSConectado.Terminal();
                EdlROS.R_WSConectado.Validador validador = new EdlROS.R_WSConectado.Validador();
                EdlROS.R_WSConectado.Prestador prestador = new EdlROS.R_WSConectado.Prestador();    
                EdlROS.R_WSConectado.EncabezadoMensaje encabezadoMensaje=new EdlROS.R_WSConectado.EncabezadoMensaje();
                encabezadoMensaje.InicioTrx = iniciotrx;
                encabezadoMensaje.Terminal = terminal;  
                encabezadoMensaje.Validador = validador;
                encabezadoMensaje.Prestador = prestador;
                oConsulta.EncabezadoMensaje= encabezadoMensaje;

                EdlROS.R_WSConectado.Beneficiario beneficiario=new EdlROS.R_WSConectado.Beneficiario();
                EdlROS.R_WSConectado.Financiador financiador=new EdlROS.R_WSConectado.Financiador();
                EdlROS.R_WSConectado.Credencial credencial=new EdlROS.R_WSConectado.Credencial();
                EdlROS.R_WSConectado.Formulario formulario=new EdlROS.R_WSConectado.Formulario();
                EdlROS.R_WSConectado.EncabezadoReceta encabezadoReceta=new EdlROS.R_WSConectado.EncabezadoReceta();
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
                Msg= xml;   
                MessageBox.Show(Msg);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
    }
}