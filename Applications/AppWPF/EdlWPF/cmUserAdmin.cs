using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region dgUserGroupAdmin
    public class dgUserGroupAdmin : Edl256.dgRow
    {
        private int _userid;
        private int _usergroupid;
        private string _usergroupname;
        private bool _active;

        #region Properties
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }

        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string UserGroupName
        {
            get { return _usergroupname; }
            set { _usergroupname = value; RaisePropertyChanged("UserGroupName"); }
        }

        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public override string UniqueID
        {
            get
            {
                return UserGroupID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    public class rgUserGroupAdmin : Edl256.cmRegs
    {
        #region Properties
        private int _userid;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }
        #endregion

        public Edl256.FullObservableCollection<dgUserGroupAdmin> UserGroupAdmins = new Edl256.FullObservableCollection<dgUserGroupAdmin>();

        #region ResetList
        public override void ResetList()
        {
            if (UserGroupAdmins != null) UserGroupAdmins.Clear();
        }
        #endregion
    }
}
