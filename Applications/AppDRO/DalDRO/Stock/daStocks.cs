using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daStocks : Bdl256.bdINPC
    {
        public daStocks()
        {
            spGetList = "[sto].[uspGetStocks]";
            spGetData = "[sto].[uspGetCrudStocks]";
            spAddData = "[sto].[uspAddCrudStocks]";
            spUpdData = "[sto].[uspUpdCrudStocks]";
            spDelData = "[sto].[uspDelCrudStocks]";
            spActData = "[sto].[uspActCrudStocks]";
        }
    }
}

