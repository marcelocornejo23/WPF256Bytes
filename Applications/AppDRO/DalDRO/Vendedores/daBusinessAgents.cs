using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daBusinessAgents : Bdl256.bdINPC
    {
        public daBusinessAgents()
        {
            spGetList = "[sal].[uspGetBusinessAgents]";
            spGetData = "[sal].[uspGetCrudBusinessAgents]";
            spAddData = "[sal].[uspAddCrudBusinessAgents]";
            spUpdData = "[sal].[uspUpdCrudBusinessAgents]";
            spDelData = "[sal].[uspDelCrudBusinessAgents]";
            spActData = "[sal].[uspActCrudBusinessAgents]";
        }
    }
}

