using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daSizeTypes : Bdl256.bdINPC
    {
        public daSizeTypes()
        {
            spGetList = "[alf].[uspGetSizeTypes]";
            spGetData = "[alf].[uspGetCrudSizeTypes]";
            spAddData = "[alf].[uspAddCrudSizeTypes]";
            spUpdData = "[alf].[uspUpdCrudSizeTypes]";
            spDelData = "[alf].[uspDelCrudSizeTypes]";
        }
    }
}

