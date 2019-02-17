using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daChecksBook : Bdl256.bdINPC
    {
        public daChecksBook()
        {
            spGetList = "[fin].[uspGetChecksBook]";
            spGetData = "[fin].[uspGetCrudChecksBook]";
            spAddData = "[fin].[uspAddCrudChecksBook]";
            spUpdData = "[fin].[uspUpdCrudChecksBook]";
            spActData = "[fin].[uspActCrudChecksBook]";
        }
    }
}

