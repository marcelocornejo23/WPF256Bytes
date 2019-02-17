using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daEventGroups : Bdl256.bdINPC
    {
        public daEventGroups()
        {
            spGetList = "[snt].[uspGetEventGroups]";
            spGetData = "[snt].[uspGetCrudEventGroups]";
            spAddData = "[snt].[uspAddCrudEventGroups]";
            spUpdData = "[snt].[uspUpdCrudEventGroups]";
            spDelData = "[snt].[uspDelCrudEventGroups]";
            spActData = "";
        }
    }
}

