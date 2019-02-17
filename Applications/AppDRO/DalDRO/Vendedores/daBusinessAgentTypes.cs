using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daBusinessAgentTypes : Bdl256.bdINPC
    {
        public daBusinessAgentTypes()
        {
            spGetList = "[sal].[uspGetBusinessAgentTypes]";
            spGetData = "[sal].[uspGetCrudBusinessAgentTypes]";
            spAddData = "[sal].[uspAddCrudBusinessAgentTypes]";
            spUpdData = "[sal].[uspUpdCrudBusinessAgentTypes]";
            spDelData = "[sal].[uspDelCrudBusinessAgentTypes]";
        }
    }
}

