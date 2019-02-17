using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daUnitTypes : Bdl256.bdINPC
    {
        public daUnitTypes()
        {
            spGetList = "[alf].[uspGetUnitTypes]";
            spGetData = "[alf].[uspGetCrudUnitTypes]";
            spAddData = "[alf].[uspAddCrudUnitTypes]";
            spUpdData = "[alf].[uspUpdCrudUnitTypes]";
            spDelData = "[alf].[uspDelCrudUnitTypes]";
        }
    }
}

