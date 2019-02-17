using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daShipTypes : Bdl256.bdINPC
    {
        public daShipTypes()
        {
            spGetList = "[log].[uspGetShipTypes]";
            spGetData = "[log].[uspGetCrudShipTypes]";
            spAddData = "[log].[uspAddCrudShipTypes]";
            spUpdData = "[log].[uspUpdCrudShipTypes]";
            spDelData = "[log].[uspDelCrudShipTypes]";
        }
    }
}

