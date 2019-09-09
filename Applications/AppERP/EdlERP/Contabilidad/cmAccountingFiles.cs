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
        private string _tipo;
        private string _aplicativo;
        private string _periodo;
        private bool _process;
        public string Tipo
        {
            get { return _tipo; }
            set
            {
                _tipo = value;
                RaisePropertyChanged("Tipo");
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
                return ((String.IsNullOrEmpty(Tipo) ? "" : Tipo) + "-" +
                    (String.IsNullOrEmpty(Periodo) ? "" : Periodo) + "-" +
                    (String.IsNullOrEmpty(Aplicativo) ? "" : Aplicativo)).ToUpper() + "-" +
                    Edl256.Helper.DateToYYYYMMDD(DateTime.Now) + ".TXT";

            }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        public string Flag { get; set; }
    }
    #endregion

    #region dgFileTypes
    public class dgFileTypes : Edl256.dgRow
    {
        private int _filetypeid;
        private string _filetypename;
        private string _tipo;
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
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; RaisePropertyChanged("Tipo"); }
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

        public List<cmPerRetenciones> SircarPer1 = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> SircarPer2 = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> SircarRet1 = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> SircarRet2 = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> SiagerPer = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> SiagerRet = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> Arciba = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> ArcibaNC = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> SiferePer = new List<cmPerRetenciones>();
        public List<cmPerRetenciones> SifereRet = new List<cmPerRetenciones>();
        #endregion

        public cmAccountingFile()
        {
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 1,
                FileTypeName = "PERCEPCIONES ACTIVO",
                Tipo = "PERACT",
                Process = true
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 2,
                FileTypeName = "PERCEPCIONES PASIVO",
                Tipo = "PERPAS",
                Process = true
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 3,
                FileTypeName = "RETENCIONES ACTIVO",
                Tipo = "RETACT",
                Process = true
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 4,
                FileTypeName = "RETENCIONES PASIVO",
                Tipo = "RETPAS",
                Process = true
            });
        }

        #region SetCollection
        public void SetCollection()
        {
            Files.Clear();
            Files.AddRange(from p in PercepcionesActivo
                           group p by new { p.Tipo, p.Aplicativo, p.Periodo } into grupo
                           select new dgFiles()
                           {
                               Tipo = grupo.Key.Tipo,
                               Aplicativo = grupo.Key.Aplicativo,
                               Periodo = grupo.Key.Periodo
                           });
            Files.AddRange(from p in PercepcionesPasivo
                           group p by new { p.Tipo, p.Aplicativo, p.Periodo } into grupo
                           select new dgFiles()
                           {
                               Tipo = grupo.Key.Tipo,
                               Aplicativo = grupo.Key.Aplicativo,
                               Periodo = grupo.Key.Periodo
                           });
            Files.AddRange(from p in RetencionesActivo
                           group p by new { p.Tipo, p.Aplicativo, p.Periodo } into grupo
                           select new dgFiles()
                           {
                               Tipo = grupo.Key.Tipo,
                               Aplicativo = grupo.Key.Aplicativo,
                               Periodo = grupo.Key.Periodo
                           });
            Files.AddRange(from p in RetencionesPasivo
                           group p by new { p.Tipo, p.Aplicativo, p.Periodo } into grupo
                           select new dgFiles()
                           {
                               Tipo = grupo.Key.Tipo,
                               Aplicativo = grupo.Key.Aplicativo,
                               Periodo = grupo.Key.Periodo
                           });

            SircarPer1.Clear();
            SircarPer1.AddRange(PercepcionesPasivo.Where(x => x.Aplicativo == "Sircar1").ToList());
            SircarPer2.Clear();
            SircarPer2.AddRange(PercepcionesPasivo.Where(x => x.Aplicativo == "Sircar2").ToList());
            SircarRet1.Clear();
            SircarRet1.AddRange(RetencionesPasivo.Where(x => x.Aplicativo == "Sircar1").ToList());
            SircarRet2.Clear();
            SircarRet2.AddRange(RetencionesPasivo.Where(x => x.Aplicativo == "Sircar2").ToList());

            SiagerPer.Clear();
            SiagerPer.AddRange(PercepcionesPasivo.Where(x => x.Aplicativo == "Siager").ToList());
            SiagerRet.Clear();
            SiagerRet.AddRange(RetencionesPasivo.Where(x => x.Aplicativo == "Siager").ToList());

            Arciba.Clear();
            Arciba.AddRange(PercepcionesPasivo.Where(x => x.Aplicativo == "Arciba" & x.Doc != "NC").ToList());
            Arciba.AddRange(RetencionesPasivo.Where(x => x.Aplicativo == "ArcibaNC" & x.Doc != "NC").ToList());

            ArcibaNC.Clear();
            ArcibaNC.AddRange(PercepcionesPasivo.Where(x => x.Aplicativo == "Arciba" & x.Doc == "NC").ToList());
            ArcibaNC.AddRange(RetencionesPasivo.Where(x => x.Aplicativo == "Arciba" & x.Doc == "NC").ToList());

            SiferePer.Clear();
            SiferePer.AddRange(PercepcionesActivo.Where(x => x.Aplicativo == "Sifere").ToList());
            SifereRet.Clear();
            SifereRet.AddRange(RetencionesActivo.Where(x => x.Aplicativo == "Sifere").ToList());
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Files != null) Files.Clear();
            if (PercepcionesActivo != null) PercepcionesActivo.Clear();
            if (PercepcionesPasivo != null) PercepcionesPasivo.Clear();
            if (RetencionesActivo != null) RetencionesActivo.Clear();
            if (RetencionesPasivo != null) RetencionesPasivo.Clear();
            if (SircarPer1 != null) SircarPer1.Clear();
            if (SircarPer2 != null) SircarPer2.Clear();
            if (SircarRet1 != null) SircarRet1.Clear();
            if (SircarRet2 != null) SircarRet2.Clear();
            if (SiagerPer != null) SiagerPer.Clear();
            if (SiagerRet != null) SiagerRet.Clear();
            if (Arciba != null) Arciba.Clear();
            if (ArcibaNC != null) ArcibaNC.Clear();
            if (SiferePer != null) SiferePer.Clear();
            if (SifereRet != null) SifereRet.Clear();
        }
        #endregion
    }

    #region cmPerRetenciones
    public class cmPerRetenciones : Edl256.cmBaseINPC
    {
        private string _tipo;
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
        private DateTime _docdate;
        private decimal _amountgrav;
        private decimal _tasa;
        private decimal _amounttax;
        private string _afipcode;

        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; RaisePropertyChanged("Tipo"); }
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
            set
            {
                _docdate = value;
                RaisePropertyChanged("DocDate");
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
                    _aplicativo = _aplicativo == "Arciva" & Doc == "NC" ? "ArcivaNC" : "Arciva";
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
                string RetVal = Edl256.Helper.DateToYYYYMMDD(DocDate);
                RetVal = RetVal.Substring(0, 6) + (Frecuecia == "M" ? "MM" : (DocDate.Day < 16 ? "PQ" : "SQ"));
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
