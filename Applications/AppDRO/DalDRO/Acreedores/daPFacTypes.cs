using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Acreedores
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

