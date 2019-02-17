using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daSaleTypes : Bdl256.bdINPC
    {
        public daSaleTypes()
        {
            spGetList = "[alf].[uspGetSaleTypes]";
            spGetData = "[alf].[uspGetCrudSaleTypes]";
            spAddData = "[alf].[uspAddCrudSaleTypes]";
            spUpdData = "[alf].[uspUpdCrudSaleTypes]";
            spDelData = "[alf].[uspDelCrudSaleTypes]";
        }
    }
}

