using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enDosageForm
    {
        public int DosageID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }

    public class cmDosageForm : Edl256.cmCRUD
    {
        private int _dosageid;
        private string _name;
        private string _unitname;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int DosageID
        {
            get { return _dosageid; }
            set { _dosageid = value; RaisePropertyChanged("DosageID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string UnitName
        {
            get { return _unitname; }
            set { _unitname = value; RaisePropertyChanged("UnitName"); }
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
    }

    #region cmCrudDosageComp
    public class cmCrudDosageForm : cmDosageForm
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
