using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daIngBrutosTypes : Bdl256.bdINPC
    {
        public daIngBrutosTypes()
        {
            spGetList = "[acc].[uspGetIngBrutosTypes]";
            spGetData = "[acc].[uspGetCrudIngBrutosTypes]";
            spAddData = "[acc].[uspAddCrudIngBrutosTypes]";
            spUpdData = "[acc].[uspUpdCrudIngBrutosTypes]";
            spDelData = "[acc].[uspDelCrudIngBrutosTypes]";
        }
    }
}

