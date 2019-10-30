using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Acreedores
{
    public class daFacTypes : Bdl256.bdINPC
    {
        public daFacTypes()
        {
            spGetList = "[pur].[uspGetFacTypes]";
            spGetData = "[pur].[uspGetCrudFacTypes]";
            spAddData = "[pur].[uspAddCrudFacTypes]";
            spUpdData = "[pur].[uspUpdCrudFacTypes]";
            spActData = "[pur].[uspActCrudFacTypes]";
            spDelData = "[pur].[uspDelCrudFacTypes]";
        }
    }

    public class daFacCommercials : Bdl256.bdINPC
    {
        public daFacCommercials()
        {
            spGetData = "[pur].[uspGetCrudFacCommercials]";
            spUpdData = "[pur].[uspUpdCrudFacCommercials]";
        }
    }
    public class daFacAccounting : Bdl256.bdINPC
    {
        public daFacAccounting()
        {
            spGetData = "[pur].[uspGetCrudFacAccounting]";
            spUpdData = "[pur].[uspUpdCrudFacAccounting]";
        }
    }

    public class daFacTypesMod : Bdl256.bdENPC
    {
        public daFacTypesMod()
        {
            spGetList = "[pur].[uspGetFacTypesMod]";
        }
    }
    public class daFacTypesEnt : Bdl256.bdENPC
    {
        public daFacTypesEnt()
        {
            spGetList = "[pur].[uspGetFacTypesEnt]";
        }
    }
}


