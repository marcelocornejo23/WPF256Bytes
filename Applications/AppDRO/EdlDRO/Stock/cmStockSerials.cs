using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region rfStockSerial
    public class rfStockSerial : Edl256.cmReps
    {
        public int SerialID { get; set; }
        private int _productid;
        private int _batchid;
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); 
                if(_productid==0)
                {
                    _batchid = 0;
                    RaisePropertyChanged("BatchID");
                }
            }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }

        public int StockID { get; set; }
        public int WarehID { get; set; }
        public int LaboratoryID { get; set; }
        public int DrugID { get; set; }
        public int PTypeID { get; set; }
        public int CTempID { get; set; }
    }
    #endregion

    #region rpStockSerialAct
    public class rpStockSerialAct : cmProdSerial
    {
        private string _ptypename;
        private string _ctempname;

        public string CTempName
        {
            get { return _ctempname; }
            set { _ctempname = value; RaisePropertyChanged("CTempName"); }
        }
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
    }
    #endregion

    #region rpStockSerialMov
    public class rpStockSerialMov : cmProdSerial
    {
        private int _docid;
        private string _doclet;
        private string _doctip;
        private int _docpto;
        private int _docnum;
        private int _entityid;
        private string _entityname;
        private int _agentid;
        private string _agentname;
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set
            {
                _doclet = value;
                RaisePropertyChanged("DocLet");
                RaisePropertyChanged("Document");
            }
        }
        public string DocTip
        {
            get { return _doctip; }
            set
            {
                _doctip = value;
                RaisePropertyChanged("DocTip");
                RaisePropertyChanged("Document");
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value;
                RaisePropertyChanged("DocPto");
                RaisePropertyChanged("Document");
            }
        }
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value;
                RaisePropertyChanged("DocNum");
                RaisePropertyChanged("Document");
            }
        }

        public string Document
        {
            get
            {
                string retval = "";
                if (!string.IsNullOrEmpty(_doctip))
                    retval = _doctip.Trim() + "-";
                if (!string.IsNullOrEmpty(_doclet))
                    retval = retval+_doclet.Trim() + "-";
                if (_docpto != 0)
                    retval = retval + Edl256.Helper.StrZero(_docpto, 4) + "-";
                if (_docnum != 0)
                    retval = retval + Edl256.Helper.StrZero(_docnum, 8);
                return retval;
            }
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
    }
    #endregion
}
