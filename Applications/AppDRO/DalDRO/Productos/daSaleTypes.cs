using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daSaleTypes : Bdl256.bdINPC
    {
        public daSaleTypes()
        {
            spGetList = "[pro].[uspGetSaleTypes]";
            spGetData = "[pro].[uspGetCrudSaleTypes]";
            spAddData = "[pro].[uspAddCrudSaleTypes]";
            spUpdData = "[pro].[uspUpdCrudSaleTypes]";
            spDelData = "[pro].[uspDelCrudSaleTypes]";
        }
    }
}

