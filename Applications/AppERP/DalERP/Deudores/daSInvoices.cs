using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP.Deudores
{
    public class daInvoices : Bdl256.bdINPC
    {
        public daInvoices()
        {
            spGetList = "[sal].[uspGetInvoices]";
            spGetData = "[sal].[uspGetDocsInvoices]";
            spDelData = "[sal].[uspDelDocsInvoices]";
            spActData = "[sal].[uspActDocsInvoices]";
        }
    }
}

