using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enCities
    public class enCities
    {
        public int CityID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string PostalCode { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
    }
    #endregion

    #region cmCities
    public class cmCities : Edl256.cmCRUD
    {
        private int _cityid;
        private string _name;
        private int _provinceid;
        private string _provcode;
        private string _postalcode;
        private bool? _postalenabled=true;
        private bool? _active;
        private bool? _enabled;
        private string _provincename;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }
        public bool? PostalEnabled
        {
            get { return _postalenabled; }
            set { _postalenabled = value; RaisePropertyChanged("PostalEnabled"); }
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
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
    }
    #endregion

    #region dgCities
    public class dgCities : Edl256.dgRowCrud
    {
        private int _cityid;
        private string _cityname;
        private string _provcode;
        private bool? _include;

        #region Properties
        public string CityName
        {
            get { return _cityname; }
            set
            {
                _cityname = value;
                RaisePropertyChanged("CityName");
                RaisePropertyChanged("City");
            }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set
            {
                _provcode = value;
                RaisePropertyChanged("ProvCode");
                RaisePropertyChanged("City");
            }
        }

        public string City
        {
            get
            {
                string _retval = "";
                if (!String.IsNullOrEmpty(_cityname) & !String.IsNullOrEmpty(_provcode))
                    _retval = _cityname.Trim() + " (" + _provcode + ")";
                return _retval;
            }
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
        public int CityID
        {
            get { return _cityid; }
            set
            {
                _cityid = value;
                RaisePropertyChanged("CityID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return CityID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "CityID":
                    if (CityID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE LA CIUDAD";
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

    #region enCitiesItems
    public class enCitiesItems : Edl256.enCollectionItems
    {
        public string ProvCode { get; set; }
    }
    #endregion
}
