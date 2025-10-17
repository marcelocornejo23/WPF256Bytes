using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    #region enLaboratory
    public class enLaboratory
    {
        public int LaboratoryID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int SuppPayID { get; set; }
    }
    #endregion

    #region cmLaboratory
    public class cmLaboratory : Edl256.cmCRUD
    {
        private int _laboratoryid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int  _supplierid;
        private string _suppliername;
        private int _suppinvid;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _disc3;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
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
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }
        public int SuppInvID
        {
            get { return _suppinvid; }
            set { _suppinvid = value; RaisePropertyChanged("SuppInvID"); }
        }

        private int _daysupdcosttroq;
        public int DaysUpdCostTroq
        {
            get { return _daysupdcosttroq; }
            set { _daysupdcosttroq = value; RaisePropertyChanged("DaysUpdCostTroq"); }
        }
        private int _daysupdcosthosp;
        public int DaysUpdCostHosp
        {
            get { return _daysupdcosthosp; }
            set { _daysupdcosthosp = value; RaisePropertyChanged("DaysUpdCostHosp"); }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value; RaisePropertyChanged("Disc1");
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value; RaisePropertyChanged("Disc2");
            }
        }
        public decimal Disc3
        {
            get { return _disc3; }
            set
            {
                _disc3 = value; RaisePropertyChanged("Disc3");
            }
        }
    }
    #endregion

    #region cmCrudLaboratory
    public class cmCrudLaboratory: cmLaboratory
    {
        public Edl256.FullObservableCollection<EdlDRO.dgPLabPriceList> PriceList = new Edl256.FullObservableCollection<EdlDRO.dgPLabPriceList>();

        #region ResetList
        public override void ResetList()
        {
            if (PriceList != null) PriceList.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(PriceList.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    PriceList.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion
    }
    #endregion

    #region dgLaboratory
    public class dgLaboratory : Edl256.dgRowCrud
    {
        private int _laboratoryid;
        private string _laboratoryname;
        private bool _include;
        private bool _exclude;

        #region Properties
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public bool Include
        {
            get { return _include; }
            set { _include = value; RaisePropertyChanged("Include"); }
        }
        public bool Exclude
        {
            get { return _exclude; }
            set { _exclude = value; RaisePropertyChanged("Exclude"); }
        }
        #endregion

        #region Validation Unique
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set
            {
                _laboratoryid = value;
                RaisePropertyChanged("LaboratoryID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return LaboratoryID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "LaboratoryID":
                    if (LaboratoryID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL LABORATORIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
