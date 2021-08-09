using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region dgEntityGroupProfAcc
    public class dgEntityGroupProfAcc : Edl256.dgRow
    {
        private int _usergroupid;
        private int _userprofileid;
        private int _groupid;
        private string _groupname;
        public string _grouptypename;
        private bool? _unlocked;
        private bool? _locked;
        private bool _iscustom;

        #region Properties
        public bool? UnLocked
        {
            get { return _unlocked; }
            set
            {
                _unlocked = value;
                if (_unlocked != null) _locked = !_unlocked;
                RaisePropertyChanged("UnLocked");
                RaisePropertyChanged("Locked");
            }
        }
        public bool? Locked
        {
            get { return _locked; }
            set
            {
                _locked = value;
                if (_locked != null) _unlocked = !_locked;
                RaisePropertyChanged("Locked");
                RaisePropertyChanged("UnLocked");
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
        public string GroupTypeName
        {
            get { return _grouptypename; }
            set { _grouptypename = value; RaisePropertyChanged("GroupTypeName"); }
        }
        #endregion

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
        public string GroupName
        {
            get { return _groupname; }
            set
            {
                _groupname = value;
                RaisePropertyChanged("GroupName");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int GroupID
        {
            get { return _groupid; }
            set
            {
                _groupid = value;
                RaisePropertyChanged("GroupID");
                RaisePropertyChanged("GroupCode");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string GroupCode
        {
            get
            {
                string RetVal = "";
                if (_groupid != 0)
                    RetVal = _groupid.ToString().PadLeft(5, '0');
                return RetVal;
            }
        }
        public override string UniqueID
        {
            get
            {
                return UserGroupID.ToString() + "*" + UserProfileID.ToString() + "*" + GroupID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "GroupName":
                    if (String.IsNullOrEmpty(GroupName))
                        ErrorMsg = "LA DESCRIPCION NO PUEDE QUEDAR VACIA";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region rgEntityGroupProfAcc
    public class rgEntityGroupProfAcc : Edl256.cmRegs
    {
        #region Properties
        private int _usergroupid;
        private int _userprofileid;
        private int _susergroupid;
        private int _suserprofileid;
        private int _grouptypeid;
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
        public int GroupTypeID
        {
            get { return _grouptypeid; }
            set { _grouptypeid = value; RaisePropertyChanged("GroupTypeID"); }
        }
        #endregion

        public Edl256.FullObservableCollection<dgEntityGroupProfAcc> Groups = new Edl256.FullObservableCollection<dgEntityGroupProfAcc>();
        public Edl256.FullObservableCollection<dgEntityGroupProfAcc> Detail = new Edl256.FullObservableCollection<dgEntityGroupProfAcc>();

        public rgEntityGroupProfAcc()
        {
            Groups.CollectionChanged += Groups_CollectionChanged;
        }

        private void Groups_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            SetDetail();
        }

        #region SetDetail
        public void SetDetail()
        {
            Detail.Clear();
            Detail.AddRange(Groups.Where(x => x.UnLocked != null));
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Groups != null) Groups.Clear();
        }
        #endregion
    }
    #endregion
}
