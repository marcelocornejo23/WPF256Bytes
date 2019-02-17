using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daCustomerTypes : Bdl256.bdINPC
    {
        public daCustomerTypes()
        {
            spGetList = "[sal].[uspGetCustomerTypes]";
            spGetData = "[sal].[uspGetCrudCustomerTypes]";
            spAddData = "[sal].[uspAddCrudCustomerTypes]";
            spUpdData = "[sal].[uspUpdCrudCustomerTypes]";
            spDelData = "[sal].[uspDelCrudCustomerTypes]";
        }
    }
}

