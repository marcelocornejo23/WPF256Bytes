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

    #region AgentTypesCust
    public class daAgentTypesCust : Bdl256.bdGetCollection
    {
        public daAgentTypesCust()
        {
            spGetList = "[snt].[uspGetAgentTypesCust]";
        }
    }
    #endregion

    #region AgentTypesSupp
    public class daAgentTypesSupp : Bdl256.bdGetCollection
    {
        public daAgentTypesSupp()
        {
            spGetList = "[snt].[uspGetAgentTypesSupp]";
        }
    }
    #endregion
}

