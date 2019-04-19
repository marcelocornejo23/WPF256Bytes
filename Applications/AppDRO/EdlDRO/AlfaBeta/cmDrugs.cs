using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    #region enDrug
    public class enDrug
    {
        public int DrugID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmDrug
    public class cmDrug : Edl256.cmCRUD
    {
        private int _drugid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _itypeid;
        private int _anexoid;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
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
        public int ITypeID
        {
            get { return _itypeid; }
            set { _itypeid = value; RaisePropertyChanged("ITypeID"); }
        }
        public int AnexoID
        {
            get { return _anexoid; }
            set { _anexoid = value; RaisePropertyChanged("AnexoID"); }
        }
    }
    #endregion

    #region dgDrug
    public class dgDrug : Edl256.dgRowCrud
    {
        private int _drugid;
        private string _drugname;
        private bool _include;
        private bool _exclude;

        #region Properties
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }
        public bool Include
        {
            get { return _include; }
            set { _include = value; RaisePropertyChanged("Include"); }
        }
        public bool Exclude
        {
            get { return _exclude; }
            set { _exclude = value; RaisePropertyChanged("Exclude"); }
        }
        #endregion

        #region Validation Unique
        public int DrugID
        {
            get { return _drugid; }
            set
            {
                _drugid = value;
                RaisePropertyChanged("DrugID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return DrugID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "DrugID":
                    if (DrugID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE LA DROGA";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
