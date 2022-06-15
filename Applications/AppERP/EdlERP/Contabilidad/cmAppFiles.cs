using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Contabilidad
{
    #region rpAppFiles
    public class rpAppFiles : Edl256.cmReps
    {
        public int ProvinceID { get; set; }
    }
    #endregion

    #region dgFiles
    public class dgFiles : Edl256.dgRow
    {
        private string _filetypename;
        private string _aplicativo;
        private string _periodo;
        private bool _process;
        public string FileTypeName
        {
            get { return _filetypename; }
            set
            {
                _filetypename = value;
                RaisePropertyChanged("FileTypeName");
                RaisePropertyChanged("FileName");
            }
        }
        public string Aplicativo
        {
            get { return _aplicativo; }
            set
            {
                _aplicativo = value;
                RaisePropertyChanged("Aplicativo");
                RaisePropertyChanged("FileName");
            }
        }
        public string Periodo
        {
            get { return _periodo; }
            set
            {
                _periodo = value;
                RaisePropertyChanged("Periodo");
                RaisePropertyChanged("FileName");
            }
        }

        public string FileName
        {
            get
            {
                string aplicativo = "";
                string filetypename = FileTypeName;
                switch(Aplicativo)
                {
                    case "LibroVentas":
                    case "LibroCompras":
                        aplicativo = "Libro";
                        break;
                    case "AlicuotasVentas":
                    case "AlicuotasCompras":
                        aplicativo = "Alicuotas";
                        filetypename = FileTypeName.Replace(" ALICUOTAS", "");
                        break;
                    default:
                        aplicativo = Aplicativo;
                        break;
                }
                return ((String.IsNullOrEmpty(filetypename) ? "" : filetypename.Replace(" ", "-")) + "-" +
                    (String.IsNullOrEmpty(Periodo) ? "" : Periodo) + "-" +
                    (String.IsNullOrEmpty(aplicativo) ? "" : aplicativo)).ToUpper() + "-" +
                    Edl256.Helper.DateToYYYYMMDD(DateTime.Now) + ".TXT";

            }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        public string Flag { get; set; }
        public string ErrorMsg { get; set; }
    }
    #endregion

    #region dgFileTypes
    public class dgFileTypes : Edl256.dgRow
    {
        private int _filetypeid;
        private string _filetypename;
        private bool _process;
        public int FileTypeID
        {
            get { return _filetypeid; }
            set { _filetypeid = value; RaisePropertyChanged("FileTypeID"); }
        }
        public string FileTypeName
        {
            get { return _filetypename; }
            set { _filetypename = value; RaisePropertyChanged("FileTypeName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
    }
    #endregion

    #region cmPerRetenciones
    public class cmPerRetenciones : Edl256.cmBaseINPC
    {
        private string _filetypename;
        private string _frecuencia;
        private string _aplicativo;
        private string _doc;
        private int _cbtetipo;
        private string _doclet;
        private int _docpto;
        private int _docnum;
        private string _cuit;
        private int _ivaid;
        private string _ingbinsc;
        private int _ingbtypeid;
        private string _gciainsc;
        private int _gciatypeid;
        private int _gciainscid;
        private DateTime _docdate;
        private DateTime _regdate;
        private decimal _amountgrav;
        private decimal _tasa;
        private decimal _amounttax;
        private string _afipcode;
        private string _asodoc="";
        private int _asocbtetipo;
        private string _asolet="";
        private int _asopto;
        private int _asonum;
        private int _cerpto;
        private string _cernum;
        private decimal _perexclusion;
        private int _tiporegimen;
        private int _tipooperacion;
        public string FileTypeName
        {
            get { return _filetypename; }
            set { _filetypename = value; RaisePropertyChanged("FileTypeName"); }
        }
        public int CbteTipo
        {
            get { return _cbtetipo; }
            set { _cbtetipo = value; RaisePropertyChanged("CbteTipo"); }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                RaisePropertyChanged("Aplicativo");
            }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value;
                RaisePropertyChanged("DocPto");
                RaisePropertyChanged("Comprobante");
            }
        }
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value;
                RaisePropertyChanged("DocNum");
                RaisePropertyChanged("Comprobante");
            }
        }
        public string Comprobante
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = Edl256.Helper.StrZero(_docpto, 4) + Edl256.Helper.StrZero(DocNum, 8);
                }
                return RetVal;
            }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }

        public DateTime RegDate
        {
            get { return _regdate; }
            set
            {
                _regdate = value;
                RaisePropertyChanged("RegDate");
                RaisePropertyChanged("Periodo");
            }
        }
        public string Aplicativo
        {
            get { return _aplicativo; }
            set
            {
                _aplicativo = value;
                if (!String.IsNullOrEmpty(_aplicativo))
                    _aplicativo = _aplicativo == "Arciva" & Doc == "NC" ? "ArcivaNC" : _aplicativo;
                RaisePropertyChanged("Aplicativo");
            }
        }
        public string Frecuecia
        {
            get { return _frecuencia; }
            set
            {
                _frecuencia = value;
                RaisePropertyChanged("Frecuencia");
                RaisePropertyChanged("Periodo");
            }
        }
        public string Periodo
        {
            get
            {
                string RetVal = Edl256.Helper.DateToYYYYMMDD(RegDate);
                RetVal = RetVal.Substring(0, 6) + (Frecuecia == "M" ? "00" : (RegDate.Day < 16 ? "01" : "02"));
                return RetVal;
            }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public int IvaID
        {
            get { return _ivaid; }
            set { _ivaid = value; RaisePropertyChanged("IvaID"); }
        }
        public string IngBInsc
        {
            get { return _ingbinsc; }
            set { _ingbinsc = value; RaisePropertyChanged("IngBInsc"); }
        }
        public int IngBTypeID
        {
            get { return _ingbtypeid; }
            set { _ingbtypeid = value; RaisePropertyChanged("IngBTypeID"); }
        }
        public string GciaInsc
        {
            get { return _gciainsc; }
            set { _gciainsc = value; RaisePropertyChanged("GciaInsc"); }
        }
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
        public int GciaInscID
        {
            get { return _gciainscid; }
            set { _gciainscid = value; RaisePropertyChanged("GciaInscID"); }
        }
        public string AfipCode
        {
            get { return _afipcode; }
            set { _afipcode = value; RaisePropertyChanged("AfipCode"); }
        }
        public decimal AmountGrav
        {
            get { return _amountgrav; }
            set { _amountgrav = value; RaisePropertyChanged("AmountGrav"); }
        }
        public decimal Tasa
        {
            get { return _tasa; }
            set { _tasa = value; RaisePropertyChanged("Tasa"); }
        }
        public decimal AmountTax
        {
            get { return _amounttax; }
            set { _amounttax = value; RaisePropertyChanged("AmountTax"); }
        }

        public int AsoCbteTipo
        {
            get { return _asocbtetipo; }
            set { _asocbtetipo = value; RaisePropertyChanged("AsoCbteTipo"); }
        }
        public string AsoDoc
        {
            get { return _asodoc; }
            set { _asodoc = value; RaisePropertyChanged("AsoDoc"); }
        }
        public string AsoLet
        {
            get { return _asolet; }
            set { _asolet = value; RaisePropertyChanged("AsoLet"); }
        }
        public int AsoPto
        {
            get { return _asopto; }
            set { _asopto = value; RaisePropertyChanged("AsoPto"); }
        }
        public int AsoNum
        {
            get { return _asonum; }
            set { _asonum = value; RaisePropertyChanged("AsoNum"); }
        }
        public int CerPto
        {
            get { return _cerpto; }
            set { _cerpto = value; RaisePropertyChanged("CerPto"); }
        }
        public string CerNum
        {
            get { return _cernum; }
            set { _cernum = value; RaisePropertyChanged("CerNum"); }
        }
        public decimal PerExclusion
        {
            get { return _perexclusion; }
            set { _perexclusion = value; RaisePropertyChanged("PerExclusion"); }
        }
        public int TipoRegimen
        {
            get { return _tiporegimen; }
            set { _tiporegimen = value; RaisePropertyChanged("TipoRegimen"); }
        }
        public int TipoOperacion
        {
            get { return _tipooperacion; }
            set { _tipooperacion = value; RaisePropertyChanged("TipoOperacion"); }
        }
    }
    #endregion

    #region cmIvaDigital
    public class cmIvaDigital : Edl256.cmBaseINPC
    {
        private string _filetypename;
        private string _aplicativo;

        private DateTime _docdate;
        private DateTime _duedate;
        private DateTime _regdate;
        private int _cbtetipo;
        private string _doc;
        private string _doclet;
        private int _docpto;
        private int _docnum;

        private string _cuit;
        private string _taxname;

        private decimal _amount;
        private decimal _amountgrav;
        private decimal _amountngra;
        private decimal _amountiva;
        private int _ivatasas;
        private decimal _amountpiva;
        private decimal _amountpibr;
        private decimal _amountpmun;
        private decimal _amountiint;
        private decimal _amountotri;
        private decimal _amountexe;

        private string _codigomoneda;
        private decimal _tipocambio;
        private string _codigooperacion;
        public string FileTypeName
        {
            get { return _filetypename; }
            set { _filetypename = value; RaisePropertyChanged("FileTypeName"); }
        }
        public string Aplicativo
        {
            get { return _aplicativo; }
            set { _aplicativo = value; RaisePropertyChanged("Aplicativo"); }
        }

        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public DateTime DueDate
        {
            get { return _duedate; }
            set { _duedate = value; RaisePropertyChanged("DueDate"); }
        }
        public DateTime RegDate
        {
            get { return _regdate; }
            set
            {
                _regdate = value;
                RaisePropertyChanged("RegDate");
                RaisePropertyChanged("Periodo");
            }
        }
        public string Periodo
        {
            get
            {
                string RetVal = Edl256.Helper.DateToYYYYMMDD(RegDate);
                RetVal = RetVal.Substring(0, 6);
                return RetVal;
            }
        }
        public int CbteTipo
        {
            get { return _cbtetipo; }
            set { _cbtetipo = value; RaisePropertyChanged("CbteTipo"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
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

        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string TaxName
        {
            get { return _taxname; }
            set { _taxname = value; RaisePropertyChanged("TaxName"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public decimal AmountGrav
        {
            get { return _amountgrav; }
            set { _amountgrav = value; RaisePropertyChanged("AmountGrav"); }
        }
        public decimal AmountNGra
        {
            get { return _amountngra; }
            set { _amountngra = value; RaisePropertyChanged("AmountNGra"); }
        }
        public decimal AmountIva
        {
            get { return _amountiva; }
            set { _amountiva = value; RaisePropertyChanged("AmountIva"); }
        }
        public int IvaTasas
        {
            get { return _ivatasas; }
            set { _ivatasas = value; RaisePropertyChanged("IvaTasas"); }
        }
        public decimal AmountPIva
        {
            get { return _amountpiva; }
            set { _amountpiva = value; RaisePropertyChanged("AmountPIva"); }
        }
        public decimal AmountPIBr
        {
            get { return _amountpibr; }
            set { _amountpibr = value; RaisePropertyChanged("AmountPIBr"); }
        }
        public decimal AmountPMun
        {
            get { return _amountpmun; }
            set { _amountpmun = value; RaisePropertyChanged("AmountPMun"); }
        }
        public decimal AmountIInt
        {
            get { return _amountiint; }
            set { _amountiint = value; RaisePropertyChanged("AmountIInt"); }
        }
        public decimal AmountOTri
        {
            get { return _amountotri; }
            set { _amountotri = value; RaisePropertyChanged("AmountOTri"); }
        }
        public decimal AmountExe
        {
            get { return _amountexe; }
            set { _amountexe = value; RaisePropertyChanged("AmountExe"); }
        }
        public string CodigoMoneda
        {
            get { return _codigomoneda; }
            set { _codigomoneda = value; RaisePropertyChanged("CodigoMoneda"); }
        }
        public decimal TipoCambio
        {
            get { return _tipocambio; }
            set { _tipocambio = value; RaisePropertyChanged("TipoCambio"); }
        }
        public string CodigoOperacion
        {
            get { return _codigooperacion; }
            set { _codigooperacion = value; RaisePropertyChanged("CodigoOperacion"); }
        }
    }
    #endregion

    #region cmIvaDigitalAlicuotas
    public class cmIvaDigitalAlicuotas : Edl256.cmBaseINPC
    {
        private string _filetypename;
        private string _aplicativo;
        private DateTime _regdate;
        private int _cbtetipo;
        private int _docpto;
        private int _docnum;
        private string _cuit;
        private decimal _amountgrav;
        private int _ivacodigo;
        private decimal _amountiva;

        public string FileTypeName
        {
            get { return _filetypename; }
            set { _filetypename = value; RaisePropertyChanged("FileTypeName"); }
        }
        public string Aplicativo
        {
            get { return _aplicativo; }
            set { _aplicativo = value; RaisePropertyChanged("Aplicativo"); }
        }
        public DateTime RegDate
        {
            get { return _regdate; }
            set
            {
                _regdate = value;
                RaisePropertyChanged("RegDate");
                RaisePropertyChanged("Periodo");
            }
        }
        public string Periodo
        {
            get
            {
                string RetVal = Edl256.Helper.DateToYYYYMMDD(RegDate);
                RetVal = RetVal.Substring(0, 6);
                return RetVal;
            }
        }
        public int CbteTipo
        {
            get { return _cbtetipo; }
            set { _cbtetipo = value; RaisePropertyChanged("CbteTipo"); }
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
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public decimal AmountGrav
        {
            get { return _amountgrav; }
            set { _amountgrav = value; RaisePropertyChanged("AmountGrav"); }
        }
        public int IvaCodigo
        {
            get { return _ivacodigo; }
            set { _ivacodigo = value; RaisePropertyChanged("IvaCodigo"); }
        }
        public decimal AmountIva
        {
            get { return _amountiva; }
            set { _amountiva = value; RaisePropertyChanged("AmountIva"); }
        }
    }
    #endregion
    public class cmAppFile : Edl256.cmProc
    {
        private bool _writeschema;
        public bool WriteSchema
        {
            get { return _writeschema; }
            set { _writeschema = value; RaisePropertyChanged("WriteSchema"); }
        }

        #region Collections
        public Edl256.FullObservableCollection<dgFileTypes> FileTypes = new Edl256.FullObservableCollection<dgFileTypes>();
        public Edl256.FullObservableCollection<dgFiles> Files = new Edl256.FullObservableCollection<dgFiles>();
        public List<cmPerRetenciones> PerRetenciones = new List<cmPerRetenciones>();
        public List<cmIvaDigital> IvaDigital = new List<cmIvaDigital>();
        public List<cmIvaDigitalAlicuotas> IvaDigitalAlicuotas = new List<cmIvaDigitalAlicuotas>();
        #endregion

        #region Constructor
        public cmAppFile()
        {
            Files.CollectionChanged += Files_CollectionChanged;
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 0,
                FileTypeName = "PERCEPCIONES IB ACTIVO",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 1,
                FileTypeName = "PERCEPCIONES IB PASIVO",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 2,
                FileTypeName = "RETENCIONES IB ACTIVO",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 3,
                FileTypeName = "RETENCIONES IB PASIVO",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 4,
                FileTypeName = "RETENCIONES GANANCIAS",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 5,
                FileTypeName = "IVA VENTAS DIGITAL",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 6,
                FileTypeName = "IVA COMPRAS DIGITAL",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 7,
                FileTypeName = "IVA VENTAS DIGITAL ALICUOTAS",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 8,
                FileTypeName = "IVA COMPRAS DIGITAL ALICUOTAS",
                Process = false
            });
        }
        #endregion

        #region Totales
        private void Files_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("QtyFiles");
        }
        public int QtyFiles
        {
            get { return Files.Count(); }
        }
        #endregion

        #region SetCollection
        public void SetCollection()
        {
            Files.Clear();
            Files.AddRange(from p in PerRetenciones
                           group p by new { p.FileTypeName, p.Aplicativo, p.Periodo } into grupo
                           select new dgFiles()
                           {
                               FileTypeName = grupo.Key.FileTypeName,
                               Aplicativo = grupo.Key.Aplicativo,
                               Periodo = grupo.Key.Periodo
                           });
            Files.AddRange(from p in IvaDigital
                           group p by new { p.FileTypeName, p.Aplicativo, p.Periodo } into grupo
                           select new dgFiles()
                           {
                               FileTypeName = grupo.Key.FileTypeName,
                               Aplicativo = grupo.Key.Aplicativo,
                               Periodo = grupo.Key.Periodo
                           });
            Files.AddRange(from p in IvaDigitalAlicuotas
                           group p by new { p.FileTypeName, p.Aplicativo, p.Periodo } into grupo
                           select new dgFiles()
                           {
                               FileTypeName = grupo.Key.FileTypeName,
                               Aplicativo = grupo.Key.Aplicativo,
                               Periodo = grupo.Key.Periodo
                           });
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Files != null) Files.Clear();
            if (PerRetenciones != null) PerRetenciones.Clear();
            if (IvaDigital != null) IvaDigital.Clear();
            if (IvaDigitalAlicuotas != null) IvaDigitalAlicuotas.Clear();
        }
        #endregion
    }

    #region ffSircar1Per
    public class ffSircar1Per : Edl256.dtFileFormat
    {
        public ffSircar1Per()
        {
            DateFolderType = "M";
            DecimalSeparator = ".";
            Separator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Renglon", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteTipo", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "FechaPercepcion", MaxLength = 10, Format = "ddMMyyyy" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "MontoSujeto", MaxLength = 12, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Alicuota", MaxLength = 6, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "MontoPercibido", MaxLength = 12, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "TipoRegimen", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
        }

        public int GetComprobanteTipo(string Doc, int CbteTipo)
        {
            int RetVal = 0;
            switch (Doc)
            {
                case "FC":
                    RetVal = CbteTipo == 19 ? 5 : 1;
                    break;
                case "NC":
                    RetVal = CbteTipo == 21 ? 106 : 102;
                    break;
                case "ND":
                    RetVal = CbteTipo == 20 ? 6 : 2;
                    break;
            }
            return RetVal;
        }
        public int borrarGetTipoRegimen(string Juridisccion)
        {
            int RetVal = 0;
            switch (Juridisccion)
            {
                case "921": //santa fe
                    RetVal = 559;
                    break;
                case "912": //la rioja
                    RetVal = 1;
                    break;
                case "904": //cordoba
                    RetVal = 15;
                    break;
                case "906": //chaco
                    RetVal = 14;
                    break;
                case "908": //entre rios
                    RetVal = 11;
                    break;
                case "914": //misiones
                    RetVal = 22;
                    break;
                case "917": //salta
                    RetVal = 14;
                    break;
                case "919": //san luis
                    RetVal = 209;
                    break;
            }
            return RetVal;
        }
    }
    #endregion

    #region ffSircar2Per
    public class ffSircar2Per : ffSircar1Per
    {
        public ffSircar2Per()
        {
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "TipoOperacion", MaxLength = 1 });
        }

        public int borrarGetTipoOperacion(string Juridisccion, int IngBTypeID)
        {
            int RetVal = 0;
            switch (Juridisccion)
            {
                case "904": //cordoba
                    RetVal = 1;
                    break;
                case "914": //misiones
                    RetVal = 1;
                    //1-aplicacion de padron
                    //2-sujeto exento o sujeto excluido
                    //3-sujeto no contribuyente y/o operaciones excluidas
                    //4-operacion excluida por RG44/2018
                    //5-operacion percibida / retenida por otro regimen
                    //6-operacion no comprendida en ningun regimen
                    break;
            }
            return RetVal;
        }
    }
    #endregion

    #region ffSircar1Ret
    public class ffSircar1Ret : Edl256.dtFileFormat
    {
        public ffSircar1Ret()
        {
            DateFolderType = "M";
            DecimalSeparator = ".";
            Separator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Renglon", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteOrigen", MaxLength = 1 });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteTipo", MaxLength = 1 });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "FechaRetencion", MaxLength = 10, Format = "ddMMyyyy" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "MontoSujeto", MaxLength = 12, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Alicuota", MaxLength = 6, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "MontoRetenido", MaxLength = 12, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "TipoRegimen", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
        }

        public int borrarGetTipoRegimen(string Juridisccion)
        {
            int RetVal = 0;
            switch (Juridisccion)
            {
                case "914": //misiones
                    RetVal = 13;
                    break;
                case "921": //santa fe
                    RetVal = 515;
                    break;
                case "912": //la rioja
                    RetVal = 1;
                    break;
            }
            return RetVal;
        }
    }
    #endregion

    #region ffSircar2Ret
    public class ffSircar2Ret : ffSircar1Ret
    {
        public ffSircar2Ret()
        {
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "TipoOperacion", MaxLength = 1 });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ConstanciaFecha", MaxLength = 10, Format = "ddMMyyyy" });
        }

        public int borrarGetTipoOperacion(string Juridisccion, int IngBTypeID)
        {
            int RetVal = 0;
            switch (Juridisccion)
            {
                case "904": //cordoba
                    RetVal = 1;
                    break;
                case "914": //misiones
                    RetVal = 1;
                    //1-aplicacion de padron
                    //2-sujeto exento o sujeto excluido
                    //3-sujeto no contribuyente y/o operaciones excluidas
                    //4-operacion excluida por RG44/2018
                    //5-operacion percibida / retenida por otro regimen
                    //6-operacion no comprendida en ningun regimen
                    break;
            }
            return RetVal;
        }
    }
    #endregion

    #region ffSiagerPer
    public class ffSiagerPer : Edl256.dtFileFormat
    {
        public ffSiagerPer()
        {
            DateFolderType = "M";
            DecimalSeparator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "FechaPercepcion", MaxLength = 10, Format = "ddMMyyyy" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteBase", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Alicuota", MaxLength = 6, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePercibido", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

    #region ffSiagerRet
    public class ffSiagerRet : Edl256.dtFileFormat
    {
        public ffSiagerRet()
        {
            DateFolderType = "M";
            DecimalSeparator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "FechaRetencion", MaxLength = 10, Format = "ddMMyyyy" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteFecha", MaxLength = 10, Format = "ddMMyyyy" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteBase", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Alicuota", MaxLength = 6, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteRetenido", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

    #region ffSiferePer
    public class ffSiferePer : Edl256.dtFileFormat
    {
        public ffSiferePer()
        {
            DateFolderType = "M";
            DecimalSeparator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Fecha", MaxLength = 10, Format = "ddMMyyyy" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteSucursal", MaxLength = 4, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteNumero", MaxLength = 8, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePercibido", MaxLength = 11, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

    #region ffSifereRet
    public class ffSifereRet : Edl256.dtFileFormat
    {
        public ffSifereRet()
        {
            DateFolderType = "M";
            DecimalSeparator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Fecha", MaxLength = 10, Format = "ddMMyyyy" });
            // "format='C' strzero muestra todos ceros si el valor es cero //
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteSucursal", MaxLength = 4, DecimalPrecision = 0, Format = "C" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteNumero", MaxLength = 16, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteRetenido", MaxLength = 11, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

    #region ffSicore
    public class ffSicore : Edl256.dtFileFormat
    {
        public ffSicore()
        {
            DateFolderType = "M";
            DecimalSeparator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteCodigo", MaxLength = 2, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteFecha", MaxLength = 10, Format = "ddMMyyyy" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteImporte", MaxLength = 16, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoImpuesto", MaxLength = 4, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoRegimen", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoOperacion", MaxLength = 1, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteBase", MaxLength = 14, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "FechaRetencion", MaxLength = 10, Format = "ddMMyyyy" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoCondicion", MaxLength = 2, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "RetencionSuspendido", MaxLength = 1, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteRetencion", MaxLength = 14, DecimalPrecision=2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PorcentajeExclusion", MaxLength = 6, DecimalPrecision=2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "DocumentoTipo", MaxLength = 2, DecimalPrecision = 0, Format = "Z" });
        }
    }
    #endregion

    #region ffIvaDigitalVentas
    public class ffIvaDigitalVentas : Edl256.dtFileFormat
    {
        public ffIvaDigitalVentas()
        {
            DateFolderType = "M";
            DecimalSeparator = "";
            Separator = "";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "FechaComprobante", MaxLength = 8, Format = "yyyyMMdd" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteTipo", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PuntoVenta", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteNumero", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteHasta", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoDocumentoComprador", MaxLength = 2, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "DocumentoComprador", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteTotal", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteNoGrav", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerNca", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteExento", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerNac", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerIva", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerIBr", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerMun", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteImpInt", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "TipoCambio", MaxLength = 10, DecimalPrecision = 6, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CantidadAlicuotas", MaxLength = 1, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteOtrTri", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "FechaVencimiento", MaxLength = 8, Format = "yyyyMMdd" });
        }
    }
    #endregion

    #region ffIvaDigitalAlicuotasVentas
    public class ffIvaDigitalAlicuotasVentas : Edl256.dtFileFormat
    {
        public ffIvaDigitalAlicuotasVentas()
        {
            DateFolderType = "M";
            DecimalSeparator = "";
            Separator = "";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteTipo", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PuntoVenta", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteNumero", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteGravado", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoAlicuota", MaxLength = 4, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImpuestoLiquidado", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

    #region ffIvaDigitalCompras
    public class ffIvaDigitalCompras : Edl256.dtFileFormat
    {
        public ffIvaDigitalCompras()
        {
            DateFolderType = "M";
            DecimalSeparator = "";
            Separator = "";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "FechaComprobante", MaxLength = 8, Format = "yyyyMMdd" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteTipo", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PuntoVenta", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteNumero", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteHasta", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoDocumentoVendedor", MaxLength = 2, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "DocumentoVendedor", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteTotal", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteNoGrav", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerNac", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteExento", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerIva", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerIBr", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImportePerMun", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteImpInt", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "TipoCambio", MaxLength = 10, DecimalPrecision = 6, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CantidadAlicuotas", MaxLength = 1, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteCreFis", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteOtrTri", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteIvaCom", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

    #region ffIvaDigitalAlicuotasCompras
    public class ffIvaDigitalAlicuotasCompras : Edl256.dtFileFormat
    {
        public ffIvaDigitalAlicuotasCompras()
        {
            DateFolderType = "M";
            DecimalSeparator = "";
            Separator = "";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteTipo", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PuntoVenta", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ComprobanteNumero", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoDocumentoVendedor", MaxLength = 2, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "DocumentoVendedor", MaxLength = 20, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImporteGravado", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CodigoAlicuota", MaxLength = 4, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ImpuestoLiquidado", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion
}
