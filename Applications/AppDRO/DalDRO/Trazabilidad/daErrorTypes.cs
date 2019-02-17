using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daErrorTypes : Bdl256.bdINPC
    {
        public daErrorTypes()
        {
            spGetList = "[snt].[uspGetErrorTypes]";
            spGetData = "[snt].[uspGetCrudErrorTypes]";
            spAddData = "[snt].[uspAddCrudErrorTypes]";
            spUpdData = "[snt].[uspUpdCrudErrorTypes]";
            spDelData = "[snt].[uspDelCrudErrorTypes]";
            spActData = "";
        }
    }
}

