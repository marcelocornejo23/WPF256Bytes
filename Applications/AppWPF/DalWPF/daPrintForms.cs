using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalWPF
{
    public class daPrintForms : Bdl256.bdINPC
    {
        public daPrintForms()
        {
            spGetList = "[dbo].[uspGetPrintForms]";
            spGetData = "[dbo].[uspGetCrudPrintForms]";
            spAddData = "[dbo].[uspAddCrudPrintForms]";
            spUpdData = "[dbo].[uspUpdCrudPrintForms]";
            spDelData = "[dbo].[uspDelCrudPrintForms]";
            spActData = "[dbo].[uspActCrudPrintForms]";
        }
    }
}
