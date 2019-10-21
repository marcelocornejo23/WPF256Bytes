using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Acreedores
{
    #region FacTypesEntCommercials
    public class daFacTypesEntCommercials : Bdl256.bdGetCollection
    {
        public daFacTypesEntCommercials()
        {
            spGetList = "[pur].[uspGetFacTypesEntPayTypeMethDays]";
        }
    }
    #endregion

    #region FacTypesEntPayTypeDays
    public class daFacTypesEntPayTypeDays : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayTypeDays()
        {
            spGetList = "[pur].[uspGetFacTypesEntPayTypeDays]";
        }
    }
    #endregion

    #region FacTypesEntPayTypes
    public class daFacTypesEntPayTypes : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayTypes()
        {
            spGetList = "[pur].[uspGetFacTypesEntPayTypes]";
        }
    }
    #endregion

    #region FacTypesEntPayMeths
    public class daFacTypesEntPayMeths : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayMeths()
        {
            spGetList = "[pur].[uspGetFacTypesEntPayMeths]";
        }
    }
    #endregion

    #region FacTypesEntDaysExp
    public class daFacTypesEntDaysExp : Bdl256.bdGetCollection
    {
        public daFacTypesEntDaysExp()
        {
            spGetList = "[pur].[uspGetFacTypesEntDaysExp]";
        }
    }
    #endregion

    #region FacTypesEntFDiscount
    public class daFacTypesEntFDiscount : Bdl256.bdGetCollection
    {
        public daFacTypesEntFDiscount()
        {
            spGetList = "[pur].[uspGetFacTypesEntFDiscount]";
        }
    }
    #endregion

    #region FacTypesEntAccounting
    public class daFacTypesEntAccounting : Bdl256.bdGetCollection
    {
        public daFacTypesEntAccounting()
        {
            spGetList = "[pur].[uspGetFacTypesEntAccounting]";
        }
    }
    #endregion
}