using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daAgentTypes : Bdl256.bdINPC
    {
        public daAgentTypes()
        {
            spGetList = "[snt].[uspGetAgentTypes]";
            spGetData = "[snt].[uspGetCrudAgentTypes]";
            spAddData = "[snt].[uspAddCrudAgentTypes]";
            spUpdData = "[snt].[uspUpdCrudAgentTypes]";
            spDelData = "[snt].[uspDelCrudAgentTypes]";
            spActData = "[snt].[uspDelCrudAgentTypes]";
        }
    }
}

