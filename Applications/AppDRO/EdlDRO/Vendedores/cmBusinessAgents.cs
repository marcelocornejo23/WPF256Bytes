using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enBusinessAgent
    public class enBusinessAgent
    {
        public int BAgentID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int BAgentTypeID { get; set; }
        public string BAgentTypeName { get; set; }
    }
    #endregion

    #region cmBusinessAgent
    public class cmBusinessAgent : Edl256.cmCRUD
    {
        private int _bagentid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _bagenttypeid;
        private string _bagenttypename;
        private string _note;


        [Edl256.Help(HelpText = "PrimaryKey")]
        public int BAgentID
        {
            get { return _bagentid; }
            set { _bagentid = value; RaisePropertyChanged("BAgentID"); }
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
        public int BAgentTypeID
        {
            get { return _bagenttypeid; }
            set { _bagenttypeid = value; RaisePropertyChanged("BAgentTypeID"); }
        }

        public string BAgentTypeName
        {
            get { return _bagenttypename; }
            set { _bagenttypename = value; RaisePropertyChanged("BAgentTypeName"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
    }
    #endregion

    #region dgBusinessAgentCust
    public class dgBusinessAgentCust : Edl256.dgRowCrud
    {
        private int _bagentid;
        private string _bagentname;
        private bool _active;
        private string _bagenttypename;
        private decimal _persale;
        private decimal _perpaid;
        private decimal _minsale;
        private int _factypeid;
        private string _factypename;

        #region Properties
        public string BAgentName
        {
            get { return _bagentname; }
            set { _bagentname = value; RaisePropertyChanged("BAgentName"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public string BAgentTypeName
        {
            get { return _bagenttypename; }
            set { _bagenttypename = value; RaisePropertyChanged("BAgentTypeName"); }
        }
        public decimal PerSale
        {
            get { return _persale; }
            set { _persale = value; RaisePropertyChanged("PerSale"); }
        }
        public decimal PerPaid
        {
            get { return _perpaid; }
            set { _perpaid = value; RaisePropertyChanged("PerPaid"); }
        }
        public decimal MinSale
        {
            get { return _minsale; }
            set { _minsale = value; RaisePropertyChanged("MinSale"); }
        }
        public string FacTypeName
        {
            get { return _factypename; }
            set { _factypename = value; RaisePropertyChanged("FacTypeName"); }
        }
        #endregion

        #region Validation Unique
        public int BAgentID
        {
            get { return _bagentid; }
            set
            {
                _bagentid = value;
                RaisePropertyChanged("BAgentID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set
            {
                _factypeid = value;
                RaisePropertyChanged("FactTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return BAgentID.ToString() + FacTypeID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "BAgentID":
                    if (BAgentID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL AGENTE DE NEGOCIOS";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}

