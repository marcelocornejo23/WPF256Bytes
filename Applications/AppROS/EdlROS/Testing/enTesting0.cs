using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace EdlROS.R_WSConectado
{
    #region Mensaje
    [XmlRoot("Mensaje")]
    public class Mensaje
    {
        public EncabezadoMensaje EncabezadoMensaje { get; set; }
        public EncabezadoReceta EncabezadoReceta { get; set; }
    }
    #endregion

    #region EncabezadoMensaje
    public class EncabezadoMensaje
    {
        public string CodAccion { get; set; }
        public string TipoMsg { get; set; }
        public string IdMsg { get; set; }
        public InicioTrx InicioTrx { get; set; }
        public Terminal Terminal { get; set; }
        public Validador Validador { get; set; }
        public string Software { get; set; }
        public Prestador Prestador { get; set; }
    }
    #endregion

    #region InicioTrx
    public class InicioTrx
    {
        public string Fecha { get; set; }
        public string Hora { get; set; }
    }
    #endregion

    #region Terminal
    public class Terminal
    {
        public string Tipo { get; set; }
        public string Numero { get; set; }
    }
    #endregion

    #region Validador
    public class Validador
    {
        public string Version { get; set; }
    }
    #endregion

    #region Prestador
    public class Prestador
    {
        public string Cuit { get; set; }
        public string Sucursal { get; set; }
        public string Codigo { get; set; }
        public string RazonSocial { get; set; }
    }
    #endregion



    #region EncabezadoReceta
    public class EncabezadoReceta
    {
        public Beneficiario Beneficiario { get; set; }
        public Financiador Financiador { get; set; }
        public Credencial Credencial { get; set; }
        public Formulario Formulario { get; set; }
    }
    #endregion

    #region Beneficiario
    public class Beneficiario
    {
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Apellido { get; set; }
        public string Nombre { get; set; }
        public string Sexo { get; set; }
        public string FechaNacimiento { get; set; }
        public string Edad { get; set; }
        public string Tipo { get; set; }
    }
    #endregion

    #region Financiador
    public class Financiador
    {
        public string Codigo { get; set; }
        public string Cuit { get; set; }
        public string Sucursal { get; set; }
     }
    #endregion

    #region Credencial
    public class Credencial
    {
        public string Numero { get; set; }
        public string Track { get; set; }
        public string Version { get; set; }
        public string Cvc2 { get; set; }
        public string Vencimiento { get; set; }
        public string ModoIngreso { get; set; }
        public string EsProvisorio { get; set; }
        public string Plan { get; set; }
    }
    #endregion

    #region Formulario
    public class Formulario
    {
        public string Fecha { get; set; }
        public string Tipo { get; set; }
        public string Numero { get; set; }
        public string Serie { get; set; }
    }
    #endregion

}
