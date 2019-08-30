using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enEntityGroup
    public class enEntityGroup
    {
        public int GroupID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmEntityGroup
    public class cmEntityGroup : Edl256.cmCRUD
    {
        private int _groupid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int GroupID
        {
            get { return _groupid; }
            set { _groupid = value; RaisePropertyChanged("GroupID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
    }
    #endregion

    #region dgEntityGroup
    public class dgEntityGroup : Edl256.dgRow
    {
        private int _groupid;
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
        public int GroupID
        {
            get { return _groupid; }
            set
            {
                _groupid = value;
                RaisePropertyChanged("GroupID");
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
                return GroupID.ToString() + "*" + GroupName.ToString() + "*" + EntityID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmCrudEntityGroup
    public class cmCrudEntityGroup: cmEntityGroup
    {
        public Edl256.FullObservableCollection<dgEntityGroup> Groups = new Edl256.FullObservableCollection<dgEntityGroup>();

        #region ResetList
        public override void ResetList()
        {
            if (Groups != null) Groups.Clear();
        }
        #endregion
    }
    #endregion
}
