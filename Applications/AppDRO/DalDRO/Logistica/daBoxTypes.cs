using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daBoxTypes : Bdl256.bdINPC
    {
        public daBoxTypes()
        {
            spGetList = "[log].[uspGetBoxTypes]";
            spGetData = "[log].[uspGetCrudBoxTypes]";
            spAddData = "[log].[uspAddCrudBoxTypes]";
            spUpdData = "[log].[uspUpdCrudBoxTypes]";
            spDelData = "[log].[uspDelCrudBoxTypes]";
            spActData = "[log].[uspActCrudBoxTypes]";
        }
    }
}

