using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enBankExpense
    {
        public int BExpID { get; set; }
        public string Name { get; set; }
    }

    public class cmBankExpense : Edl256.cmCRUD
    {
        private int _bexpid;
        private string _name;
        private bool? _iva;
        private bool? _ich;
        private bool? _cal;
        private string _accountid;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int BExpID
        {
            get { return _bexpid; }
            set { _bexpid = value; RaisePropertyChanged("BExpID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Iva
        {
            get { return _iva; }
            set { _iva = value; RaisePropertyChanged("Iva"); }
        }
        public bool? Ich
        {
            get { return _ich; }
            set { _ich = value; RaisePropertyChanged("Ich"); }
        }
        public bool? Cal
        {
            get { return _cal; }
            set { _cal = value; RaisePropertyChanged("Cal"); }
        }
        public string AccountID
        {
            get { return _accountid; }
            set { _accountid = value; RaisePropertyChanged("AccountID"); }
        }
    }
}
