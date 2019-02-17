using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daIva : Bdl256.bdINPC
    {
        public daIva()
        {
            spGetList = "[acc].[uspGetIva]";
            spGetData = "[acc].[uspGetCrudIva]";
            spAddData = "[acc].[uspAddCrudIva]";
            spUpdData = "[acc].[uspUpdCrudIva]";
            spDelData = "[acc].[uspDelCrudIva]";
        }
    }
}

