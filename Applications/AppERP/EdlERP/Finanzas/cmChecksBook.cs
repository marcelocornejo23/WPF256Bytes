using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class cmChecksBook : Edl256.cmCRUD
    {
        private int _checkid;
        private int _bankid;
        private bool? _active;
        private bool? _enabled;
        private string _checknumi;
        private string _checknume;
        private string _checknumc;
        private string _bankname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CheckID
        {
            get { return _checkid; }
            set { _checkid = value; RaisePropertyChanged("CheckID"); }
        }
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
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
        public string CheckNumI
        {
            get { return _checknumi; }
            set { _checknumi = value; RaisePropertyChanged("CheckNumI"); }
        }
        public string CheckNumE
        {
            get { return _checknume; }
            set { _checknume = value; RaisePropertyChanged("CheckNumE"); }
        }
        public string CheckNumC
        {
            get { return _checknumc; }
            set { _checknumc = value; RaisePropertyChanged("CheckNumC"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
    }
}
