using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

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
        #region Fields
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
        private int _agentid;
        private string _agentname;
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
        private long _conftransnum;
        #endregion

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
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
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
                if (!String.IsNullOrEmpty(_productname))
                    RetVal = _productname.Trim() + (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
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
            set
            {
                _idevento = value; RaisePropertyChanged("id_evento");
                RaisePropertyChanged("Confirmaciones");
            }
        }
        public bool Confirmaciones
        {
            get
            {
                bool retval = false;
                int idevento = Convert.ToInt32(id_evento);
                if (idevento == 41 || idevento == 42 || idevento == 43 || idevento == 44 ||
                    idevento == 49 || idevento == 50 || idevento == 51 || idevento == 52 ||
                    idevento == 59 || idevento == 60 || idevento == 61 || idevento == 62 ||
                    idevento == 67 || idevento == 68 || idevento == 69 || idevento == 70)
                {
                    retval = true;
                }
                return retval;
            }
        }
        public long ConfTransNum
        {
            get { return _conftransnum; }
            set { _conftransnum = value; RaisePropertyChanged("ConfTransNum"); }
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
            set { _errmsg = value; RaisePropertyChanged("ErrMsg"); }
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
                if (!String.IsNullOrEmpty(_inferrmsg))
                    retval = "red";
                else
                {
                    if (InfTransNum > 0)
                        retval = "green";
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

        public string LocUser { get; set; }
        public DateTime LocDate { get; set; }

        #region ErrTrans
        private DateTime _errtransdate;
        private long _errtransnum;
        public DateTime ErrTransDate
        {
            get { return _errtransdate; }
            set { _errtransdate = value; RaisePropertyChanged("ErrTransDate"); }
        }
        public long ErrTransNum
        {
            get { return _errtransnum; }
            set { _errtransnum = value; RaisePropertyChanged("ErrTransNum"); }
        }
        #endregion
    }
    #endregion

    #region Medicamento
    public class GTIN
    {
        public string gtin { get; set; }
    }

    [XmlRoot("ArrayOfMedicamentoPlain")]
    public class Medicamentos
    {
        [XmlElement("medicamentoPlain")]
        public medicamento[] medicamentos { get; set; }
    }

    [Serializable()]
    public class monodroga
    {
        [XmlElement("_c_monodroga")]
        public string _c_monodroga { get; set; }
        [XmlElement("_d_monodroga")]
        public string _d_monodroga { get; set; }
    }
    public class medicamento : Edl256.dgRow
    {
        [XmlElement("descripcion")]
        public string descripcion { get; set; }
        [XmlElement("disposicion_trazabilidad")]
        public string disposicion_trazabilidad { get; set; }
        [XmlElement("fecha_alta")]
        public string fecha_alta { get; set; }
        [XmlElement("fecha_ult_modificacion")]
        public string fecha_ult_modificacion { get; set; }
        [XmlElement("forma")]
        public string forma { get; set; }
        [XmlElement("gln")]
        public string gln { get; set; }
        [XmlElement("gtin")]
        public string gtin { get; set; }

        [XmlArray("monodrogas")]
        [XmlArrayItem("monodroga", typeof(monodroga))]
        public monodroga[] monodrogas { get; set; }

        public string droga
        {
            get
            {
                string retval = "";
                for (int i = 0; i < monodrogas.Length; i++)
                {
                    retval += monodrogas[i]._d_monodroga.Trim() + " ";
                }
                return retval;
            }
        }

        [XmlElement("presentacion")]
        public string presentacion { get; set; }
        [XmlElement("unidades")]
        public string unidades { get; set; }
        public DateTime fechaalta
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(fecha_alta) && fecha_alta.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = fecha_alta.Substring(0, 10);
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }
        public DateTime fechamodi
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(fecha_ult_modificacion) && fecha_ult_modificacion.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = fecha_ult_modificacion.Substring(0, 10);
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }

        public bool active
        {
            get
            {
                bool retval = true;
                if (!String.IsNullOrEmpty(disposicion_trazabilidad) && disposicion_trazabilidad.ToUpper() == "FUERA DE DISPOSICION")
                {
                    retval = false;
                }
                return retval;
            }
            set { }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!String.IsNullOrEmpty(disposicion_trazabilidad) && disposicion_trazabilidad.ToUpper() == "FUERA DE DISPOSICION")
                {
                    retval = "gray";
                }
                return retval;
            }
        }
    }
    #endregion

    #region Agente
    [XmlRoot("ArrayOfAgentePlain")]
    public class Agentes
    {
        [XmlElement("agentePlain")]
        public List<agente> agentes { get; set; }
    }
    public class agente : Edl256.dgRow
    {
        [XmlElement("codigo_postal")]
        public string codigo_postal { get; set; }
        [XmlElement("cuit")]
        public string cuit { get; set; }
        [XmlElement("direccion")]
        public string direccion { get; set; }
        [XmlElement("email")]
        public string email { get; set; }
        [XmlElement("entre_calle_1")]
        public string entre_calle_1 { get; set; }
        [XmlElement("entre_calle_2")]
        public string entre_calle_2 { get; set; }
        [XmlElement("fecha_alta")]
        public string fecha_alta { get; set; }
        [XmlElement("fecha_ult_modificacion")]
        public string fecha_ult_modificacion { get; set; }
        [XmlElement("fecha_baja")]
        public string fecha_baja { get; set; }
        [XmlElement("gln")]
        public string gln { get; set; }
        [XmlElement("id_localidad")]
        public string id_localidad { get; set; }
        [XmlElement("id_provincia")]
        public string id_provincia { get; set; }
        [XmlElement("id_tipo_agente")]
        public string id_tipo_agente { get; set; }
        [XmlElement("nombre_localidad")]
        public string nombre_localidad { get; set; }
        [XmlElement("nombre_provincia")]
        public string nombre_provincia { get; set; }
        [XmlElement("nombre_tipo_agente")]
        public string nombre_tipo_agente { get; set; }
        [XmlElement("numero")]
        public string numero { get; set; }
        [XmlElement("razon_social")]
        public string razon_social { get; set; }
        [XmlElement("telefono")]
        public string telefono { get; set; }

        public string domicilio
        {
            get
            {
                string retval = (!String.IsNullOrEmpty(direccion) ? direccion.Trim() + " " : "") +
                    (!String.IsNullOrEmpty(numero) ? "Nº: " + numero.Trim() + " " : "") +
                    (!String.IsNullOrEmpty(entre_calle_1) ? "Entre Calles: " + entre_calle_1.Trim() + "" : "") +
                    (!String.IsNullOrEmpty(entre_calle_2) ? " y " + entre_calle_2.Trim() + "" : "");
                return retval;
            }
        }

        public DateTime fechaalta
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(fecha_alta) && fecha_alta.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = fecha_alta.Substring(0, 10);
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }

        public DateTime fechamodi
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(fecha_ult_modificacion) && fecha_ult_modificacion.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = fecha_ult_modificacion.Substring(0, 10);
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }

        public DateTime fechabaja
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(fecha_baja) && fecha_baja.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = fecha_baja.Substring(0, 10);
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }

        public bool active
        {
            get
            {
                bool retval = true;
                if (!String.IsNullOrEmpty(fecha_baja) && fecha_baja.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = fecha_baja.Substring(0, 10);
                    DateTime date = DateTime.Parse(myDate, culture);
                    if (date <= DateTime.Now) retval = false;
                }
                return retval;
            }
            set { }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!String.IsNullOrEmpty(fecha_baja) && fecha_baja.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = fecha_baja.Substring(0, 10);
                    DateTime date = DateTime.Parse(myDate, culture);
                    if (date <= DateTime.Now) retval = "gray";
                }
                return retval;
            }
        }
    }
    #endregion

    #region TransacNoConfirmadas
    [XmlRoot("ArrayOfTransaccionPlainWS")]
    public class TransacNoConfirmadas
    {
        [XmlElement("transaccionPlainWS")]
        public transacnoconfirmada[] transacnoconfirmadas { get; set; }
    }
    public class transacnoconfirmada : Edl256.dgRow
    {
        [XmlElement("_d_evento")]
        public string _d_evento { get; set; }
        [XmlElement("_f_evento")]
        public string _f_evento { get; set; }
        [XmlElement("_f_transaccion")]
        public string _f_transaccion { get; set; }
        [XmlElement("_gln_destino")]
        public string _gln_destino { get; set; }
        [XmlElement("_gln_origen")]
        public string _gln_origen { get; set; }
        [XmlElement("_gtin")]
        public string _gtin { get; set; }
        [XmlElement("_id_evento")]
        public string _id_evento { get; set; }
        [XmlElement("_id_transaccion")]
        public string _id_transaccion { get; set; }
        [XmlElement("_id_transaccion_global")]
        public string _id_transaccion_global { get; set; }
        [XmlElement("_lote")]
        public string _lote { get; set; }
        [XmlElement("_n_remito")]
        public string _n_remito { get; set; }
        [XmlElement("_n_factura")]
        public string _n_factura { get; set; }
        [XmlElement("_nombre")]
        public string _nombre { get; set; }
        [XmlElement("_numero_serial")]
        public string _numero_serial { get; set; }
        [XmlElement("_razon_social_destino")]
        public string _razon_social_destino { get; set; }
        [XmlElement("_razon_social_origen")]
        public string _razon_social_origen { get; set; }
        [XmlElement("_vencimiento")]
        public string _vencimiento { get; set; }
        public DateTime fechatransaccion
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(_f_transaccion) && _f_transaccion.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = _f_transaccion.Trim();
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }
        public DateTime fechaevento
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(_f_evento) && _f_evento.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = _f_evento.Trim();
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }

        private bool _alertar;
        public bool Alertar
        {
            get { return _alertar; }
            set { _alertar = value; RaisePropertyChanged("Alertar"); }
        }
    }
    #endregion

    #region TransacInformadas
    [XmlRoot("ArrayOfTransaccionPlainWS")]
    public class TransacInformadas
    {
        [XmlElement("transaccionPlainWS")]
        public transacinformada[] transacinformadas { get; set; }
    }
    public class transacinformada : Edl256.dgRow
    {
        [XmlElement("_d_evento")]
        public string _d_evento { get; set; }
        [XmlElement("_f_evento")]
        public string _f_evento { get; set; }
        [XmlElement("_f_transaccion")]
        public string _f_transaccion { get; set; }
        [XmlElement("_gln_destino")]
        public string _gln_destino { get; set; }
        [XmlElement("_gln_origen")]
        public string _gln_origen { get; set; }
        [XmlElement("_gtin")]
        public string _gtin { get; set; }
        [XmlElement("_id_evento")]
        public string _id_evento { get; set; }
        [XmlElement("_id_transaccion")]
        public string _id_transaccion { get; set; }
        [XmlElement("_id_transaccion_global")]
        public string _id_transaccion_global { get; set; }
        [XmlElement("_lote")]
        public string _lote { get; set; }
        [XmlElement("_n_remito")]
        public string _n_remito { get; set; }
        [XmlElement("_nombre")]
        public string _nombre { get; set; }
        [XmlElement("_numero_serial")]
        public string _numero_serial { get; set; }
        [XmlElement("_razon_social_destino")]
        public string _razon_social_destino { get; set; }
        [XmlElement("_razon_social_origen")]
        public string _razon_social_origen { get; set; }
        [XmlElement("_vencimiento")]
        public string _vencimiento { get; set; }
        public DateTime fechatransaccion
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(_f_transaccion) && _f_transaccion.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = _f_transaccion.Trim();
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }
        public DateTime fechaevento
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(_f_evento) && _f_evento.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = _f_evento.Trim();
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }
    }
    #endregion

    #region TransacAlertadas
    [XmlRoot("ArrayOfTransaccionPlainWS")]
    public class TransacAlertadas
    {
        [XmlElement("transaccionPlainWS")]
        public transacalertada[] transacalertadas { get; set; }
    }
    public class transacalertada : Edl256.dgRow
    {
        [XmlElement("_d_evento")]
        public string _d_evento { get; set; }
        [XmlElement("_f_evento")]
        public string _f_evento { get; set; }
        [XmlElement("_f_transaccion")]
        public string _f_transaccion { get; set; }
        [XmlElement("_gln_destino")]
        public string _gln_destino { get; set; }
        [XmlElement("_gln_origen")]
        public string _gln_origen { get; set; }
        [XmlElement("_gtin")]
        public string _gtin { get; set; }
        [XmlElement("_id_evento")]
        public string _id_evento { get; set; }
        [XmlElement("_id_transaccion")]
        public string _id_transaccion { get; set; }
        [XmlElement("_id_transaccion_global")]
        public string _id_transaccion_global { get; set; }
        [XmlElement("_lote")]
        public string _lote { get; set; }
        [XmlElement("_n_remito")]
        public string _n_remito { get; set; }
        [XmlElement("_nombre")]
        public string _nombre { get; set; }
        [XmlElement("_numero_serial")]
        public string _numero_serial { get; set; }
        [XmlElement("_razon_social_destino")]
        public string _razon_social_destino { get; set; }
        [XmlElement("_razon_social_origen")]
        public string _razon_social_origen { get; set; }
        [XmlElement("_vencimiento")]
        public string _vencimiento { get; set; }
        public DateTime fechatransaccion
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(_f_transaccion) && _f_transaccion.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = _f_transaccion.Trim();
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }
        public DateTime fechaevento
        {
            get
            {
                DateTime retval = new DateTime(2001, 01, 01);
                if (!String.IsNullOrEmpty(_f_evento) && _f_evento.Length >= 10)
                {
                    CultureInfo culture = new CultureInfo("es-ES");
                    String myDate = _f_evento.Trim();
                    retval = DateTime.Parse(myDate, culture);
                }
                return retval;
            }
            set { }
        }
    }
    #endregion

    #region Stock
    [XmlRoot("ArrayOfConsultaStockMedicamentoWS")]
    public class Stocks
    {
        [XmlElement("consultaStockMedicamentoWS")]
        public stock[] stocks { get; set; }
    }
    public class stock : Edl256.dgRow
    {
        [XmlElement("forma")]
        public string forma { get; set; }
        [XmlElement("gln")]
        public string gln { get; set; }
        [XmlElement("gtin")]
        public string gtin { get; set; }
        [XmlElement("nombre")]
        public string nombre { get; set; }
        [XmlElement("p_unidades")]
        public string p_unidades { get; set; }
        [XmlElement("presentacion")]
        public string presentacion { get; set; }
        [XmlElement("serie")]
        public string serie { get; set; }
    }
    #endregion

    #region TransacNoConfirmada
    public class TransacNoConfirmada
    {
        public string d_evento { get; set; }
        public string f_evento { get; set; }
        public string f_transaccion { get; set; }
        public string gln_destino { get; set; }
        public string gln_origen { get; set; }
        public string gtin { get; set; }
        public string id_evento { get; set; }
        public string id_transaccion { get; set; }
        public string id_transaccion_global { get; set; }
        public string lote { get; set; }
        public string n_factura { get; set; }
        public string n_remito { get; set; }
        public string nombre { get; set; }
        public string numero_serial { get; set; }
        public string razon_social_destino { get; set; }
        public string razon_social_origen { get; set; }
        public string vencimiento { get; set; }
    }
    #endregion
}
