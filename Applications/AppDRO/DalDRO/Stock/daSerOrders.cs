using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO
{
    public class daSerOrders : Bdl256.bdINPC
    {
        public daSerOrders()
        {
            spGetData = "[sto].[uspGetDocsSerOrders]";
            spUpdData = "[sto].[uspUpdDocsSerOrders]";
            spDelData = "[sto].[uspDelDocsSerOrders]";
        }
    }
}
