using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region dgGroupAcces
    public class dgGroupAcces : Edl256.dgRow
    {
        private int _usergroupid;
        private int _userprofileid;
        private string _groupname;
        private int _entityid;
        private string _entityname;
        private bool? _unlocked;
        private bool? _locked;
        private bool _iscustom;

        #region Properties
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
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
        public int EntityID
        {
            get { return _entityid; }
            set
            {
                _entityid = value;
                RaisePropertyChanged("EntityID");
                RaisePropertyChanged("EntityCode");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string EntityCode
        {
            get
            {
                string RetVal = "";
                if (_entityid != 0)
                    RetVal = _entityid.ToString().PadLeft(5, '0');
                return RetVal;
            }
        }
        public override string UniqueID
        {
            get
            {
                return UserGroupID.ToString() + "*" + UserProfileID.ToString() + "*" + GroupName.ToString() + "*" + EntityID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "EntityName":
                    if (String.IsNullOrEmpty(EntityName))
                        ErrorMsg = "LA DESCRIPCION NO PUEDE QUEDAR VACIA";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region rgGroupAccess
    public class rgGroupAccess : Edl256.cmRegs
    {
        #region Properties
        private int _usergroupid;
        private int _userprofileid;
        private int _susergroupid;
        private int _suserprofileid;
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
        #endregion

        public Edl256.FullObservableCollection<dgGroupAcces> Groups = new Edl256.FullObservableCollection<dgGroupAcces>();
        public Edl256.FullObservableCollection<dgGroupAcces> Entities = new Edl256.FullObservableCollection<dgGroupAcces>();
        public Edl256.FullObservableCollection<dgGroupAcces> Detail = new Edl256.FullObservableCollection<dgGroupAcces>();

        public rgGroupAccess()
        {
            Groups.CollectionChanged += Groups_CollectionChanged;
            Entities.CollectionChanged += Entities_CollectionChanged;
        }

        private void Groups_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            SetDetail();
        }
        private void Entities_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            SetDetail();
        }

        #region SetDetail
        public void SetDetail()
        {
            Detail.Clear();
            Detail.AddRange(Groups.Where(x => x.UnLocked != null));
            Detail.AddRange(Entities.Where(x => x.UnLocked != null));
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Groups != null) Groups.Clear();
            if (Entities != null) Entities.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Entities.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion
}
