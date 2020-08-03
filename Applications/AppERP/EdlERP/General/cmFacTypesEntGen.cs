using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enFacTypesEntCommercials
    public class enFacTypesEntCommercials: Edl256.enCollectionItems
    {
        public string PayTypeName { get; set; }
        public string PayMethName { get; set; }
        public int DaysDue { get; set; }
        public bool FDiscount { get; set; }
    }
    #endregion

    #region enFacTypesEntCommissions
    public class enFacTypesEntCommissions : Edl256.enCollectionItems
    {

    }
    #endregion

    #region enFacTypesEntAccounting
    public class enFacTypesEntAccounting : Edl256.enCollectionItems
    {
        public string AccAcrID { get; set; }
        public string AccAcrName { get; set; }
        public string AccDeuID { get; set; }
        public string AccDeuName { get; set; }
    }
    #endregion
}
