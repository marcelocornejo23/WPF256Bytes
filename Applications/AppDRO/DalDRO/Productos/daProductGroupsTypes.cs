using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daProductGroupsTypes : Bdl256.bdINPC
    {
        public daProductGroupsTypes()
        {
            spGetList = "[pro].[uspGetProductGroupsTypes]";
            spGetData = "[pro].[uspGetCrudProductGroupsTypes]";
            spAddData = "[pro].[uspAddCrudProductGroupsTypes]";
            spUpdData = "[pro].[uspUpdCrudProductGroupsTypes]";
            spDelData = "[pro].[uspDelCrudProductGroupsTypes]";
            spActData = "[pro].[uspActCrudProductGroupsTypes]";
        }
    }
}
