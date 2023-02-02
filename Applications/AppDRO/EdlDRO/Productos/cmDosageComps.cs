using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmDosageComp
    public class cmDosageComp : Edl256.cmCRUD
    {
        #region Fields
        private int _dosagecompid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        #endregion

        #region Properties
        [Edl256.Help(HelpText = "PrimaryKey")]
        public int DosageCompID
        {
            get { return _dosagecompid; }
            set { _dosagecompid = value; RaisePropertyChanged("DosageCompID");}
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
        #endregion
    }
    #endregion

    #region dgDosageForm
    public class dgDosageForm : Edl256.dgRow
    {
        private int _dosageid;
        private string _dosagename;

        #region Properties
        public int DosageID
        {
            get { return _dosageid; }
            set
            {
                _dosageid = value; RaisePropertyChanged("DosageID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string DosageName
        {
            get { return _dosagename; }
            set { _dosagename = value; RaisePropertyChanged("DosageName"); }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DosageID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmCrudDosageComp
    public class cmCrudDosageComp : cmDosageComp
    {
        public Edl256.FullObservableCollection<EdlDRO.dgDosageForm> DosageForms = new Edl256.FullObservableCollection<EdlDRO.dgDosageForm>();

        #region ResetList
        public override void ResetList()
        {
            if (DosageForms != null) DosageForms.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgDosageForm":
                    DosageForms.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion
    }
    #endregion
}
