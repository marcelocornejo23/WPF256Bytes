using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enPLabPriceList
    public class enPLabPriceList
    {
        public int LListID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool ProcFile { get; set; }
        public int LaboratoryID { get; set; }
        public string LaboratoryName { get; set; }
        public int LTypeID { get; set; }
        public string LTypeName { get; set; }
        public int PListID { get; set; }
        public string PListName { get; set; }
        public string Formula { get; set; }
        public string LListNote { get; set; }
    }
    #endregion

    #region dgPLabPriceList
    public class dgPLabPriceList : Edl256.dgRowCrud
    {
        private int _llistid;
        private string _name;
        private string _ltypename;
        private bool _active;

        #region Validation Unique
        public int LListID
        {
            get { return _llistid; }
            set
            {
                _llistid = value;
                RaisePropertyChanged("LListID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return LListID.ToString();
            }
        }
        #endregion

        #region Properties
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string LTypeName
        {
            get { return _ltypename; }
            set { _ltypename = value; RaisePropertyChanged("LTypeName"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        #endregion
    }
    #endregion

    #region dgPLabPriceListCol
    public class dgPLabPriceListCol : Edl256.dgRowCrud
    {
        private int _colid;
        private string _name;
        private string _descrip;
        private int _colnro;
        private int _colord;
        private string _labname;
        private string _note;
        public int ColID
        {
            get { return _colid; }
            set { _colid = value; RaisePropertyChanged("ColID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string Descrip
        {
            get { return _descrip; }
            set { _descrip = value; RaisePropertyChanged("Descrip");
                RaisePropertyChanged("ColSort");
            }
        }
        public string LabName
        {
            get { return _labname; }
            set { _labname = value; RaisePropertyChanged("LabName"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public int ColNro
        {
            get { return _colnro; }
            set
            {
                _colnro = value;
                RowInvalid = ColNro == 0 ? true : false;
                RaisePropertyChanged("ColNro");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int ColOrd
        {
            get { return _colord; }
            set { _colord = value; RaisePropertyChanged("ColOrd");
                RaisePropertyChanged("ColSort");
            }
        }

        public string ColSort
        {
            get { return Edl256.Helper.StrZero(_colord, 3) + _descrip; }
        }

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ColNro.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmPLabPriceList
    public class cmPLabPriceList : Edl256.cmCRUD
    {
        private int _llistid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private bool? _procfile;
        private int _laboratoryid;
        private string _laboratoryname;
        private int _ltypeid;
        private string _ltypename;
        private int _plistid;
        private string _plistname;
        private string _formula;
        private string _note;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int LListID
        {
            get { return _llistid; }
            set { _llistid = value; RaisePropertyChanged("LListID"); }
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
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
        public bool? ProcFile
        {
            get { return _procfile; }
            set { _procfile = value; RaisePropertyChanged("ProcFile"); }
        }
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public int LTypeID
        {
            get { return _ltypeid; }
            set { _ltypeid = value; RaisePropertyChanged("LTypeID"); }
        }
        public string LTypeName
        {
            get { return _ltypename; }
            set { _ltypename = value; RaisePropertyChanged("LTypeName"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        public string PListName
        {
            get { return _plistname; }
            set { _plistname = value; RaisePropertyChanged("PListName"); }
        }
        public string Formula
        {
            get { return _formula; }
            set { _formula = value; RaisePropertyChanged("Formula"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
    }
    #endregion

    #region cmCrudPLabPriceList
    public class cmCrudPLabPriceList : cmPLabPriceList
    {
        public Edl256.FullObservableCollection<dgPLabPriceListCol> Cols = new Edl256.FullObservableCollection<dgPLabPriceListCol>();
        public cmCrudPLabPriceList()
        {
            Cols.CollectionChanged += Cols_CollectionChanged;
        }

        #region Cols_CollectionChanged
        private void Cols_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
 
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Cols != null) Cols.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(Cols.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Cols.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion
    }
    #endregion

    #region enPLabPriceListCol
    public class enPLabPriceListCol
    {
        public int ColID;
        public string Name;
        public string Descrip;
        public int ColWid;
        public int ColOrd;
        public int ColNro;
        public string LabName;
        public string Note;
    }
    public class enPLabPriceListLab: enPLabPriceList
    {
        public List<enPLabPriceListCol> Cols = new List<enPLabPriceListCol>();
    }
    #endregion

    #region cmPLabListType
    public class cmPLabListType : Edl256.cmCRUD
    {
        private int _ltypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int LTypeID
        {
            get { return _ltypeid; }
            set { _ltypeid = value; RaisePropertyChanged("LTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
    #endregion
}
