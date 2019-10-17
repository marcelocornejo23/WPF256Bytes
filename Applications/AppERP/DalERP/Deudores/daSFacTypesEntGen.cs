using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Deudores
{
    #region FacTypesEntCommercials
    public class daFacTypesEntCommercials : Bdl256.bdGetCollection
    {
        public daFacTypesEntCommercials()
        {
            spGetList = "[sal].[uspGetFacTypesEntCommercials]";
        }
    }
    #endregion

    #region FacTypesEntPayTypeDaysExp
    public class daFacTypesEntPayTypeDaysExp : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayTypeDaysExp()
        {
            spGetList = "[sal].[uspGetFacTypesEntPayTypeDaysExp]";
        }
    }
    #endregion

    #region FacTypesEntPayType
    public class daFacTypesEntPayType : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayType()
        {
            spGetList = "[sal].[uspGetFacTypesEntPayType]";
        }
    }
    #endregion

    #region FacTypesEntPayMeth
    public class daFacTypesEntPayMeth : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayMeth()
        {
            spGetList = "[sal].[uspGetFacTypesEntPayMeth]";
        }
    }
    #endregion

    #region FacTypesEntDaysExp
    public class daFacTypesEntDaysExp : Bdl256.bdGetCollection
    {
        public daFacTypesEntDaysExp()
        {
            spGetList = "[sal].[uspGetFacTypesEntDaysExp]";
        }
    }
    #endregion

    #region FacTypesEntFDiscount
    public class daFacTypesEntFDiscount : Bdl256.bdGetCollection
    {
        public daFacTypesEntFDiscount()
        {
            spGetList = "[sal].[uspGetFacTypesEntFDiscount]";
        }
    }
    #endregion

    #region FacTypesEntCommissions
    public class daFacTypesEntCommissions : Bdl256.bdGetCollection
    {
        public daFacTypesEntCommissions()
        {
            spGetList = "[sal].[uspGetFacTypesEntCommissions" +
                "]";
        }
    }
    #endregion

    #region FacTypesEntAccounting
    public class daFacTypesEntAccounting : Bdl256.bdGetCollection
    {
        public daFacTypesEntAccounting()
        {
            spGetList = "[sal].[uspGetFacTypesEntAccounting]";
        }
    }
    #endregion
}