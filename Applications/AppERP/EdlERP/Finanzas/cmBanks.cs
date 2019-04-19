using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enBank
    public class enBank
    {
        public int BankID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmBank
    public class cmBank : Edl256.cmCRUD
    {
        private int _bankid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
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

    #region cmBankCheck
    public class cmBankCheck: Edl256.cmBaseINPC
    {
        private string _bankcityid;
        private int _bankid;
        private int _cityid;
        public int BankID
        {
            get { return _bankid; }
            set
            {
                _bankid = value;
                RaisePropertyChanged("BankID");
            }
        }
        public int CityID
        {
            get { return _cityid; }
            set
            {
                _cityid = value;
                RaisePropertyChanged("CityID");
            }
        }
        public string BankCityID
        {
            get { return _bankcityid; }
            set
            {
                _bankcityid = value;
                RaisePropertyChanged("BankCityID");
            }
        }
        ////public string BankCityID
        ////{
        ////    get
        ////    {
        ////        return BankID.ToString().Trim() + CityID.ToString().Trim();
        ////    }
        ////}
        public string BankName { get; set; }
        public string CityName { get; set; }
        public string ProvinceID { get; set; }
        public string PostalCode { get; set; }
        public int CurrencyID { get; set; }
        public string Currency { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
    }
    #endregion
}
