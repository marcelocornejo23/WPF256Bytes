using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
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
        public string ProvinceName { get; set; }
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
        private string _provincename;
        private string _localidad;
        private string _direccion;
        private string _numero;
        private string _entrecalle1;
        private string _entrecalle2;
        private string _email;
        private string _telefono;
        private string _fechaalta;
        private string _fechabaja;
        private string _fechamodi;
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

        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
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
        public string FechaAlta
        {
            get { return _fechaalta; }
            set { _fechaalta = value; RaisePropertyChanged("FechaAlta"); }
        }
        public string FechaBaja
        {
            get { return _fechabaja; }
            set { _fechabaja = value; RaisePropertyChanged("FechaBaja"); }
        }
        public string FechaModi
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
        private string _fechaalta;
        private string _fechamodi;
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
        public string FechaAlta
        {
            get { return _fechaalta; }
            set { _fechaalta = value; RaisePropertyChanged("FechaAlta"); }
        }
        public string FechaModi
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

    #region dgAnmatAgentes
    public class dgAnmatAgentes: Edl256.dgRow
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
        private string _provincia;
        private string _localidad;
        private string _direccion;
        private string _numero;
        private string _entrecalle1;
        private string _entrecalle2;
        private string _email;
        private string _telefono;
        private string _fechaalta;
        private string _fechabaja;
        private string _fechamodi;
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
        public string FechaAlta
        {
            get { return _fechaalta; }
            set { _fechaalta = value; RaisePropertyChanged("FechaAlta"); }
        }
        public string FechaBaja
        {
            get { return _fechabaja; }
            set { _fechabaja = value; RaisePropertyChanged("FechaBaja"); }
        }
        public string FechaModi
        {
            get { return _fechamodi; }
            set { _fechamodi = value; RaisePropertyChanged("FechaModi"); }
        }
        #endregion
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
        #endregion

        public Edl256.FullObservableCollection<dgAnmatAgentes> Detail = new Edl256.FullObservableCollection<dgAnmatAgentes>();
    }
    #endregion
}

