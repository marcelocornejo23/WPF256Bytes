using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daSchedules : Bdl256.bdINPC
    {
        public daSchedules()
        {
            spGetList = "[log].[uspGetSchedules]";
            spGetData = "[log].[uspGetCrudSchedules]";
            spAddData = "[log].[uspAddCrudSchedules]";
            spUpdData = "[log].[uspUpdCrudSchedules]";
            spDelData = "[log].[uspDelCrudSchedules]";
            spActData = "[log].[uspActCrudSchedules]";
        }
    }
}

