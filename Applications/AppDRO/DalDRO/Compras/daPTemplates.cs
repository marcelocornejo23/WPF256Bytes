using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.Compras
{
    public class daTemplates : Bdl256.bdINPC
    {
        public daTemplates()
        {
            spGetList = "[pur].[uspGetTemplates]";
            spGetData = "[pur].[uspGetCrudTemplates]";
            spAddData = "[pur].[uspAddCrudTemplates]";
            spUpdData = "[pur].[uspUpdCrudTemplates]";
            spDelData = "[pur].[uspDelCrudTemplates]";
            spActData = "[pur].[uspActCrudTemplates]";
        }
    }
}

