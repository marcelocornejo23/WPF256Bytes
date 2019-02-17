using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enSupplierGroup
    public class enSupplierGroup
    {
        public int SuppGroupID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmSupplierGroup
    public class cmSupplierGroup : Edl256.cmCRUD
    {
        private int _suppgroupid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int SuppGroupID
        {
            get { return _suppgroupid; }
            set { _suppgroupid = value; RaisePropertyChanged("SuppGroupID"); }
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

    #region cmCrudSupplierGroup
    public class cmCrudSupplierGroup : cmSupplierGroup
    {
        public Edl256.FullObservableCollection<EdlERP.Acreedores.dgInvType> InvTypes = new Edl256.FullObservableCollection<EdlERP.Acreedores.dgInvType>();
        public Edl256.FullObservableCollection<EdlERP.dgSupplierType> SupplierTypes = new Edl256.FullObservableCollection<EdlERP.dgSupplierType>();
        public Edl256.FullObservableCollection<EdlERP.dgPaymentType> PaymentTypes = new Edl256.FullObservableCollection<EdlERP.dgPaymentType>();
        public Edl256.FullObservableCollection<EdlERP.dgProvince> Provinces = new Edl256.FullObservableCollection<EdlERP.dgProvince>();
        public Edl256.FullObservableCollection<EdlERP.dgCities> Cities = new Edl256.FullObservableCollection<EdlERP.dgCities>();
        public Edl256.FullObservableCollection<EdlERP.dgAmountGroup> AmountGroups = new Edl256.FullObservableCollection<EdlERP.dgAmountGroup>();
        public Edl256.FullObservableCollection<Edl256.dgGroupLevelUser> GroupLevelUsers = new Edl256.FullObservableCollection<Edl256.dgGroupLevelUser>();

        #region ResetList
        public override void ResetList()
        {
            if (InvTypes != null) InvTypes.Clear();
            if (SupplierTypes != null) SupplierTypes.Clear();
            if (PaymentTypes != null) PaymentTypes.Clear();
            if (Provinces != null) Provinces.Clear();
            if (Cities != null) Cities.Clear();
            if (AmountGroups != null) AmountGroups.Clear();
            if (GroupLevelUsers != null) GroupLevelUsers.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(InvTypes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    InvTypes.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(SupplierTypes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    SupplierTypes.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(PaymentTypes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    PaymentTypes.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(Provinces.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Provinces.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(Cities.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Cities.RemoveAt(j);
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
