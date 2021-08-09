using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region dgEntityGroupUserAcc
    public class dgEntityGroupUserAcc : Edl256.dgRow
    {
        private string _username;
        private int _groupid;
        private string _groupname;
        public string GroupTypeName;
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
        #endregion

        #region Validation Unique
        public string UserName
        {
            get { return _username; }
            set
            {
                _username = value;
                RaisePropertyChanged("UserName");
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
                return UserName.ToString() + "*" + GroupID.ToString();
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

    #region rgEntityGroupUserAcc
    public class rgEntityGroupUserAcc : Edl256.cmRegs
    {
        #region Properties
        private int _userid;
        private int _suserid;
        private bool _iscustom;
        private int _grouptypeid;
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
        public bool IsCustom
        {
            get { return _iscustom; }
            set { _iscustom = value; RaisePropertyChanged("IsCustom"); }
        }
        public int GroupTypeID
        {
            get { return _grouptypeid; }
            set { _grouptypeid = value; RaisePropertyChanged("GroupTypeID"); }
        }
        #endregion

        public Edl256.FullObservableCollection<dgEntityGroupUserAcc> Groups = new Edl256.FullObservableCollection<dgEntityGroupUserAcc>();
        public Edl256.FullObservableCollection<dgEntityGroupUserAcc> Profile = new Edl256.FullObservableCollection<dgEntityGroupUserAcc>();
        public Edl256.FullObservableCollection<dgEntityGroupUserAcc> Detail = new Edl256.FullObservableCollection<dgEntityGroupUserAcc>();

        public rgEntityGroupUserAcc()
        {
            Groups.CollectionChanged += Groups_CollectionChanged;
        }

        private void Groups_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            SetDetail();
        }

        #region CheckIsCustom
        public void CheckIsCustom()
        {
            IsCustom = false;
            foreach (dgEntityGroupUserAcc item in Groups)
            {
                dgEntityGroupUserAcc group = Profile.Where(x => x.GroupID == item.GroupID).First();
                bool isCustom = false;
                if (item.UnLocked != group.UnLocked || item.Locked != group.Locked)
                    isCustom = true;
                item.IsCustom = isCustom;
                Groups.Where(x => x.GroupID == item.GroupID).Update(x => x.IsCustom = item.IsCustom);
                if (item.IsCustom) IsCustom = true;
            }
        }
        #endregion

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
