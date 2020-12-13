using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enAmatEstadoStock
    public class enAnmatEstadoStock : Edl256.dgRowCrud
    {
        public int EstadoID { get; set; }
        public string Descripcion { get; set; }
    }
    #endregion

    #region dgAnmatStockControl
    public class dgAnmatStockControl : Edl256.dgRow
    {
        #region Fields
        private string _gtin;
        private string _numeroserial;
        private int _serialid;
        private int _estadoid;
        private string _estado;
        private int _productid;
        private string _productname;
        private string _detail;
        private string _laboratoryname;
        #endregion

        #region Properties
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public string NumeroSerial
        {
            get { return _numeroserial; }
            set { _numeroserial = value; RaisePropertyChanged("NumeroSerial"); }
        }
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
        }
        public int EstadoID
        {
            get { return _estadoid; }
            set { _estadoid = value; RaisePropertyChanged("EstadoID");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                switch(_estadoid)
                {
                    case 1:
                        retval = "red";
                        break;
                    case 2:
                        retval = "green";
                        break;
                    case 3:
                        retval = "yellow";
                        break;
                }
                return retval;
            }
        }
        public string Estado
        {
            get { return _estado; }
            set { _estado = value; RaisePropertyChanged("Estado"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string ProductName
        {
            get { return _productname; }
            set { _productname = value; RaisePropertyChanged("ProductName"); }
        }
        public string Detail
        {
            get { return _detail; }
            set { _detail = value; RaisePropertyChanged("Detail"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        #endregion
    }
    #endregion

    #region rgAnmatStockControl
    public class rgAnmatStockControl : Edl256.cmBaseINPC
    {
        #region Fields
        private string _gtin;
        private int _estadoid;
        private string _upduser;
        private DateTime _upddate;
        #endregion

        #region Properties
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public int EstadoID
        {
            get { return _estadoid; }
            set { _estadoid = value; RaisePropertyChanged("EstadoID"); }
        }
        public string UpdUser
        {
            get { return _upduser; }
            set { _upduser = value; RaisePropertyChanged("UpdUser"); }
        }
        public DateTime UpdDate
        {
            get { return _upddate; }
            set { _upddate = value; RaisePropertyChanged("UpdDate"); }
        }
        #endregion

        public Edl256.FullObservableCollection<dgAnmatStockControl> Detail = new Edl256.FullObservableCollection<dgAnmatStockControl>();

        public rgAnmatStockControl()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyReg");
        }

        #region SubTotales
        public int SumQtyReg
        {
            get { return Detail.Count(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }
    #endregion

    #region enAnmatProvincias
    public class enAnmatProvincias
    {
        public int ProvinciaID { get; set; }
        public string Nombre { get; set; }
    }
    #endregion

    #region enAnmatLocalidades
    public class enAnmatLocalidades
    {
        public int LocalidadID { get; set; }
        public string Nombre { get; set; }
        public string CodigoPostal { get; set; }
        public string ProvCode { get; set; }
        public string Provincia { get; set; }
    }
    #endregion

    #region enAnmatLaboratorios
    public class enAnmatLaboratorios
    {
        public string GLN { get; set; }
        public string Laboratorio { get; set; }
    }
    #endregion

    #region enAnmatMonodrogas
    public class enAnmatMonodrogas
    {
        public int MonodrogaID { get; set; }
        public string Descripcion { get; set; }
    }
    #endregion

    #region dgAnmatMonodrogas
    public class dgAnmatMonodrogas : Edl256.dgRowCrud
    {
        private int _monodrogaid;
        private string _descripcion;

        #region Properties
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; RaisePropertyChanged("Descripcion"); }
        }
        #endregion

        #region Validation Unique
        public int MonodrogaID
        {
            get { return _monodrogaid; }
            set { _monodrogaid = value; RaisePropertyChanged("MonodrogaID"); }
        }
        public override string UniqueID
        {
            get
            {
                return MonodrogaID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region enAnmatFormasFarmaceuticas
    public class enAnmatFormasFarmaceuticas
    {
        public int FormaID { get; set; }
        public string Descripcion { get; set; }
    }
    #endregion

    #region enAnmatDisposiciones
    public class enAnmatDisposiciones
    {
        public int DisposicionID { get; set; }
        public string Descripcion { get; set; }
    }
    #endregion

    #region cmAnmatDisposiciones
    public class cmAnmatDisposiciones : Edl256.cmCRUD
    {
        private int _disposicionid;
        private string _descripcion;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int DisposicionID
        {
            get { return _disposicionid; }
            set { _disposicionid = value; RaisePropertyChanged("DisposicionID"); }
        }
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; RaisePropertyChanged("Descripcion"); }
        }
    }
    #endregion

    #region cmCrudAnmatAgentes
    public class cmCrudAnmatAgentes : Edl256.cmCRUD
    {
        #region Fields
        private string _gln;
        private string _nombre;
        private int _atypeid;
        private string _atypename;
        private bool? _active;
        private bool? _enabled = true;
        private bool? _agente;
        private string _cuit;
        private int _localidadid;
        private string _codigopostal;
        private string _provcode;
        private string _provincia;
        private string _localidad;
        private string _direccion;
        private string _numero;
        private string _entrecalle1;
        private string _entrecalle2;
        private string _email;
        private string _telefono;
        private DateTime _fechaalta;
        private DateTime _fechabaja;
        private DateTime _fechamodi;
        #endregion

        #region Properties

        [Edl256.Help(HelpText = "PrimaryKey")]
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; RaisePropertyChanged("Nombre"); }
        }
        public int ATypeID
        {
            get { return _atypeid; }
            set { _atypeid = value; RaisePropertyChanged("ATypeID"); }
        }
        public string ATypeName
        {
            get { return _atypename; }
            set { _atypename = value; RaisePropertyChanged("ATypeName"); }
        }

        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public bool? Agente
        {
            get { return _agente; }
            set { _agente = value; RaisePropertyChanged("Agente"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (_active != true) retval = "gray";
                return retval;
            }
        }
        public int LocalidadID
        {
            get { return _localidadid; }
            set { _localidadid = value; RaisePropertyChanged("LocalidadID"); }
        }
        public string Localidad
        {
            get { return _localidad; }
            set { _localidad = value; RaisePropertyChanged("Localidad"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string Direccion
        {
            get { return _direccion; }
            set { _direccion = value; RaisePropertyChanged("Direccion"); }
        }
        public string CodigoPostal
        {
            get { return _codigopostal; }
            set { _codigopostal = value; RaisePropertyChanged("CodigoPostal"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }

        public string Provincia
        {
            get { return _provincia; }
            set { _provincia = value; RaisePropertyChanged("Provincia"); }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; RaisePropertyChanged("Email"); }
        }
        public string Telefono
        {
            get { return _telefono; }
            set { _telefono = value; RaisePropertyChanged("Telefono"); }
        }
        public string EntreCalle1
        {
            get { return _entrecalle1; }
            set { _entrecalle1 = value; RaisePropertyChanged("EntreCalle1"); }
        }
        public string EntreCalle2
        {
            get { return _entrecalle2; }
            set { _entrecalle2 = value; RaisePropertyChanged("EntreCalle2"); }
        }
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; RaisePropertyChanged("Numero"); }
        }
        public DateTime FechaAlta
        {
            get { return _fechaalta; }
            set { _fechaalta = value; RaisePropertyChanged("FechaAlta"); }
        }
        public DateTime FechaBaja
        {
            get { return _fechabaja; }
            set { _fechabaja = value; RaisePropertyChanged("FechaBaja"); }
        }
        public DateTime FechaModi
        {
            get { return _fechamodi; }
            set { _fechamodi = value; RaisePropertyChanged("FechaModi"); }
        }
        #endregion
    }
    #endregion

    #region rfAnmatAgentes
    public class rfAnmatAgentes : Edl256.cmReps
    {
        public int ATypeID { get; set; }
        public int LocalidadID { get; set; }
        public int ProvinceID { get; set; }
    }
    #endregion

    #region rpAnmatAgentes
    public class rpAnmatAgentes : cmCrudAnmatAgentes
    {
        public int ProvinceID;
    }
    #endregion

    #region cmAnmatMedicamentos
    public class cmAnmatMedicamentos : Edl256.cmCRUD
    {
        #region Fields
        private string _gtin;
        private string _descripcion;
        private string _presentacion;
        private string _gln;
        private string _laboratorio;
        private int _disposicionid;
        private string _disposicion;
        private int _formaid;
        private string _formafarmaceutica;
        private int _unidades;
        private bool? _active;
        private bool? _enabled = true;
        private DateTime _fechaalta;
        private DateTime _fechamodi;
        #endregion

        #region Properties

        [Edl256.Help(HelpText = "PrimaryKey")]
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; RaisePropertyChanged("Descripcion"); }
        }
        public string Presentacion
        {
            get { return _presentacion; }
            set { _presentacion = value; RaisePropertyChanged("Presentacion"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public int DisposicionID
        {
            get { return _disposicionid; }
            set { _disposicionid = value; RaisePropertyChanged("DisposicionID"); }
        }

        public string Laboratorio
        {
            get { return _laboratorio; }
            set { _laboratorio = value; RaisePropertyChanged("Laboratorio"); }
        }

        public string Disposicion
        {
            get { return _disposicion; }
            set { _disposicion = value; RaisePropertyChanged("Disposicion"); }
        }

        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (_active != true) retval = "gray";
                return retval;
            }
        }
        public int FormaID
        {
            get { return _formaid; }
            set { _formaid = value; RaisePropertyChanged("FormaID"); }
        }
        public string FormaFarmaceutica
        {
            get { return _formafarmaceutica; }
            set { _formafarmaceutica = value; RaisePropertyChanged("FormaFarmaceutica"); }
        }
        public int Unidades
        {
            get { return _unidades; }
            set { _unidades = value; RaisePropertyChanged("Unidades"); }
        }
        public DateTime FechaAlta
        {
            get { return _fechaalta; }
            set { _fechaalta = value; RaisePropertyChanged("FechaAlta"); }
        }
        public DateTime FechaModi
        {
            get { return _fechamodi; }
            set { _fechamodi = value; RaisePropertyChanged("FechaModi"); }
        }
        #endregion
    }
    #endregion

    #region cmCrudAnmatMedicamentos
    public class cmCrudAnmatMedicamentos : cmAnmatMedicamentos
    {
        public Edl256.FullObservableCollection<dgAnmatMonodrogas> Monodrogas = new Edl256.FullObservableCollection<dgAnmatMonodrogas>();

        #region ResetList
        public override void ResetList()
        {
            if (Monodrogas != null) Monodrogas.Clear();
        }
        #endregion
    }
    #endregion

    #region rfAnmatMedicamentos
    public class rfAnmatMedicamentos : Edl256.cmReps
    {
        public string GLN { get; set; }
        public int MonodrogaID { get; set; }
        public int FormaID { get; set; }
        public int DisposicionID { get; set; }
    }
    #endregion

    #region rpAnmatMedicamentos
    public class rpAnmatMedicamentos : cmAnmatMedicamentos
    {
        public int MonodrogaID;
    }
    #endregion

    #region rgAnmatAgentes
    public class rgAnmatAgentes : Edl256.cmBaseINPC
    {
        #region Fields
        private string _gln;
        private string _cuit;
        private string _descripcion;
        private int _atypeid;
        private int _localidadid;
        private int _provinciaid;
        private int _sumqtyreg;
        #endregion

        #region Properties
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; RaisePropertyChanged("Descripcion"); }
        }
        public int ATypeID
        {
            get { return _atypeid; }
            set { _atypeid = value; RaisePropertyChanged("ATypeID"); }
        }
        public int LocalidadID
        {
            get { return _localidadid; }
            set { _localidadid = value; RaisePropertyChanged("LocalidadID"); }
        }
        public int ProvinciaID
        {
            get { return _provinciaid; }
            set { _provinciaid = value; RaisePropertyChanged("ProvinciaID"); }
        }
        public int SumQtyReg
        {
            get { return _sumqtyreg; }
            set { _sumqtyreg = value; RaisePropertyChanged("SumQtyReg"); }
        }
        #endregion

        public List<SntDRO.agente> Detail = new List<SntDRO.agente>();
    }
    #endregion

    #region rgAnmatMedicamentos
    public class rgAnmatMedicamentos : Edl256.cmBaseINPC
    {
        #region Fields
        private string _gtin;
        private string _cuit;
        private string _descripcion;
        private int _monodrogaid;
        private int _sumqtyreg;
        #endregion

        #region Properties
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; RaisePropertyChanged("Descripcion"); }
        }
        public int MonodrogaID
        {
            get { return _monodrogaid; }
            set { _monodrogaid = value; RaisePropertyChanged("MonodrogaID"); }
        }
        public int SumQtyReg
        {
            get { return _sumqtyreg; }
            set { _sumqtyreg = value; RaisePropertyChanged("SumQtyReg"); }
        }
        #endregion

        public List<SntDRO.medicamento> Detail = new List<SntDRO.medicamento>();
    }
    #endregion

    #region rgAnmatStock
    public class rgAnmatStock : Edl256.cmBaseINPC
    {
        #region Fields
        private string _gtin;
        private string _gln;
        private string _nombremedicamento;
        private string _presentacionmedicamento;
        private int _cantidadmedicamento;
        private int _sumqtyreg;
        #endregion

        #region Properties
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public string NombreMedicamento
        {
            get { return _nombremedicamento; }
            set { _nombremedicamento = value; RaisePropertyChanged("NombreMedicamento"); }
        }
        public string PresentacionMedicamento
        {
            get { return _presentacionmedicamento; }
            set { _presentacionmedicamento = value; RaisePropertyChanged("PresentacionMedicamento"); }
        }
        public int CantidadMedicamento
        {
            get { return _cantidadmedicamento; }
            set { _cantidadmedicamento = value; RaisePropertyChanged("CantidadMedicamento"); }
        }
        public int SumQtyReg
        {
            get { return _sumqtyreg; }
            set { _sumqtyreg = value; RaisePropertyChanged("SumQtyReg"); }
        }
        #endregion

        public List<SntDRO.stock> Detail = new List<SntDRO.stock>();
    }
    #endregion

    #region rgAnmatTransacAlertadas
    public class rgAnmatTransacAlertadas : Edl256.cmBaseINPC
    {
        #region Fields
        private string _idtransnum;
        private string _glnorigen;
        private string _glndestino;
        private string _gtin;
        private int _idevento;
        private string _remito;
        private string _factura;
        private DateTime _fechaoperaciondesde = new DateTime(2001, 01, 01);
        private DateTime _fechaoperacionhasta = new DateTime(2001, 01, 01);
        private DateTime _fechatransacciondesde = new DateTime(2001, 01, 01);
        private DateTime _fechatransaccionhasta = new DateTime(2001, 01, 01);
        private DateTime _fechavencimientodesde = new DateTime(2001, 01, 01);
        private DateTime _fechavencimientohasta = new DateTime(2001, 01, 01);
        private int _sumqtyreg;
        #endregion

        #region Properties
        public string IdTransNum
        {
            get { return _idtransnum; }
            set
            {
                _idtransnum = value;
                RaisePropertyChanged("IDTransNum");
                RaisePropertyChanged("TransNum");
            }
        }
        public long TransNum
        {
            get
            {
                long retval = 0;
                if (!String.IsNullOrEmpty(IdTransNum))
                {
                    retval = Convert.ToInt64(IdTransNum);
                }
                return retval;
            }
        }
        public string GlnDestino
        {
            get { return _glndestino; }
            set { _glndestino = value; RaisePropertyChanged("GlnDestino"); }
        }
        public string GlnOrigen
        {
            get { return _glnorigen; }
            set { _glnorigen = value; RaisePropertyChanged("GlnOrigen"); }
        }
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public int IdEvento
        {
            get { return _idevento; }
            set { _idevento = value; RaisePropertyChanged("IdEvento"); }
        }
        public string Remito
        {
            get { return _remito; }
            set { _remito = value; RaisePropertyChanged("Remito"); }
        }
        public string Factura
        {
            get { return _factura; }
            set { _factura = value; RaisePropertyChanged("Factura"); }
        }
        public DateTime FechaOperacionDesde
        {
            get { return _fechaoperaciondesde; }
            set { _fechaoperaciondesde = value; RaisePropertyChanged("FechaOperacionDesde"); }
        }
        public DateTime FechaOperacionHasta
        {
            get { return _fechaoperacionhasta; }
            set { _fechaoperacionhasta = value; RaisePropertyChanged("FechaOperacionHasta"); }
        }
        public DateTime FechaTransaccionDesde
        {
            get { return _fechatransacciondesde; }
            set { _fechatransacciondesde = value; RaisePropertyChanged("FechaTransaccionDesde"); }
        }
        public DateTime FechaTransaccionHasta
        {
            get { return _fechatransaccionhasta; }
            set { _fechatransaccionhasta = value; RaisePropertyChanged("FechaTransaccionHasta"); }
        }
        public DateTime FechaVencimientoDesde
        {
            get { return _fechavencimientodesde; }
            set { _fechavencimientodesde = value; RaisePropertyChanged("FechaVencimientoDesde"); }
        }
        public DateTime FechaVencimientoHasta
        {
            get { return _fechavencimientohasta; }
            set { _fechavencimientohasta = value; RaisePropertyChanged("FechaVencimientoHasta"); }
        }
        public int SumQtyReg
        {
            get { return _sumqtyreg; }
            set { _sumqtyreg = value; RaisePropertyChanged("SumQtyReg"); }
        }
        #endregion

        public List<SntDRO.transacalertada> Detail = new List<SntDRO.transacalertada>();
    }
    #endregion

    #region rgAnmatTransacNoConfirmadas
    public class rgAnmatTransacNoConfirmadas : Edl256.cmBaseINPC
    {
        #region Fields
        private string _idtransnum;
        private string _glninformador;
        private string _glnorigen;
        private string _gtin;
        private int _idevento;
        private int _idestado;
        private string _remito;
        private string _factura;
        private string _lote;
        private string _serie;
        private DateTime _fechaoperaciondesde = new DateTime(2001, 01, 01);
        private DateTime _fechaoperacionhasta = new DateTime(2001, 01, 01);
        private DateTime _fechatransacciondesde = new DateTime(2001, 01, 01);
        private DateTime _fechatransaccionhasta = new DateTime(2001, 01, 01);
        private DateTime _fechavencimientodesde = new DateTime(2001, 01, 01);
        private DateTime _fechavencimientohasta = new DateTime(2001, 01, 01);
        private int _sumqtyreg;
        #endregion

        #region Properties
        public string IdTransNum
        {
            get { return _idtransnum; }
            set { _idtransnum = value; 
                RaisePropertyChanged("IDTransNum");
                RaisePropertyChanged("TransNum");
            }
        }
        public long TransNum
        {
            get 
            {
                long retval = 0;
                if(!String.IsNullOrEmpty(IdTransNum))
                {
                    retval = Convert.ToInt64(IdTransNum);
                }
                return retval; 
            }
        }
        public string GlnInformador
        {
            get { return _glninformador; }
            set { _glninformador = value; RaisePropertyChanged("GlnInformador"); }
        }
        public string GlnOrigen
        {
            get { return _glnorigen; }
            set { _glnorigen = value; RaisePropertyChanged("GlnOrigen"); }
        }
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public int IdEvento
        {
            get { return _idevento; }
            set { _idevento = value; RaisePropertyChanged("IdEvento"); }
        }
        public int IdEstado
        {
            get { return _idestado; }
            set { _idestado = value; RaisePropertyChanged("IdEstado"); }
        }
        public string Remito
        {
            get { return _remito; }
            set { _remito = value; RaisePropertyChanged("Remito"); }
        }
        public string Factura
        {
            get { return _factura; }
            set { _factura = value; RaisePropertyChanged("Factura"); }
        }
        public string Lote
        {
            get { return _lote; }
            set { _lote = value; RaisePropertyChanged("Lote"); }
        }
        public string Serie
        {
            get { return _serie; }
            set { _serie = value; RaisePropertyChanged("Serie"); }
        }
        public DateTime FechaOperacionDesde
        {
            get { return _fechaoperaciondesde; }
            set { _fechaoperaciondesde = value; RaisePropertyChanged("FechaOperacionDesde"); }
        }
        public DateTime FechaOperacionHasta
        {
            get { return _fechaoperacionhasta; }
            set { _fechaoperacionhasta = value; RaisePropertyChanged("FechaOperacionHasta"); }
        }
        public DateTime FechaTransaccionDesde
        {
            get { return _fechatransacciondesde; }
            set { _fechatransacciondesde = value; RaisePropertyChanged("FechaTransaccionDesde"); }
        }
        public DateTime FechaTransaccionHasta
        {
            get { return _fechatransaccionhasta; }
            set { _fechatransaccionhasta = value; RaisePropertyChanged("FechaTransaccionHasta"); }
        }
        public DateTime FechaVencimientoDesde
        {
            get { return _fechavencimientodesde; }
            set { _fechavencimientodesde = value; RaisePropertyChanged("FechaVencimientoDesde"); }
        }
        public DateTime FechaVencimientoHasta
        {
            get { return _fechavencimientohasta; }
            set { _fechavencimientohasta = value; RaisePropertyChanged("FechaVencimientoHasta"); }
        }
        public int SumQtyReg
        {
            get { return _sumqtyreg; }
            set { _sumqtyreg = value; RaisePropertyChanged("SumQtyReg"); }
        }
        #endregion

        public List<SntDRO.transacnoconfirmada> Detail = new List<SntDRO.transacnoconfirmada>();
    }
    #endregion

    #region rgAnmatTransacInformadas
    public class rgAnmatTransacInformadas : Edl256.cmBaseINPC
    {
        #region Fields
        private string _idtransnum;
        private string _glnorigen;
        private string _glndestino;
        private string _gtin;
        private int _idevento;
        private int _idestado;
        private string _remito;
        private string _factura;
        private DateTime _fechaoperaciondesde = new DateTime(2001, 01, 01);
        private DateTime _fechaoperacionhasta = new DateTime(2001, 01, 01);
        private DateTime _fechatransacciondesde = new DateTime(2001, 01, 01);
        private DateTime _fechatransaccionhasta = new DateTime(2001, 01, 01);
        private DateTime _fechavencimientodesde = new DateTime(2001, 01, 01);
        private DateTime _fechavencimientohasta = new DateTime(2001, 01, 01);
        private int _sumqtyreg;
        #endregion

        #region Properties
        public string IdTransNum
        {
            get { return _idtransnum; }
            set
            {
                _idtransnum = value;
                RaisePropertyChanged("IDTransNum");
                RaisePropertyChanged("TransNum");
            }
        }
        public long TransNum
        {
            get
            {
                long retval = 0;
                if (!String.IsNullOrEmpty(IdTransNum))
                {
                    retval = Convert.ToInt64(IdTransNum);
                }
                return retval;
            }
        }
        public string GlnDestino
        {
            get { return _glndestino; }
            set { _glndestino = value; RaisePropertyChanged("GlnDestino"); }
        }
        public string GlnOrigen
        {
            get { return _glnorigen; }
            set { _glnorigen = value; RaisePropertyChanged("GlnOrigen"); }
        }
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public int IdEvento
        {
            get { return _idevento; }
            set { _idevento = value; RaisePropertyChanged("IdEvento"); }
        }
        public int IdEstado
        {
            get { return _idestado; }
            set { _idestado = value; RaisePropertyChanged("IdEstado"); }
        }
        public string Remito
        {
            get { return _remito; }
            set { _remito = value; RaisePropertyChanged("Remito"); }
        }
        public string Factura
        {
            get { return _factura; }
            set { _factura = value; RaisePropertyChanged("Factura"); }
        }
        public DateTime FechaOperacionDesde
        {
            get { return _fechaoperaciondesde; }
            set { _fechaoperaciondesde = value; RaisePropertyChanged("FechaOperacionDesde"); }
        }
        public DateTime FechaOperacionHasta
        {
            get { return _fechaoperacionhasta; }
            set { _fechaoperacionhasta = value; RaisePropertyChanged("FechaOperacionHasta"); }
        }
        public DateTime FechaTransaccionDesde
        {
            get { return _fechatransacciondesde; }
            set { _fechatransacciondesde = value; RaisePropertyChanged("FechaTransaccionDesde"); }
        }
        public DateTime FechaTransaccionHasta
        {
            get { return _fechatransaccionhasta; }
            set { _fechatransaccionhasta = value; RaisePropertyChanged("FechaTransaccionHasta"); }
        }
        public DateTime FechaVencimientoDesde
        {
            get { return _fechavencimientodesde; }
            set { _fechavencimientodesde = value; RaisePropertyChanged("FechaVencimientoDesde"); }
        }
        public DateTime FechaVencimientoHasta
        {
            get { return _fechavencimientohasta; }
            set { _fechavencimientohasta = value; RaisePropertyChanged("FechaVencimientoHasta"); }
        }
        public int SumQtyReg
        {
            get { return _sumqtyreg; }
            set { _sumqtyreg = value; RaisePropertyChanged("SumQtyReg"); }
        }
        #endregion

        public List<SntDRO.transacinformada> Detail = new List<SntDRO.transacinformada>();
    }
    #endregion
}

