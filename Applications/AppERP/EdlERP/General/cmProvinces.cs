using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enProvince
    public class enProvince
    {
        public string ProvinceID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmProvince
    public class cmProvince : Edl256.cmCRUD
    {
        private string _provinceid;
        private string _name;
        private int _regionid;
        private string _regionname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public string ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int RegionID
        {
            get { return _regionid; }
            set { _regionid = value; RaisePropertyChanged("RegionID"); }
        }
        public string RegionName
        {
            get { return _regionname; }
            set { _regionname = value; RaisePropertyChanged("RegionName"); }
        }
    }
    #endregion

    #region dgProvince
    public class dgProvince : Edl256.dgRowCrud
    {
        private string _provinceid;
        private string _provincename;
        private bool? _include;

        #region Properties
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        public bool? Include
        {
            get { return _include; }
            set
            {
                _include = value;
                RaisePropertyChanged("Include");
                RaisePropertyChanged("Exclude");
            }
        }
        public bool? Exclude
        {
            get { return !_include; }
        }
        #endregion

        #region Validation Unique
        public string ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return ProvinceID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ProvinceID":
                    if (ProvinceID == "")
                        ErrorMsg = "DEBE SELECCIONARSE LA PROVINCIA";
                    break;
                case "Include":
                    if (Include == null)
                        ErrorMsg = "DEBE INDICAR SI ESTE RENGLON SE INCLUYE O SE EXCLUYE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
