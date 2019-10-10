using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Ventas
{
    public class daTemplates : Bdl256.bdINPC
    {
        public daTemplates()
        {
            spGetList = "[sal].[uspGetTemplates]";
            spGetData = "[sal].[uspGetCrudTemplates]";
            spAddData = "[sal].[uspAddCrudTemplates]";
            spUpdData = "[sal].[uspUpdCrudTemplates]";
            spDelData = "[sal].[uspDelCrudTemplates]";
            spActData = "[sal].[uspActCrudTemplates]";
        }
    }
}

