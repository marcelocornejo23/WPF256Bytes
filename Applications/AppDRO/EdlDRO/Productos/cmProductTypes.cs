using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enProductType
    public class enProductType
    {
        public int PTypeID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmProductType
    public class cmProductType : Edl256.cmCRUD
    {
        private int _ptypeid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PTypeID
        {
            get { return _ptypeid; }
            set { _ptypeid = value; RaisePropertyChanged("PTypeID"); }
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
    }
    #endregion

    #region dgProductType
    public class dgProductType : Edl256.dgRowCrud
    {
        private int _ptypeid;
        private string _ptypename;
        private bool _include;
        private bool _exclude;

        #region Properties
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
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
        public int PTypeID
        {
            get { return _ptypeid; }
            set
            {
                _ptypeid = value;
                RaisePropertyChanged("PTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return PTypeID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "PTypeID":
                    if (PTypeID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE PRODUCTO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
