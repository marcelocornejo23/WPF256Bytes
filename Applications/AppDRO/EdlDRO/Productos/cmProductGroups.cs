using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region enProductGroup
    public class enProductGroup
    {
        public int ProdGroupID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmProductGroup
    public class cmProductGroup : Edl256.cmCRUD
    {
        private int _prodgroupid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ProdGroupID
        {
            get { return _prodgroupid; }
            set { _prodgroupid = value; RaisePropertyChanged("ProdGroupID"); }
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

    #region cmCrudProductGroup
    public class cmCrudProductGroup : cmProductGroup
    {
        public Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgLaboratory> Laboratories = new Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgLaboratory>();
        public Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgDrug> Drugs = new Edl256.FullObservableCollection<EdlDRO.AlfaBeta.dgDrug>();
        public Edl256.FullObservableCollection<EdlDRO.dgProductType> ProductTypes = new Edl256.FullObservableCollection<EdlDRO.dgProductType>();
        public Edl256.FullObservableCollection<EdlDRO.dgConservationTemp> ConservationTemps = new Edl256.FullObservableCollection<EdlDRO.dgConservationTemp>();
        public Edl256.FullObservableCollection<EdlERP.dgAmountGroup> AmountGroups = new Edl256.FullObservableCollection<EdlERP.dgAmountGroup>();
        public Edl256.FullObservableCollection<Edl256.dgGroupLevelUser> GroupLevelUsers = new Edl256.FullObservableCollection<Edl256.dgGroupLevelUser>();

        #region ResetList
        public override void ResetList()
        {
            if (Laboratories != null) Laboratories.Clear();
            if (Drugs != null) Drugs.Clear();
            if (ProductTypes != null) ProductTypes.Clear();
            if (ConservationTemps != null) ConservationTemps.Clear();
            if (AmountGroups != null) AmountGroups.Clear();
            if (GroupLevelUsers != null) GroupLevelUsers.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(Laboratories.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Laboratories.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(Drugs.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Drugs.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(ProductTypes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    ProductTypes.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(ConservationTemps.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    ConservationTemps.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(AmountGroups.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    AmountGroups.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(GroupLevelUsers.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    GroupLevelUsers.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion
    }
    #endregion
}
