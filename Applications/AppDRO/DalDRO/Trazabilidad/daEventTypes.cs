using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daEventTypes : Bdl256.bdINPC
    {
        public daEventTypes()
        {
            spGetList = "[snt].[uspGetEventTypes]";
            spGetData = "[snt].[uspGetCrudEventTypes]";
            spAddData = "[snt].[uspAddCrudEventTypes]";
            spUpdData = "[snt].[uspUpdCrudEventTypes]";
            spDelData = "[snt].[uspDelCrudEventTypes]";
            spActData = "";
        }
    }
}

