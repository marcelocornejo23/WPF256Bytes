using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region dgUserAcces
    public class dgUserAcces : Edl256.dgRow
    {
        private string _username;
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
                return UserName.ToString() + "*" + GroupName.ToString() + "*" + EntityID.ToString();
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

    #region rgUserAccess
    public class rgUserAccess : Edl256.cmRegs
    {
        #region Properties
        private int _userid;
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
        public bool IsCustom
        {
            get { return _iscustom; }
            set { _iscustom = value; RaisePropertyChanged("IsCustom"); }
        }
        #endregion

        public Edl256.FullObservableCollection<dgUserAcces> Groups = new Edl256.FullObservableCollection<dgUserAcces>();
        public Edl256.FullObservableCollection<dgUserAcces> Entities = new Edl256.FullObservableCollection<dgUserAcces>();
        public Edl256.FullObservableCollection<dgUserAcces> Detail = new Edl256.FullObservableCollection<dgUserAcces>();
        public Edl256.FullObservableCollection<dgUserAcces> Profile = new Edl256.FullObservableCollection<dgUserAcces>();

        public rgUserAccess()
        {
            Groups.CollectionChanged += Groups_CollectionChanged;
            Entities.CollectionChanged += Entities_CollectionChanged;
        }

        private void Groups_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            CheckIsCustom();
            SetDetail();
        }
        private void Entities_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if(e.Action== NotifyCollectionChangedAction.Remove)
            {
                CheckIsCustom();
            }
            SetDetail();
        }

        #region CheckIsCustom
        public void CheckIsCustom()
        {
            IsCustom = false;
            foreach (dgUserAcces item in Groups)
            {
                dgUserAcces group = Profile.Where(x => x.GroupName == item.GroupName & x.EntityID == item.EntityID).First();
                bool isCustom = false;
                if (item.UnLocked != group.UnLocked || item.Locked != group.Locked)
                    isCustom = true;
                item.IsCustom = isCustom;
                Groups.Where(x => x.GroupName == item.GroupName & x.EntityID == item.EntityID).Update(x => x.IsCustom = item.IsCustom);
                if (item.IsCustom) IsCustom = true;
            }
            foreach (dgUserAcces item in Entities.Where(x => !String.IsNullOrEmpty(x.GroupName) & x.EntityID != 0))
            {
                bool isCustom = true;
                foreach (dgUserAcces prof in Profile.Where(x => x.GroupName == item.GroupName & x.EntityID == item.EntityID))
                {
                    if (item.UnLocked == prof.UnLocked & item.Locked == prof.Locked)
                        isCustom = false;
                }
                item.IsCustom = isCustom;
                Entities.Where(x => x.GroupName == item.GroupName & x.EntityID == item.EntityID).Update(x => x.IsCustom = item.IsCustom);
                if (item.IsCustom) IsCustom = true;
            }
            if (Groups.Count() + Entities.Where(x => x.EntityID > 0).Count() != Profile.Count) IsCustom = true;
        }
        #endregion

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
            if (Profile != null) Profile.Clear();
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
