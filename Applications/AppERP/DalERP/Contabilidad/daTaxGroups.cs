using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daTaxGroups : Bdl256.bdINPC
    {
        public daTaxGroups()
        {
            spGetList = "[acc].[uspGetTaxGroups]";
            spGetData = "[acc].[uspGetCrudTaxGroups]";
            spAddData = "[acc].[uspAddCrudTaxGroups]";
            spUpdData = "[acc].[uspUpdCrudTaxGroups]";
            spDelData = "[acc].[uspDelCrudTaxGroups]";
        }
    }
}

