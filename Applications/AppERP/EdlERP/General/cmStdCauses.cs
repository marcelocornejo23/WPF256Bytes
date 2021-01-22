using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enStdCause
    public class enStdCause
    {
        public int StdCauseID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmStdCause
    public class cmStdCause : Edl256.cmCRUD
    {
        private int _stdcauseid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int StdCauseID
        {
            get { return _stdcauseid; }
            set { _stdcauseid = value; RaisePropertyChanged("StdCauseID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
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

    #region dgStdCauseDoc
    public class dgStdCauseDoc : Edl256.dgRowCrud
    {
        private string _doctyp;
        private string _name;
        private string _doctype;
        private bool? _stdd;
        private bool? _stdr;
        private bool? _stdp;
        private bool? _stdc;
        private bool? _stda;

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
        public bool? StdD
        {
            get { return _stdd; }
            set { _stdd = value; RaisePropertyChanged("StdD"); }
        }
        public bool? StdR
        {
            get { return _stdr; }
            set { _stdr = value; RaisePropertyChanged("StdR"); }
        }
        public bool? StdP
        {
            get { return _stdp; }
            set { _stdp = value; RaisePropertyChanged("StdP"); }
        }
        public bool? StdC
        {
            get { return _stdc; }
            set { _stdc = value; RaisePropertyChanged("StdC"); }
        }
        public bool? StdA
        {
            get { return _stda; }
            set { _stda = value; RaisePropertyChanged("StdA"); }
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

    #region cmCrudStdCause
    public class cmCrudStdCause : cmStdCause
    {
        public Edl256.FullObservableCollection<dgStdCauseDoc> StdCauseDocs = new Edl256.FullObservableCollection<dgStdCauseDoc>();

        #region ResetList
        public override void ResetList()
        {
            if (StdCauseDocs != null) StdCauseDocs.Clear();
        }
        #endregion
    }
    #endregion
}
