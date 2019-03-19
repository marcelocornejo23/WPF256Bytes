using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP.Acreedores
{
    #region cmSubAccount
    public class cmSubAccount: Edl256.cmBaseINPC
    {
        private int _supppayid;
        private int _suppinvid;
        private int _invtypeid;
        private string _name;

        public int SuppPayID
        {
            get { return _supppayid; }
            set
            {
                _supppayid = value;
                RaisePropertyChanged("SuppPayID");
                RaisePropertyChanged("ID");
            }
        }
        public int SuppInvID
        {
            get { return _suppinvid; }
            set
            {
                _suppinvid = value;
                RaisePropertyChanged("SuppInvID");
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
                return SuppPayID.ToString() + "*" + SuppInvID.ToString() + "*" + InvTypeID.ToString();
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
