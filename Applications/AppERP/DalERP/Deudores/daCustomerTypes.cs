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
            spActData = "[sal].[uspActCrudCustomerTypes]";
        }
    }

    #region CustomerTypesCust
    public class daCustomerTypesCust : Bdl256.bdGetCollection
    {
        public daCustomerTypesCust()
        {
            spGetList = "[sal].[uspGetCustomerTypesCust]";
        }
    }
    #endregion
}

