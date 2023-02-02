using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmDosageComp
    public class cmDosageComp : Edl256.cmBaseINPC
    {
        #region Fields
        private int _dosagecompid;
        private string _name;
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
        #endregion
    }
    #endregion

    #region dgDosageForm
    public class dgDosageForm : Edl256.dgRow
    {
        private int _dosageid;
        private string _dosageformname;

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
        public string DosageFormName
        {
            get { return _dosageformname; }
            set { _dosageformname = value; RaisePropertyChanged("DosageFormName"); }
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
