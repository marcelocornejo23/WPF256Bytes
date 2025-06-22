using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enPermission
    public class enPermission
    {
        public int MenuID { get; set; }
        public bool IsVisible { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsEnabledQ { get; set; }
        public bool IsEnabledR { get; set; }
        public bool IsEnabledI { get; set; }
        public bool IsEnabledU { get; set; }
        public bool IsEnabledD { get; set; }
        public bool IsEnabledS { get; set; }
    }
    #endregion

    #region cmPermission
    public class cmPermission : Edl256.cmBaseINPC
    {
        private int _userid;
        private int _userprofileid;
        private int _usergroupid;
        private int _padid;
        private string _padname;
        private int _padordnum;
        private string _submenu;
        private int _menuid;
        private string _menuname;
        private int _ordnum;
        private bool _isshortcut;
        private bool _isvisible;
        private bool _isenabled;
        private int _userlevelid;
        private int _templateid;
        private bool _isenabledq;
        private bool _isenabledr;
        private bool _isenabledi;
        private bool _isenabledu;
        private bool _isenabledd;
        private bool _isenableds;

        public string UserName;
        public string UserGroupName;
        public string UserProfileName;
        public string UserLevelName;
        public string TemplateName;
        public int IsFilter;
        public bool IsCustom;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }
        public int UserProfileID
        {
            get { return _userprofileid; }
            set { _userprofileid = value; RaisePropertyChanged("UserProfileID"); }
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
        public string SubMenu
        {
            get { return _submenu; }
            set { _submenu = value; RaisePropertyChanged("PadName"); }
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
        public int UserLevelID
        {
            get { return _userlevelid; }
            set { _userlevelid = value; RaisePropertyChanged("UserLevelID"); }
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
        #region Fields
        private int _userid;
        private int _usergroupid;
        private int _userprofileid;
        private int _padid;
        private string _padname;
        private int _padordnum;
        private string _submenu;
        private int _menuid;
        private string _menuname;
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
        private bool _iscustom;
        private int _isfilter;
        private int _menuisfilter;
        private string _parentcontrol;
        #endregion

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
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
        }
        public int UserProfileID
        {
            get { return _userprofileid; }
            set { _userprofileid = value; RaisePropertyChanged("UserProfileID"); }
        }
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
        public string ParentControl
        {
            get { return _parentcontrol; }
            set { _parentcontrol = value; RaisePropertyChanged("ParentControl"); }
        }
        public bool? IsShortCut
        {
            get { return _isshortcut; }
            set { _isshortcut = value; RaisePropertyChanged("IsShortCut"); }
        }
        public bool? IsVisible
        {
            get { return _isvisible; }
            set
            {
                _isvisible = value;
                RaisePropertyChanged("IsVisible");
                RaisePropertyChanged("Flag2");
            }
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
        public int MenuIsFilter
        {
            get { return _menuisfilter; }
            set
            {
                _menuisfilter = value;
                RaisePropertyChanged("MenuIsFilter");
                RaisePropertyChanged("Flag2");
            }
        }
        public int IsFilter
        {
            get { return _isfilter; }
            set
            {
                _isfilter = value;
                RaisePropertyChanged("IsFilter");
                RaisePropertyChanged("Flag2");
            }
        }
        public string Flag2
        {
            get
            {
                return IsFilter > 0 || (MenuIsFilter > 0 && IsVisible != null && (bool)IsVisible) ? (MenuIsFilter == 1 ? "yellow" : "orange") : "";
            }
        }
        public bool IsCustom
        {
            get { return _iscustom; }
            set
            {
                _iscustom = value;
                RaisePropertyChanged("IsCustom");
                RaisePropertyChanged("Flag3");
            }
        }
        public string Flag3
        {
            get
            {
                return IsCustom ? "red" : "";
            }
        }
        #endregion
    }
    #endregion

    public class rgPermission : Edl256.cmRegs
    {
        #region Properties
        private int _userid;
        private int _padid;
        private int _usergroupid;
        private int _userprofileid;
        private int _suserid;
        private bool _iscustom;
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
        public int SUserID
        {
            get { return _suserid; }
            set { _suserid = value; RaisePropertyChanged("SUserID"); }
        }
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
        }
        public int UserProfileID
        {
            get { return _userprofileid; }
            set { _userprofileid = value; RaisePropertyChanged("UserProfileID"); }
        }
        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }
        public bool IsCustom
        {
            get { return _iscustom; }
            set { _iscustom = value; RaisePropertyChanged("IsCustom"); }
        }
        #endregion

        public List<enPermission> PermisAdmin=new List<enPermission>();
        public Edl256.FullObservableCollection<dgPermission> Permissions = new Edl256.FullObservableCollection<dgPermission>();
        public Edl256.FullObservableCollection<dgPermission> PermissionGroups = new Edl256.FullObservableCollection<dgPermission>();

        public rgPermission()
        {
            Permissions.CollectionChanged += Permissions_CollectionChanged;
        }

        #region CollectionChanged
        private void Permissions_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            CheckIsCustom();
        }

        public void CheckIsCustom()
        {
            IsCustom = false;
            foreach (dgPermission item in Permissions)
            {
                if (item.IsVisible != null)
                {
                    dgPermission group = PermissionGroups.Where(x => x.MenuID == item.MenuID).First();
                    bool isCustom = false;
                    if (item.IsVisible != group.IsVisible || item.IsEnabled != group.IsEnabled ||
                        ((item.UserLevelID != group.UserLevelID || item.TemplateID != group.TemplateID) & (bool)item.IsVisible) ||
                        item.IsEnabledQ != group.IsEnabledQ || item.IsEnabledR != group.IsEnabledR ||
                        item.IsEnabledI != group.IsEnabledI || item.IsEnabledU != group.IsEnabledU ||
                        item.IsEnabledD != group.IsEnabledD || item.IsEnabledS != group.IsEnabledS)
                        isCustom = true;
                    item.IsCustom = isCustom;
                    Permissions.Where(x => x.MenuID == item.MenuID).Update(x => x.IsCustom = item.IsCustom).Update(x => x.IsVisible = item.IsVisible);
                    if (item.IsCustom) IsCustom = true;
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Permissions != null) Permissions.Clear();
            if (PermissionGroups != null) PermissionGroups.Clear();
        }
        #endregion
    }

    #region rfPermission

    public class rfPermission : Edl256.cmReps
    {
        public int UserID { get; set; }
        public int UserGroupID { get; set; }
        public int UserProfileID { get; set; }
        public int PadID { get; set; }
    }
    #endregion
}
