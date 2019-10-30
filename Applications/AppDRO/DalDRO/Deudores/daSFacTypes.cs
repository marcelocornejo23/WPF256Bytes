using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Deudores
{
    public class daFacTypes : Bdl256.bdINPC
    {
        public daFacTypes()
        {
            spGetList = "[sal].[uspGetFacTypes]";
            spGetData = "[sal].[uspGetCrudFacTypes]";
            spAddData = "[sal].[uspAddCrudFacTypes]";
            spUpdData = "[sal].[uspUpdCrudFacTypes]";
            spActData = "[sal].[uspActCrudFacTypes]";
            spDelData = "[sal].[uspDelCrudFacTypes]";
        }
    }

    public class daFacTypesMod : Bdl256.bdENPC
    {
        public daFacTypesMod()
        {
            spGetList = "[sal].[uspGetFacTypesMod]";
        }
    }
    public class daFacTypesEnt : Bdl256.bdENPC
    {
        public daFacTypesEnt()
        {
            spGetList = "[sal].[uspGetFacTypesEnt]";
        }
    }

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
}

