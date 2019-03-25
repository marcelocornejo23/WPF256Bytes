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
    }
    #endregion

    #region enBankCheck
    public class enBankCheck
    {
        public string BankCityID { get; set; }
        public int BankID { get; set; }
        public string BankName { get; set; }
        public int CityID { get; set; }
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
