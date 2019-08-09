using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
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
                    RetVal=_entityid.ToString().PadLeft(5, '0');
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
    }
    #endregion

    #region rgUserAccess
    public class rgUserAccess : Edl256.cmRegs
    {
        #region Properties
        private int _userid;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }
        #endregion

        public Edl256.FullObservableCollection<dgUserAcces> Groups = new Edl256.FullObservableCollection<dgUserAcces>();
        public Edl256.FullObservableCollection<dgUserAcces> Entities = new Edl256.FullObservableCollection<dgUserAcces>();
        public Edl256.FullObservableCollection<dgUserAcces> Detail = new Edl256.FullObservableCollection<dgUserAcces>();

        public rgUserAccess()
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

        public void SetDetail()
        {
            Detail.Clear();
            Detail.AddRange(Groups.Where(x => x.UnLocked != null));
            Detail.AddRange(Entities.Where(x => x.UnLocked != null));
        }

        #region ResetList
        public override void ResetList()
        {
            if (Groups != null) Groups.Clear();
            if (Entities != null) Entities.Clear();
        }
        #endregion
    }
    #endregion
}
