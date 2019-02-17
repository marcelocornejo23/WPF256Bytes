using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daBoxes : Bdl256.bdINPC
    {
        public daBoxes()
        {
            spGetList = "[log].[uspGetBoxes]";
            spGetData = "[log].[uspGetCrudBoxes]";
            spAddData = "[log].[uspAddCrudBoxes]";
            spUpdData = "[log].[uspUpdCrudBoxes]";
            spDelData = "[log].[uspDelCrudBoxes]";
            spActData = "[log].[uspActCrudBoxes]";
        }
    }
}

