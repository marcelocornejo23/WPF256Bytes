using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Compras
{
    public class daDevOrderTypes : Bdl256.bdINPC
    {
        public daDevOrderTypes()
        {
            spGetList = "[pur].[uspGetDevOrderTypes]";
            spGetData = "[pur].[uspGetCrudDevOrderTypes]";
            spAddData = "[pur].[uspAddCrudDevOrderTypes]";
            spUpdData = "[pur].[uspUpdCrudDevOrderTypes]";
            spDelData = "[pur].[uspDelCrudDevOrderTypes]";
        }
    }
}

