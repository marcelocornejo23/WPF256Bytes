using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daTransfTypes : Bdl256.bdINPC
    {
        public daTransfTypes()
        {
            spGetList = "[fin].[uspGetTransfTypes]";
            spGetData = "[fin].[uspGetCrudTransfTypes]";
            spAddData = "[fin].[uspAddCrudTransfTypes]";
            spUpdData = "[fin].[uspUpdCrudTransfTypes]";
            spDelData = "[fin].[uspDelCrudTransfTypes]";
        }
    }
}

