using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daTenderTypes : Bdl256.bdINPC
    {
        public daTenderTypes()
        {
            spGetList = "[sal].[uspGetTenderTypes]";
            spGetData = "[sal].[uspGetCrudTenderTypes]";
            spAddData = "[sal].[uspAddCrudTenderTypes]";
            spUpdData = "[sal].[uspUpdCrudTenderTypes]";
            spDelData = "[sal].[uspDelCrudTenderTypes]";
            spActData = "[sal].[uspActCrudTenderTypes]";
        }
    }
}

