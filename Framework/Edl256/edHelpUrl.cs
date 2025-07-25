using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Edl256
{
    #region enHelpUrl
    public class enHelpUrl
    {
        public string HelpType { get; set; }
        public string HelpUrl { get; set; }
    }
    #endregion

    #region cmHelpUrl
    public class cmHelpUrl : Edl256.cmBaseINPC
    {
        private string _formid;
        private string _helptype;
        private string _helpurl;

        public string FormID
        {
            get { return _formid; }
            set { _formid = value; RaisePropertyChanged("FormID"); }
        }
        public string HelpType
        {
            get { return _helptype; }
            set { _helptype = value; RaisePropertyChanged("HelpType"); }
        }
        public string HelpUrl
        {
            get { return _helpurl; }
            set { _helpurl = value; RaisePropertyChanged("HelpUrl"); }
        }
    }
    #endregion
}
