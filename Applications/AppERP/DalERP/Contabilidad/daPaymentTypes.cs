using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daPaymentTypes : Bdl256.bdINPC
    {
        public daPaymentTypes()
        {
            spGetList = "[acc].[uspGetPaymentTypes]";
            spGetData = "[acc].[uspGetCrudPaymentTypes]";
            spAddData = "[acc].[uspAddCrudPaymentTypes]";
            spUpdData = "[acc].[uspUpdCrudPaymentTypes]";
            spDelData = "[acc].[uspDelCrudPaymentTypes]";
        }
    }
}

