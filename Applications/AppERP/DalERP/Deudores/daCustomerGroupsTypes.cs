using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daCustomerGroupsTypes : Bdl256.bdINPC
    {
        public daCustomerGroupsTypes()
        {
            spGetList = "[sal].[uspGetCustomerGroupsTypes]";
            spGetData = "[sal].[uspGetCrudCustomerGroupsTypes]";
            spAddData = "[sal].[uspAddCrudCustomerGroupsTypes]";
            spUpdData = "[sal].[uspUpdCrudCustomerGroupsTypes]";
            spDelData = "[sal].[uspDelCrudCustomerGroupsTypes]";
            spActData = "[sal].[uspActCrudCustomerGroupsTypes]";
        }
    }
}

