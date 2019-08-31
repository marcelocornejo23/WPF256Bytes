using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region cmCrudSupplierGroup
    public class cmCrudSupplierGroup : cmEntityGroup
    {
        public Edl256.FullObservableCollection<EdlERP.Acreedores.dgInvType> InvTypes = new Edl256.FullObservableCollection<EdlERP.Acreedores.dgInvType>();
        public Edl256.FullObservableCollection<EdlERP.dgSupplierType> SupplierTypes = new Edl256.FullObservableCollection<EdlERP.dgSupplierType>();
        public Edl256.FullObservableCollection<EdlERP.dgPaymentType> PaymentTypes = new Edl256.FullObservableCollection<EdlERP.dgPaymentType>();
        public Edl256.FullObservableCollection<EdlERP.dgProvince> Provinces = new Edl256.FullObservableCollection<EdlERP.dgProvince>();
        public Edl256.FullObservableCollection<EdlERP.dgCities> Cities = new Edl256.FullObservableCollection<EdlERP.dgCities>();
        public Edl256.FullObservableCollection<EdlERP.dgAmountGroup> AmountGroups = new Edl256.FullObservableCollection<EdlERP.dgAmountGroup>();

        #region ResetList
        public override void ResetList()
        {
            if (InvTypes != null) InvTypes.Clear();
            if (SupplierTypes != null) SupplierTypes.Clear();
            if (PaymentTypes != null) PaymentTypes.Clear();
            if (Provinces != null) Provinces.Clear();
            if (Cities != null) Cities.Clear();
            if (AmountGroups != null) AmountGroups.Clear();
        }
        #endregion
    }
    #endregion
}
