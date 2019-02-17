using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daAccounts : Bdl256.bdINPC
    {
        public daAccounts()
        {
            spGetList = "[acc].[uspGetAccounts]";
            spGetData = "[acc].[uspGetCrudAccounts]";
            spAddData = "[acc].[uspAddCrudAccounts]";
            spUpdData = "[acc].[uspUpdCrudAccounts]";
            spDelData = "[acc].[uspDelCrudAccounts]";
            spActData = "[acc].[uspActCrudAccounts]";
        }
    }
}

