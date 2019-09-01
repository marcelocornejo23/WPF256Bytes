using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enProvince
    public class enProvince
    {
        public int ProvinceID { get; set; }
        public string Name { get; set; }
        public string ProvCode { get; set; }
    }
    #endregion

    #region cmProvince
    public class cmProvince : Edl256.cmCRUD
    {
        private int _provinceid;
        private string _name;
        private string _provcode;
        private string _afipcode;
        private int _regionid;
        private string _regionname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string AfipCode
        {
            get { return _afipcode; }
            set { _afipcode = value; RaisePropertyChanged("AfipCode"); }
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
        private string _provcode;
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
        public string ProvCode
        {
            get { return _provcode; }
            set
            {
                _provcode = value;
                RaisePropertyChanged("ProvCode");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return ProvCode.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ProvCode":
                    if (ProvCode == "")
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
