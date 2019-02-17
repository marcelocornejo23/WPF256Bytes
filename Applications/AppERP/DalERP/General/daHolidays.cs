using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daHolidays : Bdl256.bdINPC
    {
        public daHolidays()
        {
            spGetList = "[gen].[uspGetHolidays]";
            spGetData = "[gen].[uspGetCrudHolidays]";
            spAddData = "[gen].[uspAddCrudHolidays]";
            spUpdData = "[gen].[uspUpdCrudHolidays]";
            spDelData = "[gen].[uspDelCrudHolidays]";
        }
    }
}

