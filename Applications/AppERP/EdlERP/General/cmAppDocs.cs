using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enAppDoc
    public class enAppDoc
    {
        public string DocTyp { get; set; }
        public string Name { get; set; }
        public string DocType { get; set; }
        public string PrintFormName { get; set; }
        public int MaxCopies { get; set; }
        public int DefCopies { get; set; }
        public int DifCopies { get; set; }
        public int PosCopies { get; set; }
        public bool PDFPrinter { get; set; }
        public bool PrintAfterInsert { get; set; }
        public bool PrintAfterUpdate { get; set; }
        public bool PrintPreview { get; set; }
        public bool EmailAfterInsert { get; set; }
        public bool EmailAfterUpdate { get; set; }
        public bool EmailAttachments { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
    }
    #endregion

    #region enAppDocTyp
    public class enAppDocTyp
    {
        public string DocTyp { get; set; }
        public string Name { get; set; }
        public string DocType { get; set; }
        public string PrintFormName { get; set; }
        public int MaxCopies { get; set; }
        public int DefCopies { get; set; }
        public int DifCopies { get; set; }
        public int PosCopies { get; set; }
        public bool PDFPrinter { get; set; }
        public bool PrintAfterInsert { get; set; }
        public bool PrintAfterUpdate { get; set; }
        public bool PrintPreview { get; set; }
        public bool EmailAfterInsert { get; set; }
        public bool EmailAfterUpdate { get; set; }
        public bool EmailAttachments { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
        public string Doc { get; set; }
        public string DocLet { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string Cai { get; set; }
        public DateTime CaiExp { get; set; }
    }
    #endregion

    #region cmAppDoc
    public class cmAppDoc : Edl256.cmCRUD
    {
        private string _doctyp;
        private string _name;
        private string _doctype;
        private string _printformname;
        private int _maxcopies;
        private int _defcopies;
        private int _difcopies;
        private int _poscopies;
        private bool? _pdfprinter;
        private bool? _printafterinsert;
        private bool? _printafterupdate;
        private bool? _printpreview;
        private bool? _emailafterinsert;
        private bool? _emailafterupdate;
        private bool? _emailattachments;
        private string _emailsubject;
        private string _emailbody;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public string DocTyp
        {
            get { return _doctyp; }
            set { _doctyp = value; RaisePropertyChanged("DocTyp"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string DocType
        {
            get { return _doctype; }
            set { _doctype = value; RaisePropertyChanged("DocType"); }
        }
        public string PrintFormName
        {
            get { return _printformname; }
            set { _printformname = value; RaisePropertyChanged("PrintFormName"); }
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
        public bool? PDFPrinter
        {
            get { return _pdfprinter; }
            set { _pdfprinter = value; RaisePropertyChanged("PDFPrinter"); }
        }
        public bool? PrintAfterInsert
        {
            get { return _printafterinsert; }
            set { _printafterinsert = value; RaisePropertyChanged("PrintAfterInsert"); }
        }
        public bool? PrintAfterUpdate
        {
            get { return _printafterupdate; }
            set { _printafterupdate = value; RaisePropertyChanged("PrintAfterUpdate"); }
        }
        public bool? PrintPreview
        {
            get { return _printpreview; }
            set { _printpreview = value; RaisePropertyChanged("PrintPreview"); }
        }
        public bool? EmailAfterInsert
        {
            get { return _emailafterinsert; }
            set { _emailafterinsert = value; RaisePropertyChanged("EmailAfterInsert"); }
        }
        public bool? EmailAfterUpdate
        {
            get { return _emailafterupdate; }
            set { _emailafterupdate = value; RaisePropertyChanged("EmailAfterUpdate"); }
        }
        public bool? EmailAttachments
        {
            get { return _emailattachments; }
            set { _emailattachments = value; RaisePropertyChanged("EmailAttachments"); }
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
    }
    #endregion

    #region dgStdWFlow
    public class dgStdWFlow: Edl256.dgRowCrud
    {
        private int _stdwflowid;
        private string _name;
        private bool _active;

        #region Properties
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        #endregion

        #region Validation Unique
        public int StdWFlowID
        {
            get { return _stdwflowid; }
            set
            {
                _stdwflowid = value;
                RaisePropertyChanged("StdWFlowID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return StdWFlowID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Name":
                    if (Name=="")
                        ErrorMsg = "DEBE INGRESAR LA DESCRIPCION";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmCrudAppDoc
    public class cmCrudAppDoc : cmAppDoc
    {
        public Edl256.FullObservableCollection<dgStdWFlow> StdWFlows = new Edl256.FullObservableCollection<dgStdWFlow>();

        #region ResetList
        public override void ResetList()
        {
            if (StdWFlows != null) StdWFlows.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            StdWFlows.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion

    #region dgAppDoc
    public class dgAppDoc : Edl256.dgRow
    {
        #region Fields
        private string _doctyp;
        private string _name;
        private string _doctype;
        private string _printformname;
        private int _maxcopies;
        private int _defcopies;
        private int _difcopies;
        private int _poscopies;
        private bool _pdfprinter;
        private bool _printpreview;
        private bool _printafterinsert;
        private bool _printafterupdate;
        private bool _emailafterinsert;
        private bool _emailafterupdate;
        private bool _emailattachments;
        private string _emailsubject;
        private string _emailbody;
        #endregion

        #region Properties
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string DocType
        {
            get { return _doctype; }
            set { _doctype = value; RaisePropertyChanged("DocType"); }
        }
        public string PrintFormName
        {
            get { return _printformname; }
            set { _printformname = value; RaisePropertyChanged("PrintFormName"); }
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
        public bool PDFPrinter
        {
            get { return _pdfprinter; }
            set { _pdfprinter = value; RaisePropertyChanged("PDFPrinter"); }
        }
        public bool PrintPreview
        {
            get { return _printpreview; }
            set { _printpreview = value; RaisePropertyChanged("PrintPreview"); }
        }
        public bool PrintAfterInsert
        {
            get { return _printafterinsert; }
            set { _printafterinsert = value; RaisePropertyChanged("PrintAfterInsert"); }
        }
        public bool PrintAfterUpdate
        {
            get { return _printafterupdate; }
            set { _printafterupdate = value; RaisePropertyChanged("PrintAfterUpdate"); }
        }
        public bool EmailAfterInsert
        {
            get { return _emailafterinsert; }
            set { _emailafterinsert = value; RaisePropertyChanged("EmailAfterInsert"); }
        }
        public bool EmailAfterUpdate
        {
            get { return _emailafterupdate; }
            set { _emailafterupdate = value; RaisePropertyChanged("EmailAfterUpdate"); }
        }
        public bool EmailAttachments
        {
            get { return _emailattachments; }
            set { _emailattachments = value; RaisePropertyChanged("EmailAttachments"); }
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
        #endregion

        #region Validation Unique
        public string DocTyp
        {
            get { return _doctyp; }
            set
            {
                _doctyp = value;
                RaisePropertyChanged("DocTyp");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return DocTyp;
            }
        }
        #endregion
    }
    #endregion

    #region rgAppDocs
    public class rgAppDocs : Edl256.cmRegs
    {
        public Edl256.FullObservableCollection<dgAppDoc> Detail = new Edl256.FullObservableCollection<dgAppDoc>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion
}
