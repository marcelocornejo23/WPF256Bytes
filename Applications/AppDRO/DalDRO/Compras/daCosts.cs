using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO
{
    public class daCosts : Bdl256.bdINPC
    {
        public daCosts()
        {
            spGetList = "[pur].[uspGetCosts]";
            spGetData = "[pur].[uspGetCrudCosts]";
            spAddData = "[pur].[uspAddCrudCosts]";
            spUpdData = "[pur].[uspUpdCrudCosts]";
            spDelData = "[pur].[uspDelCrudCosts]";
        }
    }
}
