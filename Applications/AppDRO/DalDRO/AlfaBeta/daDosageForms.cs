using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daDosageForms : Bdl256.bdINPC
    {
        public daDosageForms()
        {
            spGetList = "[alf].[uspGetDosageForms]";
            spGetData = "[alf].[uspGetCrudDosageForms]";
            spAddData = "[alf].[uspAddCrudDosageForms]";
            spUpdData = "[alf].[uspUpdCrudDosageForms]";
            spDelData = "[alf].[uspDelCrudDosageForms]";
        }
    }
}

