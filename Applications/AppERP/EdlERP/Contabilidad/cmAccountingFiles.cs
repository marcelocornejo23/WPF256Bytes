using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region dgFiles
    public class dgFiles : Edl256.dgRow
    {
        private string _filename;
        private bool _process;
        public string Flag { get; set; }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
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

    public class cmAccountingFile : Edl256.cmProc
    {
        #region Collections
        public Edl256.FullObservableCollection<dgFileTypes> FileTypes = new Edl256.FullObservableCollection<dgFileTypes>();
        public Edl256.FullObservableCollection<dgFiles> Files = new Edl256.FullObservableCollection<dgFiles>();

        public List<cmPerRetenciones> PercepcionesActivo = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> PercepcionesPasivo = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> RetencionesActivo = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> RetencionesPasivo = new List<cmPerRetenciones>();

        public List<cmPerRetenciones> Sircar = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> Siager = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> Arciba = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> Sifere = new List<cmPerRetenciones>();
        #endregion

        public cmAccountingFile()
        {
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 1,
                FileTypeName = "PERCEPCIONES ACTIVO",
                Process = true
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 2,
                FileTypeName = "PERCEPCIONES PASIVO",
                Process = true
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 3,
                FileTypeName = "RETENCIONES ACTIVO",
                Process = true
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 4,
                FileTypeName = "RETENCIONES PASIVO",
                Process = true
            });
        }

        #region ResetList
        public override void ResetList()
        {
            if (Files != null) Files.Clear();
            if (PercepcionesActivo != null) PercepcionesActivo.Clear();
            if (PercepcionesPasivo != null) PercepcionesPasivo.Clear();
            if (RetencionesActivo != null) RetencionesActivo.Clear();
            if (RetencionesPasivo != null) RetencionesPasivo.Clear();
            if (Sircar != null) Sircar.Clear();
            if (Siager!= null) Siager.Clear();
            if (Arciba != null) Arciba.Clear();
            if (Sifere != null) Sifere.Clear();
        }
        #endregion
    }

    #region cmPerRetenciones
    public class cmPerRetenciones : Edl256.cmBaseINPC
    {
        private string _doc;
        private int _cbtetipo;
        private string _doclet;
        private int _docpto;
        private int _docnum;
        private string _cuit;
        private DateTime _docdate;
        private decimal _amountgrav;
        private decimal _tasa;
        private decimal _amounttax;
        private string _afipcode;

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
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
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
    }
    #endregion
}
