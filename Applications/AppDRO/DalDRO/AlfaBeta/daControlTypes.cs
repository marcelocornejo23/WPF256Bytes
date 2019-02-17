using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daControlTypes : Bdl256.bdINPC
    {
        public daControlTypes()
        {
            spGetList = "[alf].[uspGetControlTypes]";
            spGetData = "[alf].[uspGetCrudControlTypes]";
            spAddData = "[alf].[uspAddCrudControlTypes]";
            spUpdData = "[alf].[uspUpdCrudControlTypes]";
            spDelData = "[alf].[uspDelCrudControlTypes]";
        }
    }
}

