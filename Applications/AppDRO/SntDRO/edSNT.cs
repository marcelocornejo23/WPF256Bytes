using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SntDRO
{
    #region edParameter
    public class edParameter
    {
        public DateTime SNTDateIni;
        public string SNTPassword;
        public int SNTMaxTransmits;
    }
    #endregion

    #region dgTransmission
    public class dgTransmission : Edl256.dgRow
    {
        private long _transnum;
        private DateTime _credate;
        private string _errmsg = "";
        private string _eventtype;
        private string _eventname;
        private string _doc;
        private DateTime _docdate;
        private int _docid;
        private int _productid;
        private int _batchid;
        private int _serialid;
        private int _entityid;
        private string _entityname;
        private int _logagentid;
        private string _logagentname;
        private string _productname;
        private string _detail;

        private string _fevento;
        private string _hevento;
        private string _idevento;
        private string _glnorigen;
        private string _cuitorigen;
        private string _glndestino;
        private string _cuitdestino;
        private string _nremito;
        private string _nfactura;
        private string _gtin;
        private string _numeroserial;
        private string _lote;
        private string _vencimiento;

        private int _docpto;
        private int _docnum;
        private string _convenio;
        private string _note;
        private string _state;
        private bool _process;
        private long _inftransnum;
        private string _inferrmsg;

        #region Properties
        public long TransNum
        {
            get { return _transnum; }
            set { _transnum = value; RaisePropertyChanged("TransNum"); }
        }
        public DateTime CreDate
        {
            get { return _credate; }
            set { _credate = value; RaisePropertyChanged("CreDate"); }
        }
        public string EventName
        {
            get { return _eventname; }
            set { _eventname = value; RaisePropertyChanged("EventName"); }
        }
        public string EventType
        {
            get { return _eventtype; }
            set { _eventtype = value; RaisePropertyChanged("EventType"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
        }
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public int LogAgentID
        {
            get { return _logagentid; }
            set { _logagentid = value; RaisePropertyChanged("LogAgentID"); }
        }
        public string LogAgentName
        {
            get { return _logagentname; }
            set { _logagentname = value; RaisePropertyChanged("LogAgentName"); }
        }
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string ProdDesc
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_productname) & !String.IsNullOrEmpty(_detail))
                    RetVal = _productname.Trim() + " " + _detail;
                return RetVal;
            }
        }
        public string f_evento
        {
            get { return _fevento; }
            set { _fevento = value; RaisePropertyChanged("f_evento"); }
        }
        public string h_evento
        {
            get { return _hevento; }
            set { _hevento = value; RaisePropertyChanged("h_evento"); }
        }
        public string id_evento
        {
            get { return _idevento; }
            set { _idevento = value; RaisePropertyChanged("id_evento"); }
        }
        public string gln_origen
        {
            get { return _glnorigen; }
            set { _glnorigen = value; RaisePropertyChanged("gln_origen"); }
        }
        public string cuit_origen
        {
            get { return _cuitorigen; }
            set { _cuitorigen = value; RaisePropertyChanged("cuit_origen"); }
        }
        public string gln_destino
        {
            get { return _glndestino; }
            set { _glndestino = value; RaisePropertyChanged("gln_destino"); }
        }
        public string cuit_destino
        {
            get { return _cuitdestino; }
            set { _cuitdestino = value; RaisePropertyChanged("cuit_destino"); }
        }
        public string n_remito
        {
            get { return _nremito; }
            set { _nremito = value; RaisePropertyChanged("n_remito"); }
        }
        public string n_factura
        {
            get { return _nfactura; }
            set { _nfactura = value; RaisePropertyChanged("n_factura"); }
        }
        public string gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("gtin"); }
        }
        public string numero_serial
        {
            get { return _numeroserial; }
            set { _numeroserial = value; RaisePropertyChanged("numero_serial"); }
        }
        public string lote
        {
            get { return _lote; }
            set { _lote = value; RaisePropertyChanged("lote"); }
        }
        public string vencimiento
        {
            get { return _vencimiento; }
            set { _vencimiento = value; RaisePropertyChanged("vencimiento"); }
        }
        public string ErrMsg
        {
            get { return _errmsg; }
            set { _errmsg = value; RaisePropertyChanged("ErrMsg");}
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
        public string Convenio
        {
            get { return _convenio; }
            set { _convenio = value; RaisePropertyChanged("Convenio"); }
        }
        public string State
        {
            get { return _state; }
            set { _state = value; RaisePropertyChanged("State"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        public long InfTransNum
        {
            get { return _inftransnum; }
            set
            {
                _inftransnum = value;
                RaisePropertyChanged("InfTransNum");
                RaisePropertyChanged("Flag");
            }
        }
        public string InfErrMsg
        {
            get { return _inferrmsg; }
            set
            {
                _inferrmsg = value;
                RaisePropertyChanged("InfErrMsg");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (_inftransnum > 0)
                {
                    if (String.IsNullOrEmpty(_inferrmsg)) retval = "green"; else retval = "red";
                }
                return retval;
            }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        #endregion
    }
    #endregion
}
