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
            spGetList = "[pur].[uspGetFacTypesEntCommercials]";
        }
    }
    #endregion

    #region FacTypesEntPayTypeDaysExp
    public class daFacTypesEntPayTypeDaysExp : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayTypeDaysExp()
        {
            spGetList = "[pur].[uspGetFacTypesEntPayTypeDaysExp]";
        }
    }
    #endregion

    #region FacTypesEntPayType
    public class daFacTypesEntPayType : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayType()
        {
            spGetList = "[pur].[uspGetFacTypesEntPayType]";
        }
    }
    #endregion

    #region FacTypesEntPayMeth
    public class daFacTypesEntPayMeth : Bdl256.bdGetCollection
    {
        public daFacTypesEntPayMeth()
        {
            spGetList = "[pur].[uspGetFacTypesEntPayMeth]";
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