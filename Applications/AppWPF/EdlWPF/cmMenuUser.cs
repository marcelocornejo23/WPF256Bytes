using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    public class cmMenuUser : Edl256.cmBaseINPC
    {
        private int _usergroupid;
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
        }
        private int _userid;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }
    }
    public class dgMenuUser : Edl256.dgRow
    {
        private int _usergroupid;
        private int _userid;
        private int _padid;
        private string _padname;
        private int _padordnum;
        private int _menuid;
        private string _menuname;
        private bool _isshortcut;
        private int _ordnum;
        private int _orderus;
        private bool _isopen;

        public int UserGroupID
        {
            get { return _usergroupid; }
            set
            {
                _usergroupid = value;
                RaisePropertyChanged("UserGroupID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int UserID
        {
            get { return _userid; }
            set
            {
                _userid = value;
                RaisePropertyChanged("UserID");
                RaisePropertyChanged("UniqueID");
            }
        }

        public int MenuID
        {
            get { return _menuid; }
            set
            {
                _menuid = value;
                RaisePropertyChanged("MenuID");
                RaisePropertyChanged("UniqueID");
            }
        }

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return UserGroupID.ToString() + "*" + UserID.ToString() + "*" + MenuID.ToString();
            }
        }
        #endregion
        public string MenuName
        {
            get { return _menuname; }
            set { _menuname = value; RaisePropertyChanged("MenuName"); }
        }
        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }
        public string PadName
        {
            get { return _padname; }
            set { _padname = value; RaisePropertyChanged("PadName"); }
        }
        public int PadOrdNum
        {
            get { return _padordnum; }
            set { _padordnum = value; RaisePropertyChanged("PadOrdNum"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
        public int OrderUs
        {
            get { return _orderus; }
            set { _orderus = value; RaisePropertyChanged("OrderUs"); }
        }
        public bool IsShortCut
        {
            get { return _isshortcut; }
            set { _isshortcut = value; RaisePropertyChanged("IsShortCut"); }
        }
        public bool IsOpen
        {
            get { return _isopen; }
            set { _isopen = value; RaisePropertyChanged("IsOpen"); }
        }
    }
}
