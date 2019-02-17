using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daSubDialy : Bdl256.bdINPC
    {
        public daSubDialy()
        {
            spGetList = "[acc].[uspGetSubDialy]";
            spGetData = "[acc].[uspGetCrudSubDialy]";
            spAddData = "[acc].[uspAddCrudSubDialy]";
            spUpdData = "[acc].[uspUpdCrudSubDialy]";
            spDelData = "[acc].[uspDelCrudSubDialy]";
        }
    }
}

