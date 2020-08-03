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
            spGetList = "[sal].[uspGetFacTypesEntPayTypeMethDays]";
        }
    }
    #endregion

    #region FacTypesEntPayTypeDays
    public class daFacTypesEntPayTypeDays : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayTypeDays()
        {
            spGetList = "[sal].[uspGetFacTypesEntPayTypeDays]";
        }
    }
    #endregion

    #region FacTypesEntPayTypes
    public class daFacTypesEntPayTypes : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayTypes()
        {
            spGetList = "[sal].[uspGetFacTypesEntPayTypes]";
        }
    }
    #endregion

    #region FacTypesEntPayMeths
    public class daFacTypesEntPayMeths : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayMeths()
        {
            spGetList = "[sal].[uspGetFacTypesEntPayMeths]";
        }
    }
    #endregion

    #region FacTypesEntDaysDue
    public class daFacTypesEntDaysDue : Bdl256.bdGetCollection
    {
        public daFacTypesEntDaysDue()
        {
            spGetList = "[sal].[uspGetFacTypesEntDaysDue]";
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
            spGetList = "[sal].[uspGetFacTypesEntCommissions]";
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