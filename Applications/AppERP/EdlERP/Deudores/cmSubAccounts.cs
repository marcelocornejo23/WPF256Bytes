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
        private int _custpayid;
        private int _custinvid;
        private int _invtypeid;
        private string _name;

        public int CustPayID
        {
            get { return _custpayid; }
            set
            {
                _custpayid = value;
                RaisePropertyChanged("CustPayID");
                RaisePropertyChanged("ID");
            }
        }
        public int CustInvID
        {
            get { return _custinvid; }
            set
            {
                _custinvid = value;
                RaisePropertyChanged("CustInvID");
                RaisePropertyChanged("ID");
            }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set
            {
                _invtypeid = value;
                RaisePropertyChanged("InvTypeID");
                RaisePropertyChanged("ID");
            }
        }

        public string ID
        {
            get
            {
                return CustPayID.ToString() + "*" + CustInvID.ToString() + "*" + InvTypeID.ToString();
            }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
    #endregion
}
