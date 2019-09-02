using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region cmSubAccount
    public class cmSubAccount : Edl256.cmBaseINPC
    {
        private int _customerid;
        private int _custpayid;
        private string _custpayname;
        private string _cityname;
        private string _provcode;
        private bool _isdefault;
        private int _ordnum;
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
        }
        public string CustPayName
        {
            get { return _custpayname; }
            set { _custpayname = value; RaisePropertyChanged("CustPayName"); }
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
                string RetVal = "";
                if (!String.IsNullOrEmpty(CityName))
                {
                    RetVal = CityName.Trim();
                    if (!String.IsNullOrEmpty(ProvCode))
                    {
                        RetVal = RetVal + " (" + ProvCode.Trim() + ")";
                    }
                }
                return RetVal;
            }
        }
        public bool IsDefault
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
        private int _custpayid;
        private string _custpayname;
        private string _cityname;
        private string _provcode;
        private bool? _isdefault;
        private int _ordnum;

        #region Properties
        public string CustPayName
        {
            get { return _custpayname; }
            set { _custpayname = value; RaisePropertyChanged("CustPayName"); }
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
                string RetVal = "";
                if (!String.IsNullOrEmpty(CityName))
                {
                    RetVal = CityName.Trim();
                    if (!String.IsNullOrEmpty(ProvCode))
                    {
                        RetVal = RetVal + " (" + ProvCode.Trim() + ")";
                    }
                }
                return RetVal;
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
        public int CustPayID
        {
            get { return _custpayid; }
            set
            {
                _custpayid = value;
                RaisePropertyChanged("CustPayID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return CustPayID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "CustPayID":
                    if (CustPayID == 0)
                        ErrorMsg = "DEBE INGRESAR LA SUBCUENTA";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
