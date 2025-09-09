using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    #region cmBaseINot
    public abstract class cmBaseINot : INotifyPropertyChanged
    {
        #region Implementacion INotifyPropertyChanged
        protected void RaisePropertyChanged(string propertyName)
        {
            var handler = PropertyChanged;

            if (handler != null)
            {
                handler(this,
                        new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        #endregion
    }
    #endregion

    #region cmBaseINPC
    /// <summary>
    /// Es una entidad base que implementa las interfaces INotifyPropertyChanged, 
    /// IClonable, IDataErrorInfo, ademas contiene los siguientes metodos que se
    /// utilizan en el manejo de colecciones (ItemList,ResetList,RemoveInvalidItems,
    /// DuplicateItemList,DropItemList,AfterDropItem).
    /// </summary>
    public abstract class cmBaseINPC : INotifyPropertyChanged, ICloneable, IDataErrorInfo
    {
        public cmBaseINPC()
        {
            Init();
        }
        public virtual void Init() { }

        #region Implementacion INotifyPropertyChanged
        protected void RaisePropertyChanged(string propertyName)
        {
            try
            {
                var handler = PropertyChanged;

                if (handler != null)
                {
                    handler(this,
                            new PropertyChangedEventArgs(propertyName));
                }
            }
            catch (Exception ex) { string msg = ex.Message; }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Implementacion ICloneable
        public object Clone()
        {
            return this.MemberwiseClone();
        }
        #endregion

        #region Implementacion IDataErrorInfo
        public string this[string columnName]
        {
            get
            {
                return CheckColumns(columnName);
            }
        }
        public virtual string CheckColumns(string ColumnName) { return ""; }
        public string Error
        {
            get
            {
                StringBuilder error = new StringBuilder();
                PropertyDescriptorCollection props = TypeDescriptor.GetProperties(this);
                foreach (PropertyDescriptor prop in props)
                {
                    string propertyError = this[prop.Name];
                    if (propertyError != string.Empty)
                    {
                        error.Append((error.Length != 0 ? Environment.NewLine : "") + propertyError);
                    }
                }
                error = CompareColumns(error);
                return error.ToString();
            }
        }

        public virtual StringBuilder CompareColumns(StringBuilder error) { return error; }

        public bool IsValid
        {
            get
            {
                PropertyDescriptorCollection props = TypeDescriptor.GetProperties(this);
                foreach (PropertyDescriptor prop in props)
                {
                    if (CheckColumns(prop.DisplayName.ToString()) != "")
                        return false;
                }
                return true;
            }
        }

        public bool RowEmpty;
        public bool RowInvalid;
        #endregion

        #region ItemsList
        /// <summary>
        /// Este metodo puede llamarse para aplicar alguna logica recorriendo
        /// la coleccion, por ejemplo: numerar la propiedad item para luego
        /// ser utilizada como numero de renglon.
        /// </summary>
        public virtual void ItemsList() { }

        /// <summary>
        /// Este metodo se usara para limpiar las colecciones de una entidad.
        /// </summary>
        public virtual void ResetList() { }

        /// <summary>
        /// Este metodo se usara para resetear algunos campos en colecciones
        /// que fueron duplicadas, ej: qtyinv en dgOrderDetails
        /// </summary>
        public virtual void DuplicateList() { }

        /// <summary>
        /// Se utilizara para remover items considerados invalidos.
        /// </summary>
        public virtual void RemoveInvalidItems() { }

        /// <summary>
        /// Desde una grilla se usara este metodo para borrar un renglon.
        /// </summary>
        /// <param name="oRow"></param>
        /// <param name="currIndex"></param>
        public virtual void DeleteItemList(Edl256.dgRow oRow, int currIndex) { }

        /// <summary>
        /// Desde una grilla se usara este metodo para duplicar un renglon.
        /// </summary>
        /// <param name="oRow"></param>
        public virtual void DuplicateItemList(Edl256.dgRow oRow) { }

        /// <summary>
        /// Desde una grilla se usara este metodo para arrastrar un renglon 
        /// y cambiarlo de posicion en la coleccion.
        /// Si cntAllowOrderDropRow=true se actualizara la propiedad OrdNum.
        /// </summary>
        /// <param name="oRow"></param>
        /// <param name="prevIndex"></param>
        /// <param name="currIndex"></param>
        public virtual void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex) { }

        /// <summary>
        /// Luego de DropItemList si en la grilla cntAllowOrderDropRow=true se
        /// ejecutara este evento teniendo lista actualizada su indice OrdNum.
        /// </summary>
        /// <param name="oRow"></param>
        public virtual void AfterDropItem(Edl256.dgRow oRow) { }
        #endregion

        public bool IsFormEditing;

        public bool IsGenByCode;

        public virtual string ChildrenQueryCondition() { return ""; }

        private bool? _inedition;
        /// <summary>
        /// Esta propiedad nos indica si la entidad esta en modo de edicion,
        /// en algunos casos aplicaremos logicas diferentes de acuerdo a 
        /// esta condicion
        /// </summary>
        public bool? InEdition
        {
            get { return _inedition; }
            set { _inedition = value; RaisePropertyChanged("InEdition"); }
        }
        public int Index { get; set; }
    }
    #endregion

    #region enParameters
    public class enParameters
    {
        public string SRVFileName { get; set; }
        public string SRVFilePath { get; set; }
    }
    #endregion

    #region enDocParams
    public class enDocParams : Edl256.enParameters
    {
        public string PrintFormName { get; set; }
        public bool PDFPrinter { get; set; }
        public int MaxCopies { get; set; }
        public int DefCopies { get; set; }
        public int DifCopies { get; set; }
        public int PosCopies { get; set; }
        public bool PrintAfterInsert { get; set; }
        public bool PrintAfterUpdate { get; set; }
        public bool PrintPreview { get; set; }
        public bool EmailAfterInsert { get; set; }
        public bool EmailAfterUpdate { get; set; }
        public bool EmailSendAttachments { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
    }
    #endregion

    #region cmCrud
    public class cmCRUD : cmBaseINPC
    {
        private string _creuser;
        private DateTime _credate;
        private string _upduser;
        private DateTime _upddate;

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string CreUser
        {
            get { return _creuser; }
            set
            {
                _creuser = value;
                RaisePropertyChanged("CreUser");
                RaisePropertyChanged("CreData");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime CreDate
        {
            get { return _credate; }
            set
            {
                _credate = value;
                RaisePropertyChanged("CreDate");
                RaisePropertyChanged("CreData");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string UpdUser
        {
            get { return _upduser; }
            set
            {
                _upduser = value;
                RaisePropertyChanged("UpdUser");
                RaisePropertyChanged("UpdData");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime UpdDate
        {
            get { return _upddate; }
            set
            {
                _upddate = value;
                RaisePropertyChanged("UpdDate");
                RaisePropertyChanged("UpdData");
            }
        }

        public string CreData
        {
            get
            {
                string retval = "";
                if (CreUser != null)
                    if (CreUser.Length > 0)
                        retval = CreUser.TrimEnd() + " " + CreDate.ToString("dd/MM/yy hh:mm:ss");
                return retval;
            }
        }

        public string UpdData
        {
            get
            {
                string retval = "";
                if (!String.IsNullOrEmpty(UpdUser))
                    if (UpdUser.Length > 0)
                        retval = UpdUser.TrimEnd() + " " + UpdDate.ToString("dd/MM/yy hh:mm:ss");
                return retval;
            }
        }
    }
    #endregion

    #region cmDocs
    public class cmDocs : cmBaseINPC
    {
        #region Fields
        public cmBaseINPC Entity;
        private int _docid;
        private int _docnum;
        private string _doctyp;
        private string _note = "";
        private string _creuser;
        private DateTime _credate;
        private string _upduser;
        private DateTime _upddate;
        private string _stdid = "";
        private int _stdcauseid;
        private string _stdnote;
        private int _stdwflowid;
        private int _detourid;
        private string _detour;
        private int _complaintid;
        private string _complaint;
        private int _ticketid;
        private string _ticket;
        private int _stddocid;
        private string _stddoc;
        private bool? _closed;
        #endregion

        #region Properties
        [Edl256.Help(HelpText = "PrimaryKey")]
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }

        [Edl256.Help(HelpText = "NotReset")]
        public string DocTyp
        {
            get { return _doctyp; }
            set { _doctyp = value; RaisePropertyChanged("DocTyp"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string CreUser
        {
            get { return _creuser; }
            set
            {
                _creuser = value;
                RaisePropertyChanged("CreUser");
                RaisePropertyChanged("CreData");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime CreDate
        {
            get { return _credate; }
            set
            {
                _credate = value;
                RaisePropertyChanged("CreDate");
                RaisePropertyChanged("CreData");
                RaisePropertyChanged("CreFech");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string UpdUser
        {
            get { return _upduser; }
            set
            {
                _upduser = value;
                RaisePropertyChanged("UpdUser");
                RaisePropertyChanged("UpdData");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime UpdDate
        {
            get { return _upddate; }
            set
            {
                _upddate = value;
                RaisePropertyChanged("UpdDate");
                RaisePropertyChanged("UpdData");
            }
        }

        public string CreData
        {
            get
            {
                string retval = "";
                if (CreUser != null)
                    if (CreUser.Length > 0)
                        retval = CreUser.TrimEnd() + " " + CreDate.ToString("dd/MM/yy hh:mm:ss");
                return retval;
            }
        }

        public string CreFech
        {
            get
            {
                string retval = "20010101";
                if (_credate != null)
                    retval = Edl256.Helper.DateToYYYYMMDD(_credate);
                return retval;
            }
        }

        public string UpdData
        {
            get
            {
                string retval = "";
                if (UpdUser != null)
                    if (UpdUser.Length > 0)
                        retval = UpdUser.TrimEnd() + " " + UpdDate.ToString("dd/MM/yy hh:mm:ss");
                return retval;
            }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string StdID
        {
            get { return _stdid; }
            set
            {
                _stdid = value; RaisePropertyChanged("StdID");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("Active");
                RaisePropertyChanged("Finalize");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int StdCauseID
        {
            get { return _stdcauseid; }
            set { _stdcauseid = value; RaisePropertyChanged("StdCauseID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int StdWFlowID
        {
            get { return _stdwflowid; }
            set { _stdwflowid = value; RaisePropertyChanged("StdWFlowID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string StdNote
        {
            get { return _stdnote; }
            set { _stdnote = value; RaisePropertyChanged("StdNote"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int DetourID
        {
            get { return _detourid; }
            set { _detourid = value; RaisePropertyChanged("DetourID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string Detour
        {
            get { return _detour; }
            set { _detour = value; RaisePropertyChanged("Detour"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int ComplaintID
        {
            get { return _complaintid; }
            set { _complaintid = value; RaisePropertyChanged("ComplaintID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string Complaint
        {
            get { return _complaint; }
            set { _complaint = value; RaisePropertyChanged("Complaint"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int TicketID
        {
            get { return _ticketid; }
            set { _ticketid = value; RaisePropertyChanged("TicketID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string Ticket
        {
            get { return _ticket; }
            set { _ticket = value; RaisePropertyChanged("Ticket"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int StdDocID
        {
            get { return _stddocid; }
            set { _stddocid = value; RaisePropertyChanged("StdDocID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string StdDoc
        {
            get { return _stddoc; }
            set { _stddoc = value; RaisePropertyChanged("StdDoc"); }
        }
        public string Flag
        {
            get { return _stdid; }
        }
        public bool Active
        {
            get { return _stdid == "A" ? false : true; }
        }

        public bool Finalize
        {
            get { return _stdid == "F" ? true : false; }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? Closed
        {
            get { return _closed; }
            set { _closed = value; RaisePropertyChanged("Closed"); }
        }
        #endregion

        #region SetPrinter
        public string PrintFormName;
        public bool PDFPrinter;
        public int Copies;
        public int CopDif;
        private string _prntrayname;
        private string _prndoccopie;
        public string PrnTrayName
        {
            get { return _prntrayname; }
            set { _prntrayname = value; RaisePropertyChanged("PrnTrayName"); }
        }
        public string PrnDocCopie
        {
            get { return _prndoccopie; }
            set { _prndoccopie = value; RaisePropertyChanged("PrnDocCopie"); }
        }
        #endregion
        public virtual string ValidLocked() { return ""; }

        #region SetFileName
        public virtual string ReportFileName() { return ""; }
        private string _reportotherfilename;
        public string ReportOtherFileName
        {
            get { return _reportotherfilename; }
            set { _reportotherfilename = value; RaisePropertyChanged("ReportOtherFileName"); }
        }
        #endregion
    }
    #endregion

    #region cmRegs
    public class cmRegs : cmBaseINPC
    {
        public cmBaseINPC Entity;

        private string _creuser;
        private DateTime _credate;

        public string CreUser
        {
            get { return _creuser; }
            set { _creuser = value; RaisePropertyChanged("CreUser"); }
        }
        public DateTime CreDate
        {
            get { return _credate; }
            set { _credate = value; RaisePropertyChanged("CreDate"); }
        }
    }
    #endregion

    #region cmProc
    public class cmProc : cmBaseINPC
    {
        private int _procid;
        private DateTime _dateini;
        private DateTime _dateend;
        public int ProcID
        {
            get { return _procid; }
            set { _procid = value; RaisePropertyChanged("ProcID"); }
        }
        public DateTime DateIni
        {
            get { return _dateini; }
            set { _dateini = value; RaisePropertyChanged("DateIni"); }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set { _dateend = value; RaisePropertyChanged("DateEnd"); }
        }
    }
    #endregion

    #region cmProcess
    public class cmProcess : Edl256.cmProc
    {
        #region Collections
        public Edl256.FullObservableCollection<Edl256.dgProcTypes> ProcTypes = new Edl256.FullObservableCollection<Edl256.dgProcTypes>();
        public Edl256.FullObservableCollection<Edl256.dgProcess> Process = new Edl256.FullObservableCollection<Edl256.dgProcess>();
        #endregion

        #region Constructor
        public cmProcess()
        {
            Process.CollectionChanged += Process_CollectionChanged;
        }
        #endregion

        #region Totales
        private void Process_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("QtyRegistros");
        }
        public int QtyRegistros
        {
            get { return Process.Sum(x => x.Registros); }
        }
        #endregion

        #region SetCollection
        public void SetCollection()
        {
            Process.Clear();
            foreach (Edl256.dgProcTypes item in ProcTypes.Where(x => x.Process))
            {
                Process.Add(new Edl256.dgProcess()
                {
                    ProcTypeID = item.ProcTypeID,
                    ProcTypeName = item.ProcTypeName
                });
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Process != null) Process.Clear();
        }
        #endregion
    }
    #endregion

    #region dgProcess
    public class dgProcess : Edl256.dgRow
    {
        private int _proctypeid;
        private string _proctypename;
        private bool _process;
        private int _registros;
        public int ProcTypeID
        {
            get { return _proctypeid; }
            set { _proctypeid = value; RaisePropertyChanged("ProcTypeID"); }
        }
        public string ProcTypeName
        {
            get { return _proctypename; }
            set { _proctypename = value; RaisePropertyChanged("ProcTypeName"); }
        }
        public int Registros
        {
            get { return _registros; }
            set { _registros = value; RaisePropertyChanged("Registros"); }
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

    #region dgProcTypes
    public class dgProcTypes : Edl256.dgRow
    {
        private int _proctypeid;
        private string _proctypename;
        private bool _process;
        public int ProcTypeID
        {
            get { return _proctypeid; }
            set { _proctypeid = value; RaisePropertyChanged("ProcTypeID"); }
        }
        public string ProcTypeName
        {
            get { return _proctypename; }
            set { _proctypename = value; RaisePropertyChanged("ProcTypeName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
    }
    #endregion

    #region cmReps
    public class cmReps : cmBaseINPC
    {
        public bool IsParamsChanged = true;

        #region Fields
        private int _report;
        private int _stypes;
        private int _orders;
        private int _ordsub;
        private int _detail;
        private int _groups;
        private int _filter;
        private int _reptarget = 1;
        private bool _prnparcial;
        private int _prnpageini = 1;
        private int _prnpageend = 1;
        private int _prncopies = 1;
        private string _folder;
        private string _filename;
        private bool _filetxt;
        private bool _filexls;
        private bool _filepdf;
        private bool _filezip;
        private bool _email;
        private string _emailsubject = "";
        private string _emailbody = "";
        private DateTime _dateini = DateTime.ParseExact("20010101", "yyyyMMdd", null);
        private DateTime _dateend = DateTime.Now;
        private int _groupid;
        private bool _txtheader = true;
        private bool _txtschema = false;
        private bool _txtfixed = true;
        private string _txtseparator = "";
        private bool _verticalorientation = true;
        #endregion

        #region Properties
        public int Report
        {
            get { return _report; }
            set
            {
                _report = value;
                RaisePropertyChanged("Report");
                IsParamsChanged = true;
            }
        }
        public int STypes
        {
            get { return _stypes; }
            set
            {
                _stypes = value;
                RaisePropertyChanged("STypes");
                IsParamsChanged = true;
            }
        }
        public int Orders
        {
            get { return _orders; }
            set { _orders = value; RaisePropertyChanged("Orders"); }
        }
        public int OrdSub
        {
            get { return _ordsub; }
            set { _ordsub = value; RaisePropertyChanged("OrdSub"); }
        }
        public int Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                IsParamsChanged = true;
            }
        }
        public int Groups
        {
            get { return _groups; }
            set { _groups = value; RaisePropertyChanged("Groups"); }
        }
        public int Filter
        {
            get { return _filter; }
            set
            {
                _filter = value;
                RaisePropertyChanged("Filter");
                IsParamsChanged = true;
            }
        }
        public int RepTarget
        {
            get { return _reptarget; }
            set { _reptarget = value; RaisePropertyChanged("RepTarget"); }
        }
        public bool PrnParcial
        {
            get { return _prnparcial; }
            set { _prnparcial = value; RaisePropertyChanged("PrnParcial"); }
        }
        public int PrnPageIni
        {
            get { return _prnpageini; }
            set { _prnpageini = value; RaisePropertyChanged("PrnPageIni"); }
        }
        public int PrnPageEnd
        {
            get { return _prnpageend; }
            set { _prnpageend = value; RaisePropertyChanged("PrnPageEnd"); }
        }
        public int PrnCopies
        {
            get { return _prncopies; }
            set { _prncopies = value; RaisePropertyChanged("PrnCopies"); }
        }
        public DateTime DateIni
        {
            get { return _dateini; }
            set
            {
                _dateini = value;
                RaisePropertyChanged("DateIni");
                IsParamsChanged = true;
            }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set
            {
                _dateend = value;
                RaisePropertyChanged("DateEnd");
                IsParamsChanged = true;
            }
        }
        public int GroupID
        {
            get { return _groupid; }
            set
            {
                _groupid = value;
                RaisePropertyChanged("GroupID");
                IsParamsChanged = true;
            }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public string Folder
        {
            get { return _folder; }
            set { _folder = value; RaisePropertyChanged("Folder"); }
        }
        public bool FileTXT
        {
            get { return _filetxt; }
            set
            {
                _filetxt = value;
                RaisePropertyChanged("FileTXT");
                RaisePropertyChanged("Files");
            }
        }
        public bool FileXLS
        {
            get { return _filexls; }
            set
            {
                _filexls = value;
                RaisePropertyChanged("FileXLS");
                RaisePropertyChanged("Files");

            }
        }
        public bool FilePDF
        {
            get { return _filepdf; }
            set
            {
                _filepdf = value;
                RaisePropertyChanged("FilePDF");
                RaisePropertyChanged("Files");

            }
        }
        public bool FileZIP
        {
            get { return _filezip; }
            set { _filezip = value; RaisePropertyChanged("FileZIP"); }
        }
        public bool Email
        {
            get { return _email; }
            set { _email = value; RaisePropertyChanged("Email"); }
        }
        public string EmailSubject
        {
            get { return _emailsubject; }
            set { _emailsubject = value; RaisePropertyChanged("EmailSubject"); }
        }
        public string EmailBody
        {
            get { return _emailbody; }
            set { _emailbody = value; RaisePropertyChanged("EmailBody"); }
        }
        public bool Files
        {
            get
            {
                bool retval = false;
                if (FileTXT == true || FileXLS == true || FilePDF == true)
                    retval = true;
                return retval;
            }
        }
        public bool TxtHeader
        {
            get { return _txtheader; }
            set { _txtheader = value; RaisePropertyChanged("TxtHeader"); }
        }
        public bool TxtSchema
        {
            get { return _txtschema; }
            set { _txtschema = value; RaisePropertyChanged("TxtSchema"); }
        }
        public bool TxtFixed
        {
            get { return _txtfixed; }
            set { _txtfixed = value; RaisePropertyChanged("TxtFixed"); }
        }
        public string TxtSeparator
        {
            get { return _txtseparator; }
            set { _txtseparator = value; RaisePropertyChanged("TxtSeparator"); }
        }
        public bool VerticalOrientation
        {
            get { return _verticalorientation; }
            set { _verticalorientation = value; RaisePropertyChanged("VerticalOrientation"); }
        }
        #endregion

        #region Emails
        public Edl256.FullObservableCollection<dgEmailContact> Emails = new Edl256.FullObservableCollection<dgEmailContact>();

        public cmReps()
        {
            Emails.CollectionChanged += Emails_CollectionChanged;
        }

        private void Emails_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("EmailToAddress");
            RaisePropertyChanged("Total");
        }

        public string EmailToAddress
        {
            get
            {
                string RetVal = "";
                foreach (dgEmailContact item in Emails)
                {
                    if (item.Active)
                        RetVal += item.Email + ";";
                }
                if (RetVal.Length > 0)
                    RetVal = RetVal.Substring(0, RetVal.Length - 1);
                return RetVal;
            }
        }

        #region ResetList
        public override void ResetList()
        {
            if (Emails != null) Emails.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Emails.RemoveAt(currIndex);
        }
        #endregion
        #endregion
    }
    #endregion

    #region FullObservaCollection
    /// <summary>
    /// ObservableCollection nofifica cuando en la coleccion se agregan, remueven items, etc
    /// pero no cuando cambia el valor de alguna propiedad dentro del item
    /// Esta clase extiende la funcionalidad basica para que tambien notifique ante cambios
    /// dentro de los items de la coleccion
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class FullObservableCollection<T> : ObservableCollection<T>
        where T : INotifyPropertyChanged
    {
        public FullObservableCollection()
        {
            CollectionChanged += FullObservableCollectionCollectionChanged;
        }

        #region NotifyPropertyChanged
        public FullObservableCollection(IEnumerable<T> pItems) : this()
        {
            foreach (var item in pItems)
            {
                this.Add(item);
            }
        }

        private void FullObservableCollectionCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            //PUEDO SABER CUANDO SE AGREGA UNA FILA A LA COLECCION
            //switch (e.Action)
            //{
            //    case NotifyCollectionChangedAction.Add:
            //        break;
            //    case NotifyCollectionChangedAction.Move:
            //        break;
            //    case NotifyCollectionChangedAction.Remove:
            //        break;
            //    case NotifyCollectionChangedAction.Replace:
            //        break;
            //    case NotifyCollectionChangedAction.Reset:
            //        break;
            //    default:
            //        break;
            //}

            if (e.NewItems != null)
            {
                foreach (Object item in e.NewItems)
                {
                    ((INotifyPropertyChanged)item).PropertyChanged += ItemPropertyChanged;
                }
            }
            if (e.OldItems != null)
            {
                foreach (Object item in e.OldItems)
                {
                    ((INotifyPropertyChanged)item).PropertyChanged -= ItemPropertyChanged;
                }
            }
        }

        private void ItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            NotifyCollectionChangedEventArgs args = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, sender, sender, IndexOf((T)sender));
            OnCollectionChanged(args);
        }
        #endregion

        #region AddRange
        public void AddRange(IEnumerable<T> collection)
        {
            if (collection == null) throw new ArgumentNullException("collection");

            foreach (var i in collection) Items.Add(i);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
        #endregion

        #region RemmoveRange
        public void RemoveRange(IEnumerable<T> collection)
        {
            if (collection == null) throw new ArgumentNullException("collection");

            foreach (var i in collection) Items.Remove(i);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
        #endregion
    }
    #endregion

    #region dgRow 
    public class dgRow : cmBaseINPC
    {
        private int _ordnum;
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
        private int _alternationindex;
        public int AlternationIndex
        {
            get { return _alternationindex; }
            set { _alternationindex = value; RaisePropertyChanged("AlternationIndex"); }
        }

        private bool _islocked;
        public bool IsLocked
        {
            get { return _islocked; }
            set { _islocked = value; RaisePropertyChanged("IsLocked"); }
        }

        private bool _notexpand;
        public bool NotExpand
        {
            get { return _notexpand; }
            set { _notexpand = value; RaisePropertyChanged("NotExpand"); }
        }

        private string _msglocked;
        public string MsgLocked
        {
            get { return _msglocked; }
            set { _msglocked = value; RaisePropertyChanged("MsgLocked"); }
        }

        private bool _isinvalid;
        public bool IsInvalid
        {
            get { return _isinvalid; }
            set { _isinvalid = value; RaisePropertyChanged("IsInvalid"); }
        }

        private string _msginvalid;
        public string MsgInvalid
        {
            get { return _msginvalid; }
            set { _msginvalid = value; RaisePropertyChanged("MsgInvalid"); }
        }

        private bool _validate;
        public bool Validate
        {
            get { return _validate; }
            set { _validate = value; RaisePropertyChanged("Validate"); }
        }

        private string _tooltip;
        public string ToolTip
        {
            get { return _tooltip; }
            set { _tooltip = value; RaisePropertyChanged("ToolTip"); }
        }
        public virtual string UniqueID
        {
            get { return ""; }
        }
        public virtual bool IsNotRowReset
        {
            get { return false; }
        }
        public virtual string MsgNotRowReset
        {
            get { return ""; }
        }
        public bool IsDelete;
    }
    #endregion

    #region dgRowCrud
    public class dgRowCrud : dgRow
    {
        private int _entityid;
        private string _upduser;
        private DateTime _upddate;
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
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
    }
    #endregion

    #region dgRowDoc
    public class dgRowDoc : Edl256.dgRow
    {
        private int _docid;
        private int _item;
        private DateTime _docdate;

        #region Properties
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public int Item
        {
            get { return _item; }
            set { _item = value; RaisePropertyChanged("Item"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        #endregion
    }
    #endregion

    #region dgDocDetail
    public class dgDocDetail : dgRow
    {
        public int DocID { get; set; }

        public string DocTyp = "";

        private int _item;
        public int Item
        {
            get { return _item; }
            set { _item = value; RaisePropertyChanged("Item"); }
        }
    }
    #endregion

    #region dgRowDocPrn
    public class dgRowDocPrn : Edl256.dgRowDoc
    {
        private string _doclet;
        private string _doctip;
        private int _docpto;
        private int _docnum;
        private int _maxcopies;
        private int _defcopies;
        private int _difcopies;
        private int _poscopies;
        private string _copies = "";
        private string _cai;
        private DateTime _caiexp;

        #region Properties
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string DocTip
        {
            get { return _doctip; }
            set { _doctip = value; RaisePropertyChanged("DocTip"); }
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
        public int MaxCopies
        {
            get { return _maxcopies; }
            set { _maxcopies = value; RaisePropertyChanged("MaxCopies"); }
        }
        public int DefCopies
        {
            get { return _defcopies; }
            set { _defcopies = value; RaisePropertyChanged("DefCopies"); }
        }
        public int DifCopies
        {
            get { return _difcopies; }
            set { _difcopies = value; RaisePropertyChanged("DifCopies"); }
        }
        public int PosCopies
        {
            get { return _poscopies; }
            set { _poscopies = value; RaisePropertyChanged("PosCopies"); }
        }
        public string Copies
        {
            get { return _copies; }
            set { _copies = value; RaisePropertyChanged("Copies"); }
        }
        public string Cai
        {
            get { return _cai; }
            set { _cai = value; RaisePropertyChanged("Cai"); }
        }
        public DateTime CaiExp
        {
            get { return _caiexp; }
            set { _caiexp = value; RaisePropertyChanged("CaiExp"); }
        }
        #endregion
    }
    #endregion

    #region enDocs
    public class enDocs
    {
        public int DocID { get; set; }
        public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public DateTime DocDate { get; set; }
        public string StdID { get; set; }
        public string Detour { get; set; }
        public string Complaint { get; set; }
        public string Ticket { get; set; }
    }
    #endregion

    #region enKeys
    public class enKey
    {
        public int KeyID { get; set; }
    }
    #endregion

    #region enFileAttatchment
    public class enFileAttachment
    {
        public string File { get; set; }
        public byte[] dataBinary { get; set; }
    }
    #endregion

    #region enKeyBinding
    public class enKeyBinding : Edl256.cmBaseINPC
    {
        private string _keygesture;
        private string _writetext;

        public string KeyGesture
        {
            get { return _keygesture; }
            set { _keygesture = value; RaisePropertyChanged("KeyGesture"); }
        }
        public string WriteText
        {
            get { return _writetext; }
            set { _writetext = value; RaisePropertyChanged("WriteText"); }
        }
    }
    #endregion

    #region cmStage
    public class cmStage : cmBaseINot
    {
        private string _upduser = "";
        private DateTime _upddate;
        public string UpdUser
        {
            get { return _upduser; }
            set { _upduser = value; RaisePropertyChanged("UpdUser"); }
        }
        public DateTime UpdDate
        {
            get { return _upddate; }
            set
            {
                _upddate = value;
                RaisePropertyChanged("UpdDate");
                RaisePropertyChanged("strDate");
                RaisePropertyChanged("strHour");
            }
        }
        public string strDate
        {
            get
            {
                return Helper.DateToDD_MM_YY(_upddate);
            }
        }
        public string strHour
        {
            get
            {
                return Helper.DateToHH_MM_SS(_upddate);
            }
        }
    }
    #endregion

    #region cmDataRange
    public class cmDataRange : cmBaseINot
    {
        private string _fieldname = "";
        public string FieldName
        {
            get { return _fieldname; }
            set { _fieldname = value; RaisePropertyChanged("FieldName"); }
        }
    }
    #endregion

    #region cmDateRange
    public class cmDateRange : cmDataRange
    {
        private DateTime _dateini;
        private DateTime _dateend;
        public DateTime DateIni
        {
            get { return _dateini; }
            set { _dateini = value; RaisePropertyChanged("DateIni"); }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set { _dateend = value; RaisePropertyChanged("DateEnd"); }
        }
    }
    #endregion

    #region cmIntRange
    public class cmIntRange : cmDataRange
    {
        private int _numint;
        private int _numend;
        public int NumIni
        {
            get { return _numint; }
            set { _numint = value; RaisePropertyChanged("NumIni"); }
        }
        public int NumEnd
        {
            get { return _numend; }
            set { _numend = value; RaisePropertyChanged("NumEnd"); }
        }
    }
    #endregion

    #region cmDecRange
    public class cmDecRange : cmDataRange
    {
        private decimal _numini;
        private decimal _numend;
        public decimal NumIni
        {
            get { return _numini; }
            set { _numini = value; RaisePropertyChanged("NumIni"); }
        }
        public decimal NumEnd
        {
            get { return _numend; }
            set { _numend = value; RaisePropertyChanged("NumEnd"); }
        }
    }
    #endregion
}
