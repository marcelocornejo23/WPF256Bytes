using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daServiceTypes : Bdl256.bdINPC
    {
        public daServiceTypes()
        {
            spGetList = "[log].[uspGetServiceTypes]";
            spGetData = "[log].[uspGetCrudServiceTypes]";
            spAddData = "[log].[uspAddCrudServiceTypes]";
            spUpdData = "[log].[uspUpdCrudServiceTypes]";
            spDelData = "[log].[uspDelCrudServiceTypes]";
            spActData = "[log].[uspActCrudServiceTypes]";
        }
    }
}

