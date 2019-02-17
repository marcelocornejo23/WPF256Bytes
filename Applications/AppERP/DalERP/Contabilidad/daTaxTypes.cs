using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daTaxTypes : Bdl256.bdINPC
    {
        public daTaxTypes()
        {
            spGetList = "[acc].[uspGetTaxTypes]";
            spGetData = "[acc].[uspGetCrudTaxTypes]";
            spAddData = "[acc].[uspAddCrudTaxTypes]";
            spUpdData = "[acc].[uspUpdCrudTaxTypes]";
            spDelData = "[acc].[uspDelCrudTaxTypes]";
        }
    }
}

