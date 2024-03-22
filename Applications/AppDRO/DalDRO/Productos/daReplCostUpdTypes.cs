using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daReplCostUpdTypes : Bdl256.bdINPC
    {
        public daReplCostUpdTypes()
        {
            spGetList = "[pro].[uspGetReplCostUpdTypes]";
            spGetData = "[pro].[uspGetCrudReplCostUpdTypes]";
            spAddData = "[pro].[uspAddCrudReplCostUpdTypes]";
            spUpdData = "[pro].[uspUpdCrudReplCostUpdTypes]";
            spActData = "[pro].[uspActCrudReplCostUpdTypes]";
            spDelData = "[pro].[uspDelCrudReplCostUpdTypes]";
        }
    }
}

