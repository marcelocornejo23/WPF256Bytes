using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslAfipFElect
{
    public class enFacturaCab : WslInt.enBaseInpc
    {
        #region Fields
        private int _cantreg;
        private int _cbtetipo;
        private int _ptovta;
        private string _comprobanteletra;
        private string _comprobante;
        private bool _fce;
        #endregion

        #region Properties
        public int CantReg
        {
            get { return _cantreg; }
            set { _cantreg = value; RaisePropertyChanged("CantReg"); }
        }
        public int CbteTipo
        {
            get { return _cbtetipo; }
            set { _cbtetipo = value; RaisePropertyChanged("CbteTipo"); }
        }
        public int PtoVta
        {
            get { return _ptovta; }
            set { _ptovta = value; RaisePropertyChanged("PtoVta"); }
        }
        public string ComprobanteLetra
        {
            get { return _comprobanteletra; }
            set { _comprobanteletra = value; RaisePropertyChanged("ComprobanteLetra"); }
        }
        public string Comprobante
        {
            get { return _comprobante; }
            set { _comprobante = value; RaisePropertyChanged("Comprobante"); }
        }
        public bool FCE
        {
            get { return _fce; }
            set { _fce = value; RaisePropertyChanged("FCE"); }
        }
        #endregion
    }

    public class enFacturaCbteAsoc : WslInt.enBaseInpc
    {
        #region Fields
        private int _tipo;
        private int _ptovta;
        private long _nro;
        private string _cuit;
        private DateTime _cbtefch;
        #endregion

        #region Properties
        public int Tipo
        {
            get { return _tipo; }
            set { _tipo = value; RaisePropertyChanged("Tipo"); }
        }
        public int PtoVta
        {
            get { return _ptovta; }
            set { _ptovta = value; RaisePropertyChanged("PtoVta"); }
        }
        public long Nro
        {
            get { return _nro; }
            set { _nro = value; RaisePropertyChanged("Nro"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public DateTime CbteFch
        {
            get { return _cbtefch; }
            set { _cbtefch = value; RaisePropertyChanged("CbteFch"); }
        }
        #endregion
    }

    public class enFacturaTributos : WslInt.enBaseInpc
    {
        #region Fields
        private int _id;
        private string _desc;
        private decimal _baseimp;
        private decimal _alic;
        private decimal _importe;
        #endregion

        #region Properties
        public int Id
        {
            get { return _id; }
            set { _id = value; RaisePropertyChanged("Id"); }
        }
        public string Desc
        {
            get { return _desc; }
            set { _desc = value; RaisePropertyChanged("Desc"); }
        }
        public decimal BaseImp
        {
            get { return _baseimp; }
            set { _baseimp = value; RaisePropertyChanged("BaseImp"); }
        }

        public decimal Alic
        {
            get { return _alic; }
            set { _alic = value; RaisePropertyChanged("Alic"); }
        }

        public decimal Importe
        {
            get { return _importe; }
            set { _importe = value; RaisePropertyChanged("Importe"); }
        }
        #endregion
    }

    public class enFacturaIva : WslInt.enBaseInpc
    {
        #region Fields
        private int _id;
        private decimal _baseimp;
        private decimal _importe;
        #endregion

        #region Properties
        public int Id
        {
            get { return _id; }
            set { _id = value; RaisePropertyChanged("Id"); }
        }
        public decimal BaseImp
        {
            get { return _baseimp; }
            set { _baseimp = value; RaisePropertyChanged("BaseImp"); }
        }

        public decimal Importe
        {
            get { return _importe; }
            set { _importe = value; RaisePropertyChanged("Importe"); }
        }
        #endregion
    }

    public class enFacturaOpcionales : WslInt.enBaseInpc
    {
        #region Fields
        private string _id;
        private string _valor;
        #endregion

        #region Properties
        public string Id
        {
            get { return _id; }
            set { _id = value; RaisePropertyChanged("Id"); }
        }
        public string Valor
        {
            get { return _valor; }
            set { _valor = value; RaisePropertyChanged("Valor"); }
        }
        #endregion
    }

    public class enFacturaCompradores : WslInt.enBaseInpc
    {
        #region Fields
        private int _doctipo;
        private long _docnro;
        private decimal _porcentaje;
        #endregion

        #region Properties
        public int DocTipo
        {
            get { return _doctipo; }
            set { _doctipo = value; RaisePropertyChanged("DocTipo"); }
        }
        public long DocNro
        {
            get { return _docnro; }
            set { _docnro = value; RaisePropertyChanged("DocNro"); }
        }
        public decimal Porcentaje
        {
            get { return _porcentaje; }
            set { _porcentaje = value; RaisePropertyChanged("Porcentaje"); }
        }
        #endregion
    }

    public class enFacturaDet : WslInt.enBaseInpc
    {
        #region Fields
        private int _condicionivareceptorid;
        private int _concepto;
        private int _doctipo;
        private long _docnro;
        private int _cbtedesde;
        private int _cbtehasta;
        private DateTime _cbtefch;
        private decimal _imptotal;
        private decimal _imptotconc;
        private decimal _impneto;
        private decimal _impopex;
        private decimal _impIVA;
        private decimal _imptrib;
        private DateTime _fchservdesde;
        private DateTime _fchservhasta;
        private DateTime _fchvtopago;
        private string _monid;
        private decimal _moncotiz;
        private string _canmismonext;
        #endregion

        #region Properties
        public int CondicionIvaReceptorId
        {
            get { return _condicionivareceptorid; }
            set { _condicionivareceptorid = value; RaisePropertyChanged("CondicionIvaReceptorId"); }
        }
        public int Concepto
        {
            get { return _concepto; }
            set { _concepto = value; RaisePropertyChanged("Concepto"); }
        }
        public int DocTipo
        {
            get { return _doctipo; }
            set { _doctipo = value; RaisePropertyChanged("DocTipo"); }
        }
        public long DocNro
        {
            get { return _docnro; }
            set { _docnro = value; RaisePropertyChanged("DocNro"); }
        }
        public int CbteDesde
        {
            get { return _cbtedesde; }
            set { _cbtedesde = value; RaisePropertyChanged("CbteDesde"); }
        }
        public int CbteHasta
        {
            get { return _cbtehasta; }
            set { _cbtehasta = value; RaisePropertyChanged("CbteHasta"); }
        }
        public DateTime CbteFch
        {
            get { return _cbtefch; }
            set { _cbtefch = value; RaisePropertyChanged("CbteFch"); }
        }

        public decimal ImpTotal
        {
            get { return _imptotal; }
            set { _imptotal = value; RaisePropertyChanged("ImpTotal"); }
        }
        public decimal ImpTotConc
        {
            get { return _imptotconc; }
            set { _imptotconc = value; RaisePropertyChanged("ImpTotConc"); }
        }
        public decimal ImpNeto
        {
            get { return _impneto; }
            set { _impneto = value; RaisePropertyChanged("ImpNeto"); }
        }
        public decimal ImpOpEx
        {
            get { return _impopex; }
            set { _impopex = value; RaisePropertyChanged("ImpOpEx"); }
        }
        public decimal ImpIVA
        {
            get { return _impIVA; }
            set { _impIVA = value; RaisePropertyChanged("ImpIVA"); }
        }
        public decimal ImpTrib
        {
            get { return _imptrib; }
            set { _imptrib = value; RaisePropertyChanged("ImpTrib"); }
        }
        public DateTime FchServDesde
        {
            get { return _fchservdesde; }
            set { _fchservdesde = value; RaisePropertyChanged("FchServDesde"); }
        }
        public DateTime FchServHasta
        {
            get { return _fchservhasta; }
            set { _fchservhasta = value; RaisePropertyChanged("FchServHasta"); }
        }
        public DateTime FchVtoPago
        {
            get { return _fchvtopago; }
            set { _fchvtopago = value; RaisePropertyChanged("FchVtoPago"); }
        }
        public string MonId
        {
            get { return _monid; }
            set { _monid = value; RaisePropertyChanged("MonId"); }
        }
        public decimal MonCotiz
        {
            get { return _moncotiz; }
            set { _moncotiz = value; RaisePropertyChanged("MonCotiz"); }
        }
        public string CanMisMonExt
        {
            get { return _canmismonext; }
            set { _canmismonext = value; RaisePropertyChanged("CanMisMonExt"); }
        }
        #endregion

        public List<enFacturaCbteAsoc> CbtesAsoc = new List<enFacturaCbteAsoc>();
        public List<enFacturaTributos> Tributos = new List<enFacturaTributos>();
        public List<enFacturaIva> Iva = new List<enFacturaIva>();
        public List<enFacturaOpcionales> Opcionales = new List<enFacturaOpcionales>();
        public List<enFacturaCompradores> Compradores = new List<enFacturaCompradores>();
    }

    public class enFacturas
    {
        public enFacturaCab Cab = new enFacturaCab();
        public List<enFacturaDet> Det = new List<enFacturaDet>();
    }

    public class enRespuestaCAE
    {
        public int PtoVta { get; set; }
        public int CbteTipo { get; set; }
        public int CbteNro { get; set; }
        public string CAE { get; set; }
        public string CAEVto { get; set; }
        public bool Autorizado { get; set; }

        public List<enRespuestaError> Errores = new List<enRespuestaError>();

        public List<enRespuestaObs> Observaciones = new List<enRespuestaObs>();
        public bool WSError { get; set; }
    }
    public class enRespuestaError
    {
        public string Code { get; set; }
        public string Msg { get; set; }
    }
    public class enRespuestaObs
    {
        public string Obs { get; set; }
    }

}
