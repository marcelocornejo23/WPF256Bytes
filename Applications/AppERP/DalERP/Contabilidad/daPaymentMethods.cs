using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daPaymentMethods : Bdl256.bdINPC
    {
        public daPaymentMethods()
        {
            spGetList = "[acc].[uspGetPaymentMethods]";
            spGetData = "[acc].[uspGetCrudPaymentMethods]";
            spAddData = "[acc].[uspAddCrudPaymentMethods]";
            spUpdData = "[acc].[uspUpdCrudPaymentMethods]";
            spDelData = "[acc].[uspDelCrudPaymentMethods]";
        }
    }
}

