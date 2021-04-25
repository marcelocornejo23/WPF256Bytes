using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enTransfType
    public class enTransfType
    {
        public int TTypeID { get; set; }
        public string Name { get; set; }
        public int OrdNum { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmTransfType
    public class cmTransfType : Edl256.cmCRUD
    {
        private int _ttypeid;
        private string _name;
        private int _bexpid;
        private bool? _idc;
        private int _ordnum;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TTypeID
        {
            get { return _ttypeid; }
            set { _ttypeid = value; RaisePropertyChanged("TTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int BExpID
        {
            get { return _bexpid; }
            set { _bexpid = value; RaisePropertyChanged("BExpID"); }
        }
        public bool? Idc
        {
            get { return _idc; }
            set { _idc = value; RaisePropertyChanged("Idc"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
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
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
    }
    #endregion

    #region dgTransfTypesDocs
    public class dgTransfTypesDocs : Edl256.dgRowCrud
    {
        private int _TTypeID;
        private string _doctyp;
        private string _doctypname;
        private bool _active;
        public int TTypeID
        {
            get { return _TTypeID; }
            set { _TTypeID = value; RaisePropertyChanged("TTypeID"); }
        }
        public string DocTyp
        {
            get { return _doctyp; }
            set { _doctyp = value; RaisePropertyChanged("DocTyp"); }
        }
        public string DocTypName
        {
            get { return _doctypname; }
            set { _doctypname = value; RaisePropertyChanged("DocTypName"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
    }
    #endregion

    #region cmCrudTransfTypes
    public class cmCrudTransfTypes : cmTransfType
    {
        public Edl256.FullObservableCollection<dgTransfTypesDocs> Docs = new Edl256.FullObservableCollection<dgTransfTypesDocs>();

        #region ResetList
        public override void ResetList()
        {
            if (Docs != null) Docs.Clear();
        }
        #endregion
    }
    #endregion
}
