using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daInscGciasTypes : Bdl256.bdINPC
    {
        public daInscGciasTypes()
        {
            spGetList = "[acc].[uspGetInscGciasTypes]";
            spGetData = "[acc].[uspGetCrudInscGciasTypes]";
            spAddData = "[acc].[uspAddCrudInscGciasTypes]";
            spUpdData = "[acc].[uspUpdCrudInscGciasTypes]";
            spDelData = "[acc].[uspDelCrudInscGciasTypes]";
        }
    }
}

