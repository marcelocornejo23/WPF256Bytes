using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daIncludeTypes : Bdl256.bdINPC
    {
        public daIncludeTypes()
        {
            spGetList = "[snt].[uspGetIncludeTypes]";
            spGetData = "[snt].[uspGetCrudIncludeTypes]";
            spAddData = "[snt].[uspAddCrudIncludeTypes]";
            spUpdData = "[snt].[uspUpdCrudIncludeTypes]";
            spDelData = "[snt].[uspDelCrudIncludeTypes]";
            spActData = "";
        }
    }
}

