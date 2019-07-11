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
        public int Copies { get; set; }
        public int CopDif { get; set; }
        public bool PDFPrinter { get; set; }
        public bool PrintAfterInsert { get; set; }
        public bool PrintAfterUpdate { get; set; }
        public bool PrintPreview { get; set; }
    }
    #endregion

    #region cmAppDoc
    public class cmAppDoc : Edl256.cmCRUD
    {
        private string _doctyp;
        private string _name;
        private string _doctype;
        private string _printformname;
        private int _copies;
        private int _copdif;
        private bool? _pdfprinter;
        private bool? _printafterinsert;
        private bool? _printafterupdate;
        private bool? _printpreview;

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
        public int Copies
        {
            get { return _copies; }
            set { _copies = value; RaisePropertyChanged("Copies"); }
        }
        public int CopDif
        {
            get { return _copdif; }
            set { _copdif = value; RaisePropertyChanged("CopDif"); }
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
    }
    #endregion

    #region dgStdWFlow
    public class dgStdWFlow: Edl256.dgRowCrud
    {
        private int _stdwflowid;
        private string _name;
        private bool _active;
        private int _ordnum;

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
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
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
    }
    #endregion
}
