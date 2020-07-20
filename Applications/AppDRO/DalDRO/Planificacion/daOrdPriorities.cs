using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daOrdPriorities : Bdl256.bdINPC
    {
        public daOrdPriorities()
        {
            spGetList = "[pla].[uspGetOrdPriorities]";
            spGetData = "[pla].[uspGetCrudOrdPriorities]";
            spAddData = "[pla].[uspAddCrudOrdPriorities]";
            spUpdData = "[pla].[uspUpdCrudOrdPriorities]";
            spDelData = "[pla].[uspDelCrudOrdPriorities]";
            spActData = "[pla].[uspActCrudOrdPriorities]";
        }
    }
}

