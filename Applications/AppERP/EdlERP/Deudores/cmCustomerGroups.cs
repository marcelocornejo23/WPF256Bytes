using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region cmCrudCustomerGroup
    public class cmCrudCustomerGroup: cmEntityGroup
    {
        public Edl256.FullObservableCollection<EdlERP.Deudores.dgInvType> InvTypes= new Edl256.FullObservableCollection<EdlERP.Deudores.dgInvType>();
        public Edl256.FullObservableCollection<EdlERP.dgCustomerType> CustomerTypes = new Edl256.FullObservableCollection<EdlERP.dgCustomerType>();
        public Edl256.FullObservableCollection<EdlERP.dgPaymentType> PaymentTypes = new Edl256.FullObservableCollection<EdlERP.dgPaymentType>();
        public Edl256.FullObservableCollection<EdlERP.dgProvince> Provinces = new Edl256.FullObservableCollection<EdlERP.dgProvince>();
        public Edl256.FullObservableCollection<EdlERP.dgCities> Cities = new Edl256.FullObservableCollection<EdlERP.dgCities>();
        public Edl256.FullObservableCollection<EdlERP.dgAmountGroup> AmountGroups = new Edl256.FullObservableCollection<EdlERP.dgAmountGroup>();

        #region ResetList
        public override void ResetList()
        {
            if (InvTypes != null) InvTypes.Clear();
            if (CustomerTypes != null) CustomerTypes.Clear();
            if (PaymentTypes != null) PaymentTypes.Clear();
            if (Provinces != null) Provinces.Clear();
            if (Cities != null) Cities.Clear();
            if (AmountGroups != null) AmountGroups.Clear();
        }
        #endregion
    }
    #endregion
}
