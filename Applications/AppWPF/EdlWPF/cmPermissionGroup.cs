using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region dgPermissionGroup
    public class dgPermissionGroup : Edl256.dgRow
    {
        private int _usergroupid;
        private int _userprofileid;
        private int _padid;
        private string _padname;
        private int _padordnum;
        private string _submenu;
        private int _menuid;
        private string _menuname;
        private int _ordnum;
        private bool? _isshortcut;
        private bool? _isvisible;
        private bool? _isenabled;
        private int _userlevelid;
        private string _userlevelname;
        private int _templateid;
        private string _templatename;
        private bool? _isenabledq;
        private bool? _isenabledr;
        private bool? _isenabledi;
        private bool? _isenabledu;
        private bool? _isenabledd;
        private bool? _isenableds;
        private string _note;
        private string _parentcontrol;

        #region Validation Unique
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
        public int UserProfileID
        {
            get { return _userprofileid; }
            set
            {
                _userprofileid = value;
                RaisePropertyChanged("UserProfileID");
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
                return UserGroupID.ToString() + "*" + UserProfileID.ToString() + "*" + MenuID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "UserLevelID":
                    if (UserLevelID == 0)
                        ErrorMsg = "DEBE ASIGNAR EL NIVEL DE ACCESO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Properties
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
        public string SubMenu
        {
            get { return _submenu; }
            set { _submenu = value; RaisePropertyChanged("PadName"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
        public bool? IsShortCut
        {
            get { return _isshortcut; }
            set { _isshortcut = value; RaisePropertyChanged("IsShortCut"); }
        }
        public bool? IsVisible
        {
            get { return _isvisible; }
            set { _isvisible = value; RaisePropertyChanged("IsVisible"); }
        }
        public bool? IsEnabled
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
        public bool? IsEnabledQ
        {
            get { return _isenabledq; }
            set
            {
                if (ParentControl == "ucCrud" || ParentControl == "ucDocs" || ParentControl == "ucRegs")
                    _isenabledq = value;
                else
                    _isenabledq = null;
                RaisePropertyChanged("IsEnabledQ");
            }
        }
        public bool? IsEnabledR
        {
            get { return _isenabledr; }
            set
            {
                if (ParentControl == "ucCrud" || ParentControl == "ucDocs")
                    _isenabledr = value;
                else
                    _isenabledr = null;
                RaisePropertyChanged("IsEnabledR");
            }
        }
        public bool? IsEnabledI
        {
            get { return _isenabledi; }
            set
            {
                if (ParentControl == "ucCrud" || ParentControl == "ucDocs" || ParentControl == "ucRegs")
                    _isenabledi = value;
                else
                    _isenabledi = null;
                RaisePropertyChanged("IsEnabledI");
            }
        }
        public bool? IsEnabledU
        {
            get { return _isenabledu; }
            set
            {
                if (ParentControl == "ucCrud" || ParentControl == "ucDocs" || ParentControl == "ucRegs")
                    _isenabledu = value;
                else
                    _isenabledu = null;
                RaisePropertyChanged("IsEnabledU");
            }
        }
        public bool? IsEnabledD
        {
            get { return _isenabledd; }
            set
            {
                if (ParentControl == "ucCrud" || ParentControl == "ucDocs" || ParentControl == "ucRegs")
                    _isenabledd = value;
                else
                    _isenabledd = null;
                RaisePropertyChanged("IsEnabledD");
            }
        }
        public bool? IsEnabledS
        {
            get { return _isenableds; }
            set
            {
                if (ParentControl == "ucCrud" || ParentControl == "ucDocs")
                    _isenableds = value;
                else
                    _isenableds = null;
                RaisePropertyChanged("IsEnabledS");
            }
        }
        public string ParentControl
        {
            get { return _parentcontrol; }
            set { _parentcontrol = value; RaisePropertyChanged("ParentControl"); }
        }
        public string Note
        {
            get { return _note; }
            set
            {
                _note = value;
                RaisePropertyChanged("Note");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                return !String.IsNullOrEmpty(Note) ? "green" : "";
            }
        }
        #endregion
    }
    #endregion

    public class rgPermissionGroup: Edl256.cmRegs
    {
        #region Properties
        private int _usergroupid;
        private int _userprofileid;
        private int _susergroupid;
        private int _suserprofileid;
        private int _padid;
        public int UserGroupID
        {
            get { return _usergroupid; }
            set
            {
                _usergroupid = value;
                _susergroupid = _usergroupid;
                RaisePropertyChanged("UserGroupID");
                RaisePropertyChanged("SUserGroupID");
            }
        }
        public int SUserGroupID
        {
            get { return _susergroupid; }
            set { _susergroupid = value; RaisePropertyChanged("SUserGroupID"); }
        }
        public int UserProfileID
        {
            get { return _userprofileid; }
            set
            {
                _userprofileid = value;
                _suserprofileid = _userprofileid;
                RaisePropertyChanged("UserProfileID");
                RaisePropertyChanged("SUserProfileID");
            }
        }
        public int SUserProfileID
        {
            get { return _suserprofileid; }
            set { _suserprofileid = value; RaisePropertyChanged("SUserProfileID"); }
        }

        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }
        #endregion

        public Edl256.FullObservableCollection<dgPermissionGroup> Permissions = new Edl256.FullObservableCollection<dgPermissionGroup>();

        #region ResetList
        public override void ResetList()
        {
            if (Permissions != null) Permissions.Clear();
        }
        #endregion
    }
}
