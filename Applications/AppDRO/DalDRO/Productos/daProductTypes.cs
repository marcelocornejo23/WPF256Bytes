using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daProductTypes : Bdl256.bdINPC
    {
        public daProductTypes()
        {
            spGetList = "[pro].[uspGetProductTypes]";
            spGetData = "[pro].[uspGetCrudProductTypes]";
            spAddData = "[pro].[uspAddCrudProductTypes]";
            spUpdData = "[pro].[uspUpdCrudProductTypes]";
            spActData = "[pro].[uspActCrudProductTypes]";
            spDelData = "[pro].[uspDelCrudProductTypes]";
        }
    }
}

