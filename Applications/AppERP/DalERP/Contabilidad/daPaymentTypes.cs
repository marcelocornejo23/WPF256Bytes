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

    #region daPaymentTypesCust
    public class daPaymentTypesCust : Bdl256.bdGetCollection
    {
        public daPaymentTypesCust()
        {
            spGetList = "[acc].[uspGetPaymentTypesCust]";
        }
    }
    #endregion

    #region daPaymentTypesSupp
    public class daPaymentTypesSupp : Bdl256.bdGetCollection
    {
        public daPaymentTypesSupp()
        {
            spGetList = "[acc].[uspGetPaymentTypesSupp]";
        }
    }
    #endregion
}

