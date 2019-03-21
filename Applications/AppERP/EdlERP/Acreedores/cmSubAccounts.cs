using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP.Acreedores
{
    #region cmSubAccount
    public class cmSubAccount : Edl256.cmBaseINPC
    {
        private int _supplierid;
        private int _supppayid;
        private string _supppayname;
        private string _cityname;
        private string _provinceid;
        private bool? _isdefault;
        private int _ordnum;
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public int SuppPayID
        {
            get { return _supppayid; }
            set { _supppayid = value; RaisePropertyChanged("SuppPayID"); }
        }
        public string SuppPayName
        {
            get { return _supppayname; }
            set { _supppayname = value; RaisePropertyChanged("SuppPayName"); }
        }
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
        public string ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                RaisePropertyChanged("City");
            }
        }

        public string City
        {
            get
            {
                string _retval = "";
                if (!String.IsNullOrEmpty(_cityname) & !String.IsNullOrEmpty(_provinceid))
                    _retval = _cityname.Trim() + " (" + _provinceid + ")";
                return _retval;
            }
        }
        public bool? IsDefault
        {
            get { return _isdefault; }
            set { _isdefault = value; RaisePropertyChanged("IsDefault"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
    }
    #endregion

    #region dgSubAccount
    public class dgSubAccount : Edl256.dgRowCrud
    {
        private int _supplierid;
        private int _supppayid;
        private string _supppayname;
        private string _cityname;
        private string _provinceid;
        private bool? _isdefault;
        private int _ordnum;

        #region Properties
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SuppPayName
        {
            get { return _supppayname; }
            set { _supppayname = value; RaisePropertyChanged("SuppPayName"); }
        }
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
        public string ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                RaisePropertyChanged("City");
            }
        }

        public string City
        {
            get
            {
                string _retval = "";
                if (!String.IsNullOrEmpty(_cityname) & !String.IsNullOrEmpty(_provinceid))
                    _retval = _cityname.Trim() + " (" + _provinceid + ")";
                return _retval;
            }
        }
        public bool? IsDefault
        {
            get { return _isdefault; }
            set { _isdefault = value; RaisePropertyChanged("IsDefault"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
        #endregion

        #region Validation Unique
        public int SuppPayID
        {
            get { return _supppayid; }
            set
            {
                _supppayid = value;
                RaisePropertyChanged("SuppPayID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return SuppPayID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "SuppPayID":
                    if (SuppPayID == 0)
                        ErrorMsg = "DEBE INGRESAR LA SUBCUENTA";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
