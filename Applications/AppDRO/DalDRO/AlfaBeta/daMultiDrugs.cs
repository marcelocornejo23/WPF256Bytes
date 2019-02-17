using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO.AlfaBeta
{
    public class daMultiDrugs : Bdl256.bdINPC
    {
        public daMultiDrugs()
        {
            spGetList = "[alf].[uspGetMultiDrugs]";
            spGetData = "[alf].[uspGetCrudMultiDrugs]";
            spAddData = "[alf].[uspAddCrudMultiDrugs]";
            spUpdData = "[alf].[uspUpdCrudMultiDrugs]";
            spDelData = "[alf].[uspDelCrudMultiDrugs]";
        }
    }
}

