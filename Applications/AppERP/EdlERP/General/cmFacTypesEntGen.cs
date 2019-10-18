using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enFacTypesEntGen: Edl256.cmBaseINPC
    {
        public string Name { get; set; }

        private int _itemsa;
        private int _itemsi;

        public int ItemsA
        {
            get { return _itemsa; }
            set
            {
                _itemsa = value;
                RaisePropertyChanged("ItemsA");
                RaisePropertyChanged("ItemsT");
            }
        }
        public int ItemsI
        {
            get { return _itemsi; }
            set
            {
                _itemsi = value;
                RaisePropertyChanged("ItemsI");
                RaisePropertyChanged("ItemsT");
            }
        }
        public int ItemsT
        {
            get { return _itemsa + ItemsI; }
        }
    }

    #region enFacTypesEntCommercials
    public class enFacTypesEntCommercials: enFacTypesEntGen
    {
        public string FilterID { get; set; }
        public string PayTypeName { get; set; }
        public string PayMethName { get; set; }
        public int DaysExp { get; set; }
        public bool FDiscount { get; set; }
    }
    #endregion

    #region enFacTypesEntPayTypeDaysExp
    public class enFacTypesEntPayTypeDaysExp : enFacTypesEntGen
    {
        public string FilterID { get; set; }
    }
    #endregion

    #region enFacTypesEntPayType
    public class enFacTypesEntPayType : enFacTypesEntGen
    {
        public int PayTypeID { get; set; }
    }
    #endregion

    #region enFacTypesEntPayMeth
    public class enFacTypesEntPayMeth : enFacTypesEntGen
    {
        public int PayMethID { get; set; }
    }
    #endregion

    #region enFacTypesEntDaysExp
    public class enFacTypesEntDaysExp : enFacTypesEntGen
    {
        public int DaysExp { get; set; }
    }
    #endregion

    #region enFacTypesEntFDiscount
    public class enFacTypesEntFDiscount : enFacTypesEntGen
    {
        public int FilterID { get; set; }
    }
    #endregion

    #region enFacTypesEntCommissions
    public class enFacTypesEntCommissions : enFacTypesEntGen
    {
        public int FilterID { get; set; }
    }
    #endregion

    #region enFacTypesEntAccounting
    public class enFacTypesEntAccounting : enFacTypesEntGen
    {
        public string FilterID { get; set; }
    }
    #endregion
}
