using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daCurrencies : Bdl256.bdINPC
    {
        public daCurrencies()
        {
            spGetList = "[fin].[uspGetCurrencies]";
            spGetData = "[fin].[uspGetCrudCurrencies]";
            spAddData = "[fin].[uspAddCrudCurrencies]";
            spUpdData = "[fin].[uspUpdCrudCurrencies]";
            spDelData = "[fin].[uspDelCrudCurrencies]";
        }
    }
}

