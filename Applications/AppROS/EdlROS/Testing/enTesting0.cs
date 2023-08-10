using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
    public class InicioTrx : Edl256.cmBaseINot
    {
        private string _fecha = "";
        private string _hora = "";
        public string Fecha
        {
            get { return _fecha; }
            set { _fecha = value; RaisePropertyChanged("Fecha"); }
        }
        public string Hora
        {
            get { return _hora; }
            set { _hora = value; RaisePropertyChanged("Hora"); }
        }
    }
    #endregion

    #region Terminal
    public class Terminal : Edl256.cmBaseINot
    {
        private string _tipo = "";
        private string _numero = "";
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; RaisePropertyChanged("Tipo"); }
        }
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; RaisePropertyChanged("Numero"); }
        }
    }
    #endregion

    #region Validador
    public class Validador : Edl256.cmBaseINot
    {
        private string _version = "";
        public string Version
        {
            get { return _version; }
            set { _version = value; RaisePropertyChanged("Version"); }
        }
    }
    #endregion

    #region Prestador
    public class Prestador : Edl256.cmBaseINot
    {
        private string _cuit = "";
        private string _sucursal = "";
        private string _codigo = "";
        private string _razonsocial = "";
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string Sucursal
        {
            get { return _sucursal; }
            set { _sucursal = value; RaisePropertyChanged("Sucursal"); }
        }
        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; RaisePropertyChanged("Codigo"); }
        }
        public string RazonSocial
        {
            get { return _razonsocial; }
            set { _razonsocial = value; RaisePropertyChanged("RazonSocial"); }
        }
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
    public class Beneficiario : Edl256.cmBaseINot
    {
        private string _tipodoc = "";
        private string _nrodoc = "";
        private string _apellido = "";
        private string _nombre = "";
        private string _sexo = "";
        private string _fechanacimiento = "";
        private string _edad = "";
        private string _tipo = "";
        public string TipoDoc
        {
            get { return _tipodoc; }
            set { _tipodoc = value; RaisePropertyChanged("TipoDoc"); }
        }
        public string NroDoc
        {
            get { return _nrodoc; }
            set { _nrodoc = value; RaisePropertyChanged("NroDoc"); }
        }
        public string Apellido
        {
            get { return _apellido; }
            set { _apellido = value; RaisePropertyChanged("Apellido"); }
        }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; RaisePropertyChanged("Nombre"); }
        }
        public string Sexo
        {
            get { return _sexo; }
            set { _sexo = value; RaisePropertyChanged("Sexo"); }
        }
        public string Edad
        {
            get { return _edad; }
            set { _edad = value; RaisePropertyChanged("Edad"); }
        }
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; RaisePropertyChanged("Tipo"); }
        }
    }
    #endregion

    #region Financiador
    public class Financiador : Edl256.cmBaseINot
    {
        private string _codigo = "";
        private string _cuit = "";
        private string _sucursal = "";
        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; RaisePropertyChanged("Codigo"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string Sucursal
        {
            get { return _sucursal; }
            set { _sucursal = value; RaisePropertyChanged("Sucursal"); }
        }
    }
    #endregion

    #region Credencial
    public class Credencial : Edl256.cmBaseINot
    {
        private string _numero = "";
        private string _track = "";
        private string _version = "";
        private string _cvc2 = "";
        private string _vencimiento = "";
        private string _modoingreso = "";
        private string _esprovisorio = "";
        private string _plan = "";
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; RaisePropertyChanged("Numero"); }
        }
        public string Track
        {
            get { return _track; }
            set { _track = value; RaisePropertyChanged("Track"); }
        }
        public string Version
        {
            get { return _version; }
            set { _version = value; RaisePropertyChanged("Version"); }
        }
        public string Cvc2
        {
            get { return _cvc2; }
            set { _cvc2 = value; RaisePropertyChanged("Cvc2"); }
        }
        public string Vencimiento
        {
            get { return _vencimiento; }
            set { _vencimiento = value; RaisePropertyChanged("Vencimiento"); }
        }
        public string ModoIngreso
        {
            get { return _modoingreso; }
            set { _modoingreso = value; RaisePropertyChanged("ModoIngreso"); }
        }
        public string EsProvisorio
        {
            get { return _esprovisorio; }
            set { _esprovisorio = value; RaisePropertyChanged("EsProvisorio"); }
        }
        public string Plan
        {
            get { return _plan; }
            set { _plan = value; RaisePropertyChanged("Plan"); }
        }
    }
    #endregion

    #region Formulario
    public class Formulario : Edl256.cmBaseINot
    {
        private string _fecha = "";
        private string _tipo = "";
        private string _numero = "";
        private string _serie = "";
        public string Fecha
        {
            get { return _fecha; }
            set { _fecha = value; RaisePropertyChanged("Fecha"); }
        }
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; RaisePropertyChanged("Tipo"); }
        }
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; RaisePropertyChanged("Numero"); }
        }
        public string Serie
        {
            get { return _serie; }
            set { _serie = value; RaisePropertyChanged("Serie"); }
        }
    }
    #endregion
}

