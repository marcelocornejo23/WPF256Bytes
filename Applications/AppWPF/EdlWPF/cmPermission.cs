using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region cmPermission
    public class cmPermission : Edl256.cmBaseINPC
    {
        private int _userid;
        private int _userlevelid;
        private int _usergroupid;
        private int _padid;
        private string _padname;
        private int _padordnum;
        private int _menuid;
        private string _menuname;
        private int _ordnum;
        private bool _isshortcut;
        private bool _isvisible;
        private bool _isenabled;
        private int _templateid;
        private bool _isenabledq;
        private bool _isenabledr;
        private bool _isenabledi;
        private bool _isenabledu;
        private bool _isenabledd;
        private bool _isenableds;

        public string UserName;
        public string UserGroupName;
        public string UserLevelName;
        public string TemplateName;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }
        public int UserLevelID
        {
            get { return _userlevelid; }
            set { _userlevelid = value; RaisePropertyChanged("UserLevelID"); }
        }
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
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
        public int MenuID
        {
            get { return _menuid; }
            set { _menuid = value; RaisePropertyChanged("MenuID"); }
        }
        public string MenuName
        {
            get { return _menuname; }
            set { _menuname = value; RaisePropertyChanged("MenuName"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
        public bool IsShortCut
        {
            get { return _isshortcut; }
            set { _isshortcut = value; RaisePropertyChanged("IsShortCut"); }
        }
        public bool IsVisible
        {
            get { return _isvisible; }
            set { _isvisible = value; RaisePropertyChanged("IsVisible"); }
        }
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public bool IsEnabled
        {
            get { return _isenabled; }
            set { _isenabled = value; RaisePropertyChanged("IsEnabled"); }
        }
        public bool IsEnabledQ
        {
            get { return _isenabledq; }
            set { _isenabledq = value; RaisePropertyChanged("IsEnabledQ"); }
        }
        public bool IsEnabledR
        {
            get { return _isenabledr; }
            set { _isenabledr = value; RaisePropertyChanged("IsEnabledR"); }
        }
        public bool IsEnabledI
        {
            get { return _isenabledi; }
            set { _isenabledi = value; RaisePropertyChanged("IsEnabledI"); }
        }
        public bool IsEnabledU
        {
            get { return _isenabledu; }
            set { _isenabledu = value; RaisePropertyChanged("IsEnabledU"); }
        }
        public bool IsEnabledD
        {
            get { return _isenabledd; }
            set { _isenabledd = value; RaisePropertyChanged("IsEnabledD"); }
        }
        public bool IsEnabledS
        {
            get { return _isenableds; }
            set { _isenableds = value; RaisePropertyChanged("IsEnabledS"); }
        }
    }
    #endregion

    #region dgPermission
    public class dgPermission : Edl256.dgRow
    {
        private int _userid;
        private int _padid;
        private string _padname;
        private int _padordnum;
        private int _menuid;
        private string _menuname;
        private int _ordnum;
        private bool _isshortcut;
        private bool _isvisible;
        private bool _isenabled;
        private int _userlevelid;
        private string _userlevelname;
        private int _templateid;
        private string _templatename;
        private bool _isenabledq;
        private bool _isenabledr;
        private bool _isenabledi;
        private bool _isenabledu;
        private bool _isenabledd;
        private bool _isenableds;

        #region Validation Unique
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

        public override string UniqueID
        {
            get
            {
                return UserID.ToString() + "*" + MenuID.ToString();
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
        public bool IsShortCut
        {
            get { return _isshortcut; }
            set { _isshortcut = value; RaisePropertyChanged("IsShortCut"); }
        }
        public bool IsVisible
        {
            get { return _isvisible; }
            set { _isvisible = value; RaisePropertyChanged("IsVisible"); }
        }
        public bool IsEnabled
        {
            get { return _isenabled; }
            set { _isenabled = value; RaisePropertyChanged("IsEnabled"); }
        }
        public int UserLevelID
        {
            get { return _userlevelid; }
            set { _userlevelid = value; RaisePropertyChanged("UserLevelID"); }
        }
        public string UserLevelName
        {
            get { return _userlevelname; }
            set { _userlevelname = value; RaisePropertyChanged("UserLevelName"); }
        }

        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public string TemplateName
        {
            get { return _templatename; }
            set { _templatename = value; RaisePropertyChanged("TemplateName"); }
        }
        public bool IsEnabledQ
        {
            get { return _isenabledq; }
            set { _isenabledq = value; RaisePropertyChanged("IsEnabledQ"); }
        }
        public bool IsEnabledR
        {
            get { return _isenabledr; }
            set { _isenabledr = value; RaisePropertyChanged("IsEnabledR"); }
        }
        public bool IsEnabledI
        {
            get { return _isenabledi; }
            set { _isenabledi = value; RaisePropertyChanged("IsEnabledI"); }
        }
        public bool IsEnabledU
        {
            get { return _isenabledu; }
            set { _isenabledu = value; RaisePropertyChanged("IsEnabledU"); }
        }
        public bool IsEnabledD
        {
            get { return _isenabledd; }
            set { _isenabledd = value; RaisePropertyChanged("IsEnabledD"); }
        }
        public bool IsEnabledS
        {
            get { return _isenableds; }
            set { _isenableds = value; RaisePropertyChanged("IsEnabledS"); }
        }
    }
    #endregion

    public class rgPermission : Edl256.cmRegs
    {
        #region Properties
        private int _userid;
        private int _padid;
        private int _usergroupid;
        private int _userlevelid;
        private int _suserid;
        public int UserID
        {
            get { return _userid; }
            set
            {
                _userid = value;
                _suserid = _userid;
                RaisePropertyChanged("UserID");
                RaisePropertyChanged("SUserID");
            }
        }
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
        }
        public int UserLevelID
        {
            get { return _userlevelid; }
            set { _userlevelid = value;  RaisePropertyChanged("UserLevelID");  }
        }
        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }
        public int SUserID
        {
            get { return _suserid; }
            set { _suserid = value; RaisePropertyChanged("SUserID"); }
        }
        #endregion

        public Edl256.FullObservableCollection<dgPermission> Permissions = new Edl256.FullObservableCollection<dgPermission>();

        #region ResetList
        public override void ResetList()
        {
            if (Permissions != null) Permissions.Clear();
        }
        #endregion
    }

    #region rfPermission

    public class rfPermission : Edl256.cmReps
    {
        public int UserID { get; set; }
        public int UserGroupID { get; set; }
        public int UserLevelID { get; set; }
        public int PadID { get; set; }
    }
    #endregion
}
