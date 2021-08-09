using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enEntityGroupType
    public class enEntityGroupType
    {
        public int GroupTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmEntityGroupType
    public class cmEntityGroupType : Edl256.cmCRUD
    {
        private int _grouptypeid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int GroupTypeID
        {
            get { return _grouptypeid; }
            set { _grouptypeid = value; RaisePropertyChanged("GroupTypeID"); }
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

    #region enEntityGroup
    public class enEntityGroup
    {
        public int GroupID { get; set; }
        public string Name { get; set; }
        public string GroupTypeName { get; set; }
    }
    #endregion

    #region cmEntityGroup
    public class cmEntityGroup : Edl256.cmCRUD
    {
        private int _groupid;
        private int _grouptypeid;
        private string _name;
        private string _grouptypename;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int GroupID
        {
            get { return _groupid; }
            set { _groupid = value; RaisePropertyChanged("GroupID"); }
        }
        public int GroupTypeID
        {
            get { return _grouptypeid; }
            set { _grouptypeid = value; RaisePropertyChanged("GroupTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string GroupTypeName
        {
            get { return _grouptypename; }
            set { _grouptypename = value; RaisePropertyChanged("GroupTypeName"); }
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
        private string _groupname;
        private int _entityid;
        private string _entityname;
        private bool? _include;
        private bool? _exclude;

        #region Properties
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public bool? Include
        {
            get { return _include; }
            set
            {
                _include = value;
                if (_include != null) _exclude = !_include;
                RaisePropertyChanged("Include");
                RaisePropertyChanged("Exclude");
            }
        }
        public bool? Exclude
        {
            get { return _exclude; }
            set
            {
                _exclude = value;
                if (_exclude != null) _include = !_exclude;
                RaisePropertyChanged("Exclude");
                RaisePropertyChanged("Include");
            }
        }
        #endregion

        #region Validation Unique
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
                return GroupName.ToString() + "*" + EntityID.ToString();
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

    #region cmCrudEntityGroup
    public class cmCrudEntityGroup: cmEntityGroup
    {
        public Edl256.FullObservableCollection<dgEntityGroup> Groups = new Edl256.FullObservableCollection<dgEntityGroup>();
        public Edl256.FullObservableCollection<dgEntityGroup> Entities = new Edl256.FullObservableCollection<dgEntityGroup>();
        public Edl256.FullObservableCollection<dgEntityGroup> Detail = new Edl256.FullObservableCollection<dgEntityGroup>();

        public cmCrudEntityGroup()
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
        public virtual void SetDetail()
        {
            Detail.Clear();
            Detail.AddRange(Groups.Where(x => x.Include != null));
            Detail.AddRange(Entities.Where(x => x.Include != null));
        }
        #endregion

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
