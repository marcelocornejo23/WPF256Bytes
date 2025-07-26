using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Edl256
{
    #region cmWebDoc
    public class cmWebDoc : Edl256.cmBaseINPC
    {
        private string _formid;
        private string _doctype;
        private string _doctitle = "";
        private string _tabheader;
        private bool _tabduplicate;
        private string _urladdress;

        public string FormID
        {
            get { return _formid; }
            set { _formid = value; RaisePropertyChanged("FormID"); }
        }
        public string DocType
        {
            get { return _doctype; }
            set { _doctype = value; RaisePropertyChanged("DocType"); }
        }
        public string DocTitle
        {
            get { return _doctitle; }
            set { _doctitle = value; RaisePropertyChanged("DocTitle"); }
        }
        public string TabHeader
        {
            get { return _tabheader; }
            set { _tabheader = value; RaisePropertyChanged("TabHeader"); }
        }
        public bool TabDuplicate
        {
            get { return _tabduplicate; }
            set { _tabduplicate = value; RaisePropertyChanged("TabDuplicate"); }
        }
        public string UrlAddress
        {
            get { return _urladdress; }
            set { _urladdress = value; RaisePropertyChanged("UrlAddress"); }
        }
    }
    #endregion
}
