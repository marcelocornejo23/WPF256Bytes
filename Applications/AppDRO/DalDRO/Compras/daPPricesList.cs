using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO
{
    public class daPPricesList : Bdl256.bdINPC
    {
        public daPPricesList()
        {
            spGetList = "[pur].[uspGetPricesList]";
            spGetData = "[pur].[uspGetCrudPricesList]";
            spAddData = "[pur].[uspAddCrudPricesList]";
            spUpdData = "[pur].[uspUpdCrudPricesList]";
            spDelData = "[pur].[uspDelCrudPricesList]";
        }
    }
}
