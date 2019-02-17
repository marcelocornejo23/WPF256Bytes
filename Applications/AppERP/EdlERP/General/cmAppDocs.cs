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
    }
    #endregion

    #region cmAppDoc
    public class cmAppDoc : Edl256.cmCRUD
    {
        private string _doctyp;
        private string _name;
        private string _doctype;
        private string _printformname;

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
